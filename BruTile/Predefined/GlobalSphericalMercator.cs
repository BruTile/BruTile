// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;

namespace BruTile.Predefined;

/// <summary>
/// The tile schema that most web maps use, such as OpenStreetMap, Bing Maps and Esri. It is also called Web Mercator. The
/// coordinate system is EPSG:3857 and the tiles are 256 by 256 pixels.
/// </summary>
/// <remarks>
/// At zoom level 0 one tile covers the whole world, except the areas near the poles. Each next level has twice as many
/// columns and rows. All coordinates are in meters in EPSG:3857, from about -20037508 to 20037508 in both directions. They
/// are not degrees: transform longitude and latitude to EPSG:3857 yourself, BruTile does not do that.
/// <para>
/// Without arguments the schema has the zoom levels 0 to 19, the format 'png' and rows that are numbered downwards
/// (<see cref="YAxis.OSM"/>).
/// </para>
/// </remarks>
public class GlobalSphericalMercator : TileSchema
{
    private const double ScaleFactor = 78271.51696401953125;
    private const string DefaultFormat = "png";
    private const int DefaultMinZoomLevel = 0;
    private const int DefaultMaxZoomLevel = 19;
    private const int TileSize = 256;

    // The default for YAxis is YAxis.OSM for all constructors

    /// <summary>
    /// Creates the schema with a format, a direction of the rows and a range of zoom levels.
    /// </summary>
    /// <remarks>
    /// Pass at least one of the zoom levels. A call with only a format, or only a format and a direction, does not compile,
    /// because it also fits the constructor that takes a list of zoom levels.
    /// </remarks>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    /// <param name="yAxis">The direction in which the rows are numbered. Most web maps use <see cref="YAxis.OSM"/>, TMS and
    /// MBTiles use <see cref="YAxis.TMS"/>.</param>
    /// <param name="minZoomLevel">The lowest zoom level.</param>
    /// <param name="maxZoomLevel">The highest zoom level. It is part of the schema.</param>
    /// <param name="name">The name of the schema. Null gives 'GlobalSphericalMercator'.</param>
    public GlobalSphericalMercator(string format = DefaultFormat, YAxis yAxis = YAxis.OSM, int minZoomLevel = DefaultMinZoomLevel, int maxZoomLevel = DefaultMaxZoomLevel, string? name = null) :
        this(ToResolutions(minZoomLevel, maxZoomLevel), format, yAxis, name)
    { }

    /// <summary>
    /// Creates the schema with a direction of the rows and a range of zoom levels. The format is 'png'.
    /// </summary>
    /// <param name="yAxis">The direction in which the rows are numbered. Most web maps use <see cref="YAxis.OSM"/>, TMS and
    /// MBTiles use <see cref="YAxis.TMS"/>.</param>
    /// <param name="minZoomLevel">The lowest zoom level.</param>
    /// <param name="maxZoomLevel">The highest zoom level. It is part of the schema.</param>
    /// <param name="name">The name of the schema. Null gives 'GlobalSphericalMercator'.</param>
    public GlobalSphericalMercator(YAxis yAxis = YAxis.OSM, int minZoomLevel = DefaultMinZoomLevel, int maxZoomLevel = DefaultMaxZoomLevel, string? name = null) :
        this(ToResolutions(minZoomLevel, maxZoomLevel), DefaultFormat, yAxis, name)
    { }

    /// <summary>
    /// Creates the schema with a range of zoom levels. The format is 'png' and the rows are numbered downwards
    /// (<see cref="YAxis.OSM"/>).
    /// </summary>
    /// <param name="minZoomLevel">The lowest zoom level.</param>
    /// <param name="maxZoomLevel">The highest zoom level. It is part of the schema.</param>
    /// <param name="name">The name of the schema. Null gives 'GlobalSphericalMercator'.</param>
    public GlobalSphericalMercator(int minZoomLevel = DefaultMinZoomLevel, int maxZoomLevel = DefaultMaxZoomLevel, string? name = null) :
        this(ToResolutions(minZoomLevel, maxZoomLevel), DefaultFormat, YAxis.OSM, name)
    { }

    /// <summary>
    /// Creates the schema with the zoom levels 0 to 19. The format is 'png' and the rows are numbered downwards
    /// (<see cref="YAxis.OSM"/>).
    /// </summary>
    public GlobalSphericalMercator() :
        this(ToResolutions(DefaultMinZoomLevel, DefaultMaxZoomLevel))
    { }

    /// <summary>
    /// Creates the schema with a list of zoom levels, and optionally for a part of the world.
    /// </summary>
    /// <param name="format">The image format of the tiles, for example 'png'.</param>
    /// <param name="yAxis">The direction in which the rows are numbered. Most web maps use <see cref="YAxis.OSM"/>, TMS and
    /// MBTiles use <see cref="YAxis.TMS"/>.</param>
    /// <param name="zoomLevels">The zoom levels. Null gives the levels 0 to 19.</param>
    /// <param name="name">The name of the schema. Null gives 'GlobalSphericalMercator'.</param>
    /// <param name="extent">The area for which there are tiles, in meters in EPSG:3857. The default is the whole world. It has
    /// no influence on the numbers of the columns and rows.</param>
    public GlobalSphericalMercator(string format = DefaultFormat, YAxis yAxis = YAxis.OSM, IEnumerable<int>? zoomLevels = null, string? name = null, Extent extent = default) :
        this(ToResolutions(zoomLevels), format, yAxis, name, extent)
    { }

    private GlobalSphericalMercator(IEnumerable<KeyValuePair<string, Resolution>> resolutions, string format = DefaultFormat,
                                     YAxis yAxis = YAxis.OSM, string? name = null, Extent extent = default)
    {
        Name = name ?? "GlobalSphericalMercator";
        Format = format;
        YAxis = yAxis;
        Srs = "EPSG:3857";

        foreach (var resolution in resolutions)
        {
            Resolutions[resolution.Value.Level] = resolution.Value;
        }

        OriginX = -ScaleFactor * TileSize;
        OriginY = -ScaleFactor * TileSize;

        Extent = extent == default ? new Extent(OriginX, OriginY, -OriginX, -OriginY) : extent;

        if (yAxis == YAxis.OSM) OriginY = -OriginY; // OSM has an inverted Y-axis
    }

    private static IEnumerable<KeyValuePair<string, Resolution>> ToResolutions(int min, int max)
    {
        var list = new List<int>();
        for (var i = min; i <= max; i++) list.Add(i);
        return ToResolutions(list);
    }

    private static IEnumerable<KeyValuePair<string, Resolution>> ToResolutions(IEnumerable<int>? zoomLevels)
    {
        if (zoomLevels == null) return ToResolutions(DefaultMinZoomLevel, DefaultMaxZoomLevel);

        var dictionary = new Dictionary<string, Resolution>();
        foreach (var level in zoomLevels)
        {
            var unitsPerPixel = 2 * ScaleFactor / (1 << level);
            dictionary[level.ToString()] = new Resolution(level, unitsPerPixel);
        }
        return dictionary;
    }
}
