// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile;

/// <summary>
/// Converts between places on the map and the columns and rows of a tile schema. To get the tiles for a map view use
/// <see cref="ITileSchema.GetTileInfos(Extent, double)"/>, which also leaves out tiles that the schema does not have.
/// </summary>
/// <remarks>
/// All coordinates are in map units, the units of <see cref="ITileSchema.Srs"/>. The methods only calculate. They do not
/// check if the tiles are inside <see cref="ITileSchema.Extent"/>, so columns and rows can be negative or too high.
/// </remarks>
public static class TileTransform
{
    private const double Tolerance = 0.000000001;

    /// <summary>
    /// Gets the columns and rows of the tiles that you need to cover an area.
    /// </summary>
    /// <param name="extent">The area to cover, in map units.</param>
    /// <param name="level">The zoom level, a key of <see cref="ITileSchema.Resolutions"/> of <paramref name="schema"/>.</param>
    /// <param name="schema">The tile schema.</param>
    /// <returns>The range of tiles. A tile that only touches the area with its side is not part of it.</returns>
    public static TileRange WorldToTile(Extent extent, int level, ITileSchema schema)
    {
        return schema.YAxis switch
        {
            YAxis.TMS => WorldToTileNormal(extent, level, schema),
            YAxis.OSM => WorldToTileInvertedY(extent, level, schema),
            _ => throw new Exception("YAxis type was not found"),
        };
    }

    /// <summary>
    /// Gets the area that a range of tiles covers.
    /// </summary>
    /// <param name="range">The range of tiles. For one tile use <see cref="TileRange(int, int)"/>.</param>
    /// <param name="level">The zoom level, a key of <see cref="ITileSchema.Resolutions"/> of <paramref name="schema"/>.</param>
    /// <param name="schema">The tile schema.</param>
    /// <returns>The area in map units.</returns>
    public static Extent TileToWorld(TileRange range, int level, ITileSchema schema)
    {
        return schema.YAxis switch
        {
            YAxis.TMS => TileToWorldNormal(range, level, schema),
            YAxis.OSM => TileToWorldInvertedY(range, level, schema),
            _ => throw new Exception("YAxis type was not found"),
        };
    }

    /// <summary>
    /// Gets the tile in which a point lies, for example the tile under the mouse.
    /// </summary>
    /// <param name="x">The X coordinate of the point, in map units.</param>
    /// <param name="y">The Y coordinate of the point, in map units.</param>
    /// <param name="level">The zoom level, a key of <see cref="ITileSchema.Resolutions"/> of <paramref name="schema"/>.</param>
    /// <param name="schema">The tile schema.</param>
    /// <returns>The index of the tile. A point on the border between two tiles is in the one with the highest column or row
    /// number.</returns>
    public static TileIndex WorldToTile(double x, double y, int level, ITileSchema schema)
    {
        return schema.YAxis switch
        {
            YAxis.TMS => WorldToTileNormal(x, y, level, schema),
            YAxis.OSM => WorldToTileInvertedY(x, y, level, schema),
            _ => throw new Exception("YAxis type was not found"),
        };
    }

    private static TileRange WorldToTileNormal(Extent extent, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];

        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tileHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var firstCol = (int)Math.Floor((extent.MinX - schema.GetOriginX(level)) / tileWidthWorldUnits + Tolerance);
        var firstRow = (int)Math.Floor((extent.MinY - schema.GetOriginY(level)) / tileHeightWorldUnits + Tolerance);
        var lastCol = (int)Math.Ceiling((extent.MaxX - schema.GetOriginX(level)) / tileWidthWorldUnits - Tolerance);
        var lastRow = (int)Math.Ceiling((extent.MaxY - schema.GetOriginY(level)) / tileHeightWorldUnits - Tolerance);
        return new TileRange(firstCol, firstRow, lastCol - firstCol, lastRow - firstRow);
    }

    private static Extent TileToWorldNormal(TileRange range, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];
        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tileHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var minX = range.FirstCol * tileWidthWorldUnits + schema.GetOriginX(level);
        var minY = range.FirstRow * tileHeightWorldUnits + schema.GetOriginY(level);
        var maxX = (range.FirstCol + range.ColCount) * tileWidthWorldUnits + schema.GetOriginX(level);
        var maxY = (range.FirstRow + range.RowCount) * tileHeightWorldUnits + schema.GetOriginY(level);
        return new Extent(minX, minY, maxX, maxY);
    }

    private static TileIndex WorldToTileNormal(double x, double y, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];
        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tileHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var col = (int)Math.Floor((x - schema.GetOriginX(level)) / tileWidthWorldUnits);
        var row = (int)Math.Floor((y - schema.GetOriginY(level)) / tileHeightWorldUnits);
        return new TileIndex(col, row, level);
    }

    private static TileRange WorldToTileInvertedY(Extent extent, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];
        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tilHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var firstCol = (int)Math.Floor((extent.MinX - schema.GetOriginX(level)) / tileWidthWorldUnits + Tolerance);
        var firstRow = (int)Math.Floor((-extent.MaxY + schema.GetOriginY(level)) / tilHeightWorldUnits + Tolerance);
        var lastCol = (int)Math.Ceiling((extent.MaxX - schema.GetOriginX(level)) / tileWidthWorldUnits - Tolerance);
        var lastRow = (int)Math.Ceiling((-extent.MinY + schema.GetOriginY(level)) / tilHeightWorldUnits - Tolerance);
        return new TileRange(firstCol, firstRow, lastCol - firstCol, lastRow - firstRow);
    }

    private static Extent TileToWorldInvertedY(TileRange range, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];
        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tileHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var minX = range.FirstCol * tileWidthWorldUnits + schema.GetOriginX(level);
        var minY = -(range.FirstRow + range.RowCount) * tileHeightWorldUnits + schema.GetOriginY(level);
        var maxX = (range.FirstCol + range.ColCount) * tileWidthWorldUnits + schema.GetOriginX(level);
        var maxY = -(range.FirstRow) * tileHeightWorldUnits + schema.GetOriginY(level);
        return new Extent(minX, minY, maxX, maxY);
    }

    private static TileIndex WorldToTileInvertedY(double x, double y, int level, ITileSchema schema)
    {
        var resolution = schema.Resolutions[level];
        var tileWidthWorldUnits = resolution.UnitsPerPixel * schema.GetTileWidth(level);
        var tileHeightWorldUnits = resolution.UnitsPerPixel * schema.GetTileHeight(level);
        var col = (int)Math.Floor((x - schema.GetOriginX(level)) / tileWidthWorldUnits);
        var row = (int)Math.Floor((-y + schema.GetOriginY(level)) / tileHeightWorldUnits);
        return new TileIndex(col, row, level);
    }
}
