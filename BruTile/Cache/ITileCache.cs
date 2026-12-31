// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Cache;

/// <summary>
/// Stores tiles, so that they do not have to be requested or created again. The key is the index of a tile only, so use a
/// separate cache for each tile source.
/// </summary>
/// <typeparam name="T">The type of a stored tile, for example a byte array with the content of an image file.</typeparam>
public interface ITileCache<T>
{
    /// <summary>
    /// Adds a tile. It is not an error when there already is a tile with this index. Whether that one is replaced depends on the
    /// cache.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <param name="tile">The tile to store.</param>
    void Add(TileIndex index, T tile);
    /// <summary>
    /// Removes a tile. It is not an error when the tile is not there.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    void Remove(TileIndex index);
    /// <summary>
    /// Gets a tile from the cache.
    /// </summary>
    /// <param name="index">The index of the tile.</param>
    /// <returns>The tile, or null when it is not in the cache. When <typeparamref name="T"/> is a value type it is the default
    /// value instead of null.</returns>
    T? Find(TileIndex index);
}
