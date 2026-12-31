// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;

[assembly: CLSCompliant(true)]

namespace BruTile;

/// <summary>
/// The direction in which the rows of tiles are numbered, compared to the Y axis of the map, which points upwards.
/// </summary>
/// <remarks>
/// When this is wrong you get the wrong tiles: north and south are swapped.
/// </remarks>
public enum YAxis
{
    /// <summary>
    /// Row 0 is at the bottom and the row numbers increase upwards, like the Y axis of the map. TMS and MBTiles use this.
    /// </summary>
    TMS,

    /// <summary>
    /// Row 0 is at the top and the row numbers increase downwards. OpenStreetMap, WMTS and most tile services with a
    /// {z}/{x}/{y} URL use this.
    /// </summary>
    OSM
}

/// <summary>
/// A tile schema that you can fill in yourself, with one origin for all zoom levels. For the schema that most web maps
/// use take <see cref="BruTile.Predefined.GlobalSphericalMercator"/>.
/// </summary>
/// <remarks>
/// Set at least <see cref="Extent"/>, <see cref="OriginX"/>, <see cref="OriginY"/> and <see cref="YAxis"/>, and add the
/// zoom levels to <see cref="Resolutions"/>. Call <see cref="Validate"/> to check that nothing is forgotten.
/// <para>
/// The origin and the tile matrix of a <see cref="Resolution"/> (<see cref="Resolution.Left"/>,
/// <see cref="Resolution.Top"/>, <see cref="Resolution.MatrixWidth"/> and <see cref="Resolution.MatrixHeight"/>) are not
/// used by this class. It uses <see cref="OriginX"/>, <see cref="OriginY"/> and <see cref="Extent"/>.
/// </para>
/// </remarks>
public class TileSchema : ITileSchema
{
    /// <summary>
    /// How far <see cref="Extent"/> may reach into a next column or row before that column or row is counted, as a fraction
    /// of the size of a tile. It prevents that a rounding error adds a column or row. The default is 0.0001.
    /// </summary>
    public double ProportionIgnored;

    /// <summary>
    /// Creates a schema without zoom levels, with <see cref="YAxis"/> set to <see cref="BruTile.YAxis.TMS"/> and without an
    /// origin and extent.
    /// </summary>
    public TileSchema()
    {
        ProportionIgnored = 0.0001;
        Resolutions = new Dictionary<int, Resolution>();
        YAxis = YAxis.TMS;
        OriginY = double.NaN;
        OriginX = double.NaN;
    }

    /// <summary>
    /// The X coordinate of the origin for all zoom levels, in map units. It is the left side of column 0. The default is
    /// <see cref="double.NaN"/>, which means that it is not set.
    /// </summary>
    public double OriginX { get; set; }
    /// <summary>
    /// The Y coordinate of the origin for all zoom levels, in map units. It is the bottom of row 0 when
    /// <see cref="YAxis"/> is <see cref="BruTile.YAxis.TMS"/>, and the top of row 0 when it is
    /// <see cref="BruTile.YAxis.OSM"/>. The default is <see cref="double.NaN"/>, which means that it is not set.
    /// </summary>
    public double OriginY { get; set; }
    /// <inheritdoc />
    public string Name { get; set; } = string.Empty;
    /// <inheritdoc />
    public string Srs { get; set; } = string.Empty;
    /// <summary>
    /// A place to store the extent of the schema in WGS 84 coordinates. BruTile does not fill it in and does not use it.
    /// </summary>
    public Extent Wgs84BoundingBox { get; set; }
    /// <inheritdoc />
    public string Format { get; set; } = string.Empty;
    /// <inheritdoc />
    public Extent Extent { get; set; }
    /// <inheritdoc />
    public YAxis YAxis { get; set; }

    /// <inheritdoc />
    public IDictionary<int, Resolution> Resolutions { get; }

    /// <inheritdoc />
    public double GetOriginX(int level)
    {
        return OriginX;
    }

    /// <inheritdoc />
    public double GetOriginY(int level)
    {
        return OriginY;
    }

    /// <inheritdoc />
    public int GetTileWidth(int level)
    {
        return Resolutions[level].TileWidth;
    }

    /// <inheritdoc />
    public int GetTileHeight(int level)
    {
        return Resolutions[level].TileHeight;
    }

    /// <inheritdoc />
    public long GetMatrixWidth(int level)
    {
        return GetMatrixLastCol(level) - GetMatrixFirstCol(level) + 1;
    }

    /// <inheritdoc />
    public long GetMatrixHeight(int level)
    {
        return GetMatrixLastRow(level) - GetMatrixFirstRow(level) + 1;
    }

    /// <inheritdoc />
    public int GetMatrixFirstCol(int level)
    {
        return (int)Math.Floor(((GetFirstXRelativeToOrigin(Extent, OriginX) / Resolutions[level].UnitsPerPixel) / GetTileWidth(level)));
    }

    /// <inheritdoc />
    public int GetMatrixFirstRow(int level)
    {
        return (int)Math.Floor((GetFirstYRelativeToOrigin(YAxis, Extent, OriginY) / Resolutions[level].UnitsPerPixel) / GetTileHeight(level));
    }

    /// <inheritdoc />
    public IEnumerable<TileInfo> GetTileInfos(Extent extent, double unitsPerPixel)
    {
        var level = Utilities.GetNearestLevel(Resolutions, unitsPerPixel);
        return GetTileInfos(extent, level);
    }

    /// <inheritdoc />
    public IEnumerable<TileInfo> GetTileInfos(Extent extent, int level)
    {
        return GetTileInfos(this, extent, level);
    }

    /// <inheritdoc />
    public Extent GetExtentOfTilesInView(Extent extent, int level)
    {
        return GetExtentOfTilesInView(this, extent, level);
    }

    private int GetMatrixLastCol(int level)
    {
        return (int)Math.Floor(((GetLastXRelativeToOrigin(Extent, OriginX)) / Resolutions[level].UnitsPerPixel) / GetTileWidth(level) - ProportionIgnored);
    }

    private int GetMatrixLastRow(int level)
    {
        return (int)Math.Floor((GetLastYRelativeToOrigin(YAxis, Extent, OriginY) / Resolutions[level].UnitsPerPixel) / GetTileHeight(level) - ProportionIgnored);
    }

    private static double GetLastXRelativeToOrigin(Extent extent, double originX)
    {
        return extent.MaxX - originX;
    }

    private static double GetLastYRelativeToOrigin(YAxis yAxis, Extent extent, double originY)
    {
        return yAxis == YAxis.TMS ? extent.MaxY - originY : -extent.MinY + originY;
    }

    private static double GetFirstXRelativeToOrigin(Extent extent, double originX)
    {
        return extent.MinX - originX;
    }

    private static double GetFirstYRelativeToOrigin(YAxis yAxis, Extent extent, double originY)
    {
        return (yAxis == YAxis.TMS) ? extent.MinY - originY : -extent.MaxY + originY;
    }

    internal static IEnumerable<TileInfo> GetTileInfos(ITileSchema schema, Extent extent, int level)
    {
        // Todo: Move this method elsewhere.
        var range = TileTransform.WorldToTile(extent, level, schema);

        // Todo: Use a method to get TileRange for full schema and intersect with requested TileRange.
        var startX = Math.Max(range.FirstCol, schema.GetMatrixFirstCol(level));
        var stopX = Math.Min(range.FirstCol + range.ColCount, schema.GetMatrixFirstCol(level) + schema.GetMatrixWidth(level));
        var startY = Math.Max(range.FirstRow, schema.GetMatrixFirstRow(level));
        var stopY = Math.Min(range.FirstRow + range.RowCount, schema.GetMatrixFirstRow(level) + schema.GetMatrixHeight(level));

        for (var x = startX; x < stopX; x++)
        {
            for (var y = startY; y < stopY; y++)
            {
                yield return new TileInfo
                {
                    Extent = TileTransform.TileToWorld(new TileRange(x, y), level, schema),
                    Index = new TileIndex(x, y, level)
                };
            }
        }
    }

    /// <summary>
    /// Does the same as <see cref="ITileSchema.GetExtentOfTilesInView"/>, for any schema. Use it to implement that method in
    /// a schema of your own.
    /// </summary>
    /// <param name="schema">The tile schema.</param>
    /// <param name="extent">The area to cover, in map units.</param>
    /// <param name="level">The zoom level, a key of <see cref="ITileSchema.Resolutions"/> of <paramref name="schema"/>.</param>
    /// <returns>The area of all whole tiles that are needed to cover <paramref name="extent"/>, in map units.</returns>
    public static Extent GetExtentOfTilesInView(ITileSchema schema, Extent extent, int level)
    {
        var range = TileTransform.WorldToTile(extent, level, schema);
        return TileTransform.TileToWorld(range, level, schema);
    }

    /// <summary>
    /// Checks that the schema is filled in: <see cref="Srs"/>, <see cref="Extent"/>, <see cref="OriginX"/>,
    /// <see cref="OriginY"/>, <see cref="Resolutions"/> and <see cref="Format"/>. BruTile does not call this itself.
    /// </summary>
    /// <exception cref="ValidationException">One of these is not set. The message tells which one.</exception>
    public void Validate()
    {
        if (string.IsNullOrEmpty(Srs))
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "The SRS was not set for TileSchema '{0}'", Name));
        }

        if (Extent == new Extent())
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "The BoundingBox was not set for TileSchema '{0}'", Name));
        }

        if (double.IsNaN(OriginX))
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "TileSchema {0} OriginX was 'not a number', perhaps it was not initialized.", Name));
        }

        if (double.IsNaN(OriginY))
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "TileSchema {0} OriginY was 'not a number', perhaps it was not initialized.", Name));
        }

        if (Resolutions.Count == 0)
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "No Resolutions were added for TileSchema '{0}'", Name));
        }

        if (string.IsNullOrEmpty(Format))
        {
            throw new ValidationException(string.Format(CultureInfo.InvariantCulture,
                "The Format was not set for TileSchema '{0}'", Name));
        }
    }
}
