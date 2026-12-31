// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile.Cache;

/// <summary>
/// A cache that stores nothing. <see cref="BruTile.Web.HttpTileSource"/> uses it when you pass no cache.
/// </summary>
public class NullCache : IPersistentCache<byte[]>
{
    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="index">Is not used.</param>
    /// <param name="image">Is not used.</param>
    public void Add(TileIndex index, byte[] image)
    {
        // Do nothing
    }

    /// <summary>
    /// Always throws an exception, so do not call it. This breaks the contract of <see cref="ITileCache{T}.Remove"/>,
    /// for which it is not an error when the tile is not there.
    /// </summary>
    /// <param name="index">Is not used.</param>
    /// <exception cref="NotImplementedException">Is always thrown.</exception>
    public void Remove(TileIndex index)
    {
        throw new NotImplementedException(); // And should not be implemented
    }

    /// <summary>
    /// Finds nothing.
    /// </summary>
    /// <param name="index">Is not used.</param>
    /// <returns>Always null.</returns>
    public byte[]? Find(TileIndex index)
    {
        return null;
    }
}
