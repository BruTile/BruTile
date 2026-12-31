// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile;

/// <summary>
/// A zoom level of a tile schema: how much of the map a pixel covers, and the size of the tiles.
/// </summary>
/// <param name="level">The zoom level. Use the same number as the key in
/// <see cref="ITileSchema.Resolutions"/>.</param>
/// <param name="unitsPerPixel">The size of a pixel in map units.</param>
/// <param name="tileWidth">The width of a tile in pixels.</param>
/// <param name="tileHeight">The height of a tile in pixels.</param>
/// <param name="left">The X coordinate of the origin of this level. See <see cref="Left"/>.</param>
/// <param name="top">The Y coordinate of the origin of this level. See <see cref="Top"/>.</param>
/// <param name="matrixWidth">The number of columns of this level. See <see cref="MatrixWidth"/>.</param>
/// <param name="matrixHeight">The number of rows of this level. See <see cref="MatrixHeight"/>.</param>
/// <param name="scaledenominator">The scale denominator of this level. See <see cref="ScaleDenominator"/>.</param>
public readonly struct Resolution(int level,
    double unitsPerPixel,
    int tileWidth = 256,
    int tileHeight = 256,
    double left = 0,
    double top = 0,
    long matrixWidth = 0,
    long matrixHeight = 0,
    double scaledenominator = 0)
{
    /// <summary>
    /// The zoom level. In most schemas a higher level shows more detail.
    /// </summary>
    public int Level { get; } = level;
    /// <summary>
    /// The size of a pixel in map units, the units of <see cref="ITileSchema.Srs"/>, for example meters for EPSG:3857. A
    /// lower value shows more detail.
    /// </summary>
    public double UnitsPerPixel { get; } = unitsPerPixel;
    /// <summary>
    /// The scale denominator that the capabilities document of a WMTS service gives for this level, for example 1000 for a
    /// scale of 1:1000. It is 0 when it is not known, as in all schemas that do not come from WMTS. BruTile calculates with
    /// <see cref="UnitsPerPixel"/>, not with this value.
    /// </summary>
    public double ScaleDenominator { get; } = scaledenominator;
    /// <summary>
    /// The Y coordinate of the top left corner of the tile matrix, in map units. Only the schemas of WMTS services use it.
    /// Other schemas have one origin for all levels, see <see cref="ITileSchema.GetOriginY"/>.
    /// </summary>
    public double Top { get; } = top;
    /// <summary>
    /// The X coordinate of the top left corner of the tile matrix, in map units. Only the schemas of WMTS services use it.
    /// Other schemas have one origin for all levels, see <see cref="ITileSchema.GetOriginX"/>.
    /// </summary>
    public double Left { get; } = left;
    /// <summary>
    /// The width of a tile in pixels.
    /// </summary>
    public int TileWidth { get; } = tileWidth;
    /// <summary>
    /// The height of a tile in pixels.
    /// </summary>
    public int TileHeight { get; } = tileHeight;
    /// <summary>
    /// The number of columns in the tile matrix. Only the schemas of WMTS services use it. In other schemas it is normally 0,
    /// so use <see cref="ITileSchema.GetMatrixWidth"/>, which works for all schemas.
    /// </summary>
    public long MatrixWidth { get; } = matrixWidth;
    /// <summary>
    /// The number of rows in the tile matrix. Only the schemas of WMTS services use it. In other schemas it is normally 0, so
    /// use <see cref="ITileSchema.GetMatrixHeight"/>, which works for all schemas.
    /// </summary>
    public long MatrixHeight { get; } = matrixHeight;
}
