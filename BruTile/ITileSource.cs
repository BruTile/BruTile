// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile;

/// <summary>
/// A source of map tiles, for example a tile service on the web or a file with tiles. It has a
/// <see cref="Schema"/>, which tells which tiles there are and where they are on the map.
/// </summary>
/// <remarks>
/// This interface has no method to get a tile. Use <see cref="IHttpTileSource"/> for tiles that come from the web and
/// <see cref="ILocalTileSource"/> for tiles that are stored on the device.
/// </remarks>
public interface ITileSource
{
    /// <summary>
    /// The tile schema of this source. Use it to calculate which tiles you need for a part of the map, with
    /// <see cref="ITileSchema.GetTileInfos(Extent, double)"/>.
    /// </summary>
    ITileSchema Schema { get; }

    /// <summary>
    /// The name of the tile source, to show to a user. It can be empty.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The attribution of the data. Most tile services require that you show it on or near the map.
    /// </summary>
    /// <remarks>
    /// When the source has no attribution, <see cref="BruTile.Attribution.Text"/> can be empty or null.
    /// </remarks>
    Attribution Attribution { get; }
}
