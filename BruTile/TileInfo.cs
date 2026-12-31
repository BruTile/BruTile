// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile;

/// <summary>
/// A tile of a tile schema: its index and its place on the map. You normally get it from
/// <see cref="ITileSchema.GetTileInfos(Extent, double)"/> and pass it to the tile source to get the data of the tile.
/// </summary>
public class TileInfo
{
    /// <summary>
    /// The column, row and zoom level of the tile.
    /// </summary>
    public TileIndex Index { get; set; }
    /// <summary>
    /// The area that the tile covers, in map units. Use it to draw the tile in the right place. It is always the area of the
    /// whole tile, so at the border it can reach outside <see cref="ITileSchema.Extent"/> of the schema.
    /// </summary>
    public Extent Extent { get; set; }
}
