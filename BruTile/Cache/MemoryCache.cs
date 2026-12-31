// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BruTile.Extensions;

namespace BruTile.Cache;

/// <summary>
/// Stores tiles in memory. When there are more than <see cref="MaxTiles"/> tiles it removes the ones that were not used for
/// the longest time.
/// </summary>
/// <remarks>
/// The tiles are gone when the application stops. To keep them use a <see cref="FileCache"/>.
/// </remarks>
/// <typeparam name="T">The type of a stored tile, for example a byte array or an image. When it implements
/// <see cref="IDisposable"/>, a tile is disposed when it is removed with <see cref="Remove"/> or because there are too many
/// tiles. So do not use a tile after that.</typeparam>
public class MemoryCache<T> : IMemoryCache<T>, INotifyPropertyChanged, IDisposable
{
    private readonly Dictionary<TileIndex, T> _bitmaps = [];
    private readonly Dictionary<TileIndex, long> _touched = [];
    private readonly object _syncRoot = new();
    private bool _disposed;
    private readonly Func<TileIndex, bool>? _keepTileInMemory;

    private long _cacheVersion;

    /// <summary>
    /// The number of tiles in the cache.
    /// </summary>
    public int TileCount
    {
        get
        {
            lock (_syncRoot)
            {
                return _bitmaps.Count;
            }
        }
    }

    /// <summary>
    /// The number of tiles that stay in the cache when there were too many and the oldest ones are removed. More tiles stay when
    /// the <c>keepTileInMemory</c> argument of the constructor asks for it.
    /// </summary>
    public int MinTiles { get; set; }
    /// <summary>
    /// The number of tiles that the cache can have. When a tile is added above this number, tiles are removed until
    /// there are <see cref="MinTiles"/> left. A new value has effect when the next tile with a new index is added.
    /// </summary>
    public int MaxTiles { get; set; }

    /// <summary>
    /// Creates an empty cache.
    /// </summary>
    /// <param name="minTiles">The number of tiles that stay when the oldest ones are removed. See
    /// <see cref="MinTiles"/>.</param>
    /// <param name="maxTiles">The number of tiles that the cache can have. See <see cref="MaxTiles"/>.</param>
    /// <param name="keepTileInMemory">Tells for a tile if it has to stay when tiles are removed, for example because it is in
    /// view. The number of tiles can then stay above <paramref name="maxTiles"/>. Null means that only the time of the last use
    /// counts.</param>
    /// <exception cref="ArgumentException"><paramref name="minTiles"/> is negative, or is not smaller than
    /// <paramref name="maxTiles"/>.</exception>
    public MemoryCache(int minTiles = 50, int maxTiles = 100, Func<TileIndex, bool>? keepTileInMemory = null)
    {
        if (minTiles >= maxTiles) throw new ArgumentException("minTiles should be smaller than maxTiles");
        if (minTiles < 0) throw new ArgumentException("minTiles should be larger than zero");
        if (maxTiles < 0) throw new ArgumentException("maxTiles should be larger than zero");

        MinTiles = minTiles;
        MaxTiles = maxTiles;
        _keepTileInMemory = keepTileInMemory;
    }

    /// <summary>
    /// Increases the counter with which the cache remembers the order in which tiles were used. The cache calls this itself. You
    /// do not need it.
    /// </summary>
    /// <returns>The new value of the counter.</returns>
    public long GetNextCacheVersion()
    {
        _cacheVersion++;
        return _cacheVersion;
    }

    /// <summary>
    /// Adds a tile, or replaces the tile that has this index. A tile that is replaced is not disposed. When the index
    /// is new and there are more than <see cref="MaxTiles"/> tiles after this, the ones that were not used for the
    /// longest time are removed.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <param name="item">The tile to store.</param>
    public void Add(TileIndex index, T item)
    {
        lock (_syncRoot)
        {
            if (!_bitmaps.TryAdd(index, item))
            {
                _bitmaps[index] = item;
                _touched[index] = GetNextCacheVersion();
            }
            else
            {
                _touched.Add(index, GetNextCacheVersion());
                CleanUp();
                OnNotifyPropertyChange(nameof(TileCount));
            }
        }
    }

    /// <summary>
    /// Removes a tile, and disposes it when it implements <see cref="IDisposable"/>. It does nothing when the tile is not there.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    public void Remove(TileIndex index)
    {
        lock (_syncRoot)
        {
            if (_bitmaps.TryGetValue(index, out var bitmap))
            {

                bitmap?.DisposeIfDisposable();
                _touched.Remove(index);
                _bitmaps.Remove(index);
                OnNotifyPropertyChange(nameof(TileCount));
            }
        }
    }

    /// <inheritdoc />
    public T? Find(TileIndex index)
    {
        lock (_syncRoot)
        {
            if (!_bitmaps.TryGetValue(index, out var value))
                return default;

            _touched[index] = GetNextCacheVersion();
            return value;
        }
    }

    /// <summary>
    /// Removes all tiles. The tiles are not disposed.
    /// </summary>
    public void Clear()
    {
        lock (_syncRoot)
        {
            foreach (var bitmap in _bitmaps)
                bitmap.DisposeIfDisposable();
            _touched.Clear();
            _bitmaps.Clear();
            OnNotifyPropertyChange(nameof(TileCount));
        }
    }

    private void CleanUp()
    {
        if (_bitmaps.Count <= MaxTiles) return;

        var numberOfTilesToKeepInMemory = 0;
        if (_keepTileInMemory != null)
        {
            var tilesToKeep = _touched.Keys.Where(_keepTileInMemory).ToList();
            foreach (var index in tilesToKeep) _touched[index] = GetNextCacheVersion(); // Touch tiles to keep
            numberOfTilesToKeepInMemory = tilesToKeep.Count;
        }
        var numberOfTilesToRemove = _bitmaps.Count - Math.Max(MinTiles, numberOfTilesToKeepInMemory);

        var oldItems = _touched.OrderBy(p => p.Value).Take(numberOfTilesToRemove);

        foreach (var oldItem in oldItems)
        {
            Remove(oldItem.Key);
        }
    }

    /// <summary>
    /// Raises <see cref="PropertyChanged"/>.
    /// </summary>
    /// <param name="propertyName">The name of the property that has changed.</param>
    protected virtual void OnNotifyPropertyChange(string propertyName)
    {
        var handler = PropertyChanged;
        handler?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Is raised for <see cref="TileCount"/> when a tile is added or removed. This happens on the thread that changes the cache,
    /// which does not have to be the UI thread.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Removes all tiles. The tiles themselves are not disposed.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        foreach (var bitmap in _bitmaps)
            bitmap.DisposeIfDisposable();
        _touched.Clear();
        _bitmaps.Clear();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
