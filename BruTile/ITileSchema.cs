// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;

namespace BruTile;

/// <summary>
/// Describes how a map is divided into tiles: the coordinate system, the zoom levels, the size of the tiles and the
/// way columns and rows are numbered. Use it to calculate which tiles you need for a part of the map.
/// </summary>
/// <remarks>
/// All coordinates are in map units: the units of the coordinate system in <see cref="Srs"/>, for example meters for
/// EPSG:3857. X increases to the right and Y increases upwards.
/// <para>
/// A zoom level is an integer and a key of <see cref="Resolutions"/>. The schemas of BruTile throw a
/// <see cref="KeyNotFoundException"/> when they need the resolution of a level that is not in there.
/// </para>
/// </remarks>
public interface ITileSchema
{
    /// <summary>
    /// The name of the tile schema. It has no influence on the calculations.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The identifier of the coordinate system (spatial reference system) of the schema, for example 'EPSG:3857'. All
    /// coordinates of the schema are in this system. BruTile does not transform coordinates to another system.
    /// </summary>
    string Srs { get; }

    /// <summary>
    /// The area for which the schema has tiles, in map units.
    /// </summary>
    Extent Extent { get; }

    /// <summary>
    /// Gets the width of the tiles at a zoom level.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The width of a tile in pixels.</returns>
    int GetTileWidth(int level);

    /// <summary>
    /// Gets the height of the tiles at a zoom level.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The height of a tile in pixels.</returns>
    int GetTileHeight(int level);

    /// <summary>
    /// Gets the X coordinate of the origin, the point from which the columns are counted. It is the left side of column 0.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The X coordinate of the origin, in map units.</returns>
    double GetOriginX(int level);

    /// <summary>
    /// Gets the Y coordinate of the origin, the point from which the rows are counted. It is the bottom of row 0 when
    /// <see cref="YAxis"/> is <see cref="BruTile.YAxis.TMS"/>, and the top of row 0 when it is
    /// <see cref="BruTile.YAxis.OSM"/>.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The Y coordinate of the origin, in map units.</returns>
    double GetOriginY(int level);

    /// <summary>
    /// Gets the number of tile columns of the schema at a zoom level. The first one is <see cref="GetMatrixFirstCol"/>.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The number of columns.</returns>
    long GetMatrixWidth(int level);

    /// <summary>
    /// Gets the number of tile rows of the schema at a zoom level. The first one is <see cref="GetMatrixFirstRow"/>.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The number of rows.</returns>
    long GetMatrixHeight(int level);

    /// <summary>
    /// The zoom levels of the schema. The key is the zoom level, which is the same number as
    /// <see cref="Resolution.Level"/>. The levels do not have to start at 0 and there can be gaps between them.
    /// </summary>
    IDictionary<int, Resolution> Resolutions { get; }

    /// <summary>
    /// The image format of the tiles. Depending on where the schema comes from this is a file extension, such as 'png', or
    /// a MIME type, such as 'image/png'.
    /// </summary>
    string Format { get; }

    /// <summary>
    /// The direction in which the rows are numbered: upwards or downwards.
    /// </summary>
    YAxis YAxis { get; }

    /// <summary>
    /// Gets the tiles that you need to cover an area at a zoom level.
    /// </summary>
    /// <param name="extent">The area to cover, in map units. The part outside <see cref="Extent"/> gives no tiles.</param>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The tiles, or an empty sequence when the area has no tiles. The tiles are calculated while you enumerate the
    /// sequence, so an unknown level also throws only then.</returns>
    IEnumerable<TileInfo> GetTileInfos(Extent extent, int level);

    /// <summary>
    /// Gets the tiles that you need to cover an area, at the zoom level that fits best to the resolution of your map view.
    /// This is the method to use when you draw a map.
    /// </summary>
    /// <param name="extent">The area to cover, in map units. The part outside <see cref="Extent"/> gives no tiles.</param>
    /// <param name="unitsPerPixel">The resolution of the map view in map units per pixel: the width of the view in map
    /// units divided by its width in pixels. The level with the nearest <see cref="Resolution.UnitsPerPixel"/> is used, so
    /// you may have to scale the tiles when you draw them.</param>
    /// <returns>The tiles, all of the same zoom level, or an empty sequence when the area has no tiles.</returns>
    /// <exception cref="System.ArgumentException"><see cref="Resolutions"/> is empty.</exception>
    IEnumerable<TileInfo> GetTileInfos(Extent extent, double unitsPerPixel);

    /// <summary>
    /// Gets the area of all whole tiles that are needed to cover <paramref name="extent"/>. It is
    /// <paramref name="extent"/>, enlarged to the nearest tile borders.
    /// </summary>
    /// <param name="extent">The area to cover, in map units.</param>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The enlarged area, in map units. It is not limited to <see cref="Extent"/> of the schema, so it can include
    /// places where there are no tiles.</returns>
    Extent GetExtentOfTilesInView(Extent extent, int level);

    /// <summary>
    /// Gets the number of the first tile column of the schema at a zoom level. It is not always 0: the columns are
    /// counted from the origin, and <see cref="Extent"/> can start somewhere else.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The number of the first column.</returns>
    int GetMatrixFirstCol(int level);

    /// <summary>
    /// Gets the number of the first tile row of the schema at a zoom level. This is the bottom row when
    /// <see cref="YAxis"/> is <see cref="BruTile.YAxis.TMS"/>, and the top row when it is
    /// <see cref="BruTile.YAxis.OSM"/>. It is not always 0: the rows are counted from the origin, and
    /// <see cref="Extent"/> can start somewhere else.
    /// </summary>
    /// <param name="level">The zoom level, a key of <see cref="Resolutions"/>.</param>
    /// <returns>The number of the first row.</returns>
    int GetMatrixFirstRow(int level);
}
