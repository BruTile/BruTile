// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Globalization;
using System.IO;
using System.Threading;

namespace BruTile.Cache;

/// <summary>
/// Stores tiles on disk, with one file for each tile. Pass it to <see cref="BruTile.Web.HttpTileSource"/> to keep the tiles
/// when the application stops. The path of a file is 'directory/level/column/row.format', for example 'tiles/7/3/5.png'.
/// </summary>
/// <remarks>
/// There is no limit on the number of files, and tiles that are too old are not deleted. Such a tile is only
/// overwritten when the same tile is added again. One instance can be used from several threads at the same time. Two
/// instances that use the same folder are not protected against each other.
/// </remarks>
public class FileCache : IPersistentCache<byte[]>
{
    private readonly ReaderWriterLockSlim _rwLock = new();
    private readonly string _directory;
    private readonly string _format;
    private readonly TimeSpan _cacheExpireTime;

    /// <summary>
    /// Creates a cache in which tiles are valid for a limited time.
    /// </summary>
    /// <param name="directory">The folder to store the tiles in. It is created when it does not exist. Use a separate folder for each
    /// tile source.</param>
    /// <param name="format">The extension of the files, without a point, for example 'png'.</param>
    /// <param name="cacheExpireTime">How long a tile is valid after it was stored. <see cref="TimeSpan.Zero"/> means that tiles
    /// are always valid.</param>
    public FileCache(string directory, string format, TimeSpan cacheExpireTime)
    {
        _directory = directory;
        _format = format;
        _cacheExpireTime = cacheExpireTime;

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    /// <summary>
    /// Creates a cache in which tiles are always valid.
    /// </summary>
    /// <param name="directory">The folder to store the tiles in. It is created when it does not exist. Use a separate folder for each
    /// tile source.</param>
    /// <param name="format">The extension of the files, without a point, for example 'png'.</param>
    public FileCache(string directory, string format)
        : this(directory, format, TimeSpan.Zero)
    { }

    /// <summary>
    /// Stores a tile. When there already is a valid tile with this index, that one is kept and nothing is written. A tile that is
    /// too old is replaced.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <param name="image">The content of the tile. It is written to the file as it is.</param>
    public void Add(TileIndex index, byte[] image)
    {
        try
        {
            _rwLock.EnterWriteLock();
            if (Exists(index))
            {
                return; // Ignore
            }
            var dir = GetDirectoryName(index);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            WriteToFile(image, index);
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Reads a tile.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <returns>The content of the file, or null when the tile is not there or is too old.</returns>
    public byte[]? Find(TileIndex index)
    {
        try
        {
            _rwLock.EnterReadLock();
            if (!Exists(index))
                return null; // To indicate not found
            return File.ReadAllBytes(GetFileName(index));
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    /// <summary>
    /// Deletes the file of a tile. It does nothing when the tile is not there or is too old.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    public void Remove(TileIndex index)
    {
        try
        {
            _rwLock.EnterWriteLock();
            if (Exists(index))
            {
                File.Delete(GetFileName(index));
            }
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Tells if there is a valid tile with this index.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <returns>True if the file is there and is not too old.</returns>
    public bool Exists(TileIndex index)
    {
        if (File.Exists(GetFileName(index)))
        {
            return _cacheExpireTime == TimeSpan.Zero || (DateTime.Now - new FileInfo(GetFileName(index)).LastWriteTime) <= _cacheExpireTime;
        }
        return false;
    }

    /// <summary>
    /// Gets the path of the file for a tile. The file does not have to exist.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <returns>The path. It starts with the directory that was passed to the constructor, so it can be a relative path.</returns>
    public string GetFileName(TileIndex index)
    {
        return Path.Combine(GetDirectoryName(index),
            string.Format(CultureInfo.InvariantCulture, "{0}.{1}", index.Row, _format));
    }

    private string GetDirectoryName(TileIndex index)
    {
        var level = index.Level.ToString(CultureInfo.InvariantCulture);
        level = level.Replace(':', '_');
        return Path.Combine(_directory,
            level,
            index.Col.ToString(CultureInfo.InvariantCulture));
    }

    private void WriteToFile(byte[] image, TileIndex index)
    {
        using var fileStream = File.Open(GetFileName(index), FileMode.Create);
        fileStream.Write(image, 0, image.Length);
        fileStream.Flush();
    }
}
