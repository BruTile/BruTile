// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Threading.Tasks;

namespace BruTile;

/// <summary>
/// Can not be used anymore: code that uses it does not compile. Use <see cref="ILocalTileSource"/> or
/// <see cref="IHttpTileSource"/>.
/// </summary>
[Obsolete("Use ILocalTileSource or IHttpTileSource instead", true)]
public interface ITileProvider
{
    /// <summary>
    /// Gets the data of a tile. Use <see cref="ILocalTileSource.GetTileAsync"/> or
    /// <see cref="IHttpTileSource.GetTileAsync"/>.
    /// </summary>
    /// <param name="tileInfo">The tile to get.</param>
    /// <returns>The content of the tile, or null when there is no such tile.</returns>
    Task<byte[]?> GetTileAsync(TileInfo tileInfo);
}