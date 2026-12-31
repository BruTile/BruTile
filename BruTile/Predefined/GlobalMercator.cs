// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

// This file was created by Felix Obermaier (www.ivv-aachen.de) 2011.

using System.Collections.Generic;

namespace BruTile.Predefined;

/// <summary>
/// The 'global-mercator' tile schema of the TMS specification, in the coordinate system OSGEO:41001. The rows are numbered
/// upwards (<see cref="YAxis.TMS"/>) and the tiles are 256 by 256 pixels. For most web maps you need
/// <see cref="GlobalSphericalMercator"/> instead.
/// </summary>
/// <remarks>
/// At zoom level 0 one tile covers the whole world. Each next level has twice as many columns and rows. The coordinates
/// are in meters.
/// </remarks>
/// <seealso href="http://wiki.osgeo.org/wiki/Tile_Map_Service_Specification#global-mercator"/>
//FObermaier::
//This class is necessary for MbTiles. I don't know where 'GlobalSphericalMercator' comes from,
//but this class was created following the MBTiles Spec 1.0
//see:https://github.com/mapbox/mbtiles-spec/blob/master/1.0/spec.md
//see:http://wiki.osgeo.org/wiki/Tile_Map_Service_Specification#global-mercator
public class GlobalMercator : TileSchema
{
    private const double ScaleFactor = 78271.516d;
    private const int TileSize = 256;

    /// <summary>
    /// Creates an empty schema: no zoom levels, extent, origin and coordinate system are set. Use one of the other
    /// constructors to get a schema that you can use right away.
    /// </summary>
    public GlobalMercator()
    { }

    /// <summary>
    /// Creates the schema with the zoom levels 0 to 19.
    /// </summary>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    public GlobalMercator(string format)
        : this(format, 20)
    { }

    /// <summary>
    /// Creates the schema with a number of zoom levels, starting at level 0.
    /// </summary>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    /// <param name="numResolution">The number of zoom levels. This is one more than the highest level.</param>
    public GlobalMercator(string format, int numResolution)
        : this(format, ToResolutions(0, numResolution - 1))
    { }

    /// <summary>
    /// Creates the schema with a range of zoom levels.
    /// </summary>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    /// <param name="minZoomLevel">The lowest zoom level.</param>
    /// <param name="maxZoomLevel">The highest zoom level. It is part of the schema.</param>
    public GlobalMercator(string format, int minZoomLevel, int maxZoomLevel)
        : this(format, ToResolutions(minZoomLevel, maxZoomLevel))
    { }

    /// <summary>
    /// Creates the schema with the zoom levels that you list. Use this when levels are missing in between.
    /// </summary>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    /// <param name="declaredZoomLevels">The zoom levels.</param>
    public GlobalMercator(string format, IList<int> declaredZoomLevels)
        : this(format, ToResolutions(declaredZoomLevels))
    { }

    internal GlobalMercator(string format, IEnumerable<Resolution> resolutions)
    {
        Name = "GlobalMercator";

        Format = format;
        YAxis = YAxis.TMS; //OSM
        Srs = "OSGEO:41001";

        foreach (var resolution in resolutions)
            Resolutions[resolution.Level] = resolution;

        OriginX = -ScaleFactor * TileSize;
        OriginY = -ScaleFactor * TileSize;

        Extent = new Extent(OriginX, OriginY, -OriginX, -OriginY);
    }

    private static List<Resolution> ToResolutions(int min, int max)
    {
        var results = new List<Resolution>(max - min + 1);
        for (var i = min; i <= max; i++)
        {
            results.Add(new Resolution(
                i,
                //2 * ScaleFactor: this is a hack, since first level is made up of 4 tiles
                2 * ScaleFactor / (1 << i),
                TileSize,
                TileSize,
                -ScaleFactor * TileSize,
                ScaleFactor * TileSize
            ));
        }

        return results;
    }

    private static Resolution[] ToResolutions(IList<int> levels)
    {
        var results = new Resolution[levels.Count];
        for (var i = 0; i < levels.Count; i++)
            results[i] = new Resolution(
                levels[i],
                //2 * ScaleFactor: this is a hack, since first level is made up of 4 tiles
                2 * ScaleFactor / (1 << levels[i]));

        return results;
    }

    /// <summary>
    /// Gets the Well-Known-Text representation of the spatial reference system
    /// </summary>
    public static string SrsWkt =>
        "PROJCS[\"WGS84 / Simple Mercator\", " +
        "GEOGCS[\"WGS 84\", " +
        "DATUM[\"WGS_1984\", SPHEROID[\"WGS_1984\",6378137,298.257223563]], " +
        "PRIMEM[\"Greenwich\",0], " +
        "UNIT[\"Decimal_Degree\", 0.0174532925199433]], " +
        "PROJECTION[\"Mercator_1SP\"], " +
        "PARAMETER[\"central_meridian\",0], " +
        "PARAMETER[\"false_easting\",0]," +
        "PARAMETER[\"false_northing\",0]," +
        "UNIT[\"Meter\",1]]";
}
