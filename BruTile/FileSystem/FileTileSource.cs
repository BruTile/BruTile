// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Threading.Tasks;
using BruTile.Cache;

namespace BruTile.FileSystem;

/// <summary>
/// A tile source that reads tiles from a folder, with one file for each tile. The path of a file is
/// 'directory/level/column/row.format', for example 'tiles/7/3/5.png'. A <see cref="FileCache"/> stores its tiles in the
/// same way, so this can read them.
/// </summary>
/// <param name="tileSchema">The tile schema of the tiles. The direction of the rows (<see cref="ITileSchema.YAxis"/>) has to
/// be the one of the file names.</param>
/// <param name="directory">The folder with the tiles. It is created when it does not exist.</param>
/// <param name="format">The extension of the files, without a point, for example 'png'.</param>
/// <param name="cacheExpireTime">How long a file is valid after it was last written. An older file is treated as if it is not
/// there. Null or <see cref="TimeSpan.Zero"/> means that files are always valid.</param>
/// <param name="name">The name of the tile source. Null gives <paramref name="directory"/> as the name.</param>
/// <param name="attribution">The attribution to show on or near the map.</param>
public class FileTileSource(ITileSchema tileSchema, string directory, string format, TimeSpan? cacheExpireTime = null,
    string? name = null, Attribution? attribution = null) : ILocalTileSource
{
    private readonly FileCache _fileCache = new(directory, format, cacheExpireTime ?? TimeSpan.Zero);

    /// <inheritdoc />
    public ITileSchema Schema { get; } = tileSchema;
    /// <inheritdoc />
    public string Name { get; } = name ?? directory;
    /// <inheritdoc />
    public Attribution Attribution { get; } = attribution ?? new Attribution();

    /// <inheritdoc />
    public Task<byte[]?> GetTileAsync(TileInfo tileInfo)
    {
        var bytes = _fileCache.Find(tileInfo.Index);
        return Task.FromResult(bytes);
    }
}
