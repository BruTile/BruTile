// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Linq;
using BruTile.Predefined;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/tile-schemas.md.
/// </summary>
internal static class TileSchemaSample
{
    public static void Run()
    {
        ViewToTiles();
        Console.WriteLine();
        RowDirection();
        Console.WriteLine();
        SchemaOfYourOwn();
    }

    private static void ViewToTiles()
    {
        // --8<-- [start:view-to-tiles]
        var schema = new GlobalSphericalMercator();

        // The visible part of the map, in map units, on a map control of 400 by 300 pixels
        var view = new Extent(0, 6000000, 2000000, 7500000);
        var resolution = view.Width / 400; // 5000 map units per pixel

        foreach (var tileInfo in schema.GetTileInfos(view, resolution))
        {
            // What to request
            var index = tileInfo.Index;

            // Where to draw it, in pixels from the top left corner of the map control
            var left = (tileInfo.Extent.MinX - view.MinX) / resolution;
            var top = (view.MaxY - tileInfo.Extent.MaxY) / resolution;
            var size = tileInfo.Extent.Width / resolution;

            Console.WriteLine($"level {index.Level}, col {index.Col}, row {index.Row}: " +
                $"draw at ({left:F1}, {top:F1}), {size:F1} pixels wide");
        }
        // --8<-- [end:view-to-tiles]
    }

    private static void RowDirection()
    {
        // --8<-- [start:row-direction]
        var osm = new GlobalSphericalMercator(YAxis.OSM);
        var tms = new GlobalSphericalMercator(YAxis.TMS);

        // The north west quarter of the world is one tile at level 1
        var northWest = new Extent(-20037508, 0, 0, 20037508);

        Console.WriteLine($"OSM row: {osm.GetTileInfos(northWest, 1).Single().Index.Row}");
        Console.WriteLine($"TMS row: {tms.GetTileInfos(northWest, 1).Single().Index.Row}");
        // --8<-- [end:row-direction]

        // --8<-- [start:convert-row]
        // For a schema with 2^level rows, such as GlobalSphericalMercator. It works in both directions.
        static int FlipRow(int row, int level) => (1 << level) - 1 - row;
        // --8<-- [end:convert-row]

        Console.WriteLine($"OSM row 0 at level 1 is TMS row {FlipRow(0, 1)}");
    }

    private static void SchemaOfYourOwn()
    {
        // --8<-- [start:own-schema]
        // The first levels of the Dutch national tile schema, in the coordinate system EPSG:28992
        var schema = new TileSchema
        {
            Name = "Dutch national grid",
            Srs = "EPSG:28992",
            Format = "png",
            Extent = new Extent(-285401.92, 22598.08, 595401.92, 903401.92),
            OriginX = -285401.92,
            OriginY = 22598.08, // The bottom of row 0, because the rows are numbered upwards
            YAxis = YAxis.TMS
        };
        for (var level = 0; level < 5; level++)
            schema.Resolutions[level] = new Resolution(level, 3440.64 / (1 << level));

        schema.Validate(); // Throws when something is not set
        // --8<-- [end:own-schema]

        Console.WriteLine($"Tiles at level 1: {schema.GetTileInfos(schema.Extent, 1).Count()}");
    }
}
