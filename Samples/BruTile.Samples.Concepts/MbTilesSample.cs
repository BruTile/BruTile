// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.IO;
using System.Threading.Tasks;
using BruTile.MbTiles;
using SQLite;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/mbtiles.md.
/// </summary>
internal static class MbTilesSample
{
    public static async Task RunAsync()
    {
        // --8<-- [start:open]
        var tileSource = new MbTilesTileSource(new SQLiteConnectionString("Resources/world.mbtiles", false));

        Console.WriteLine($"Name: {tileSource.Name}");
        Console.WriteLine($"Levels: {string.Join(", ", tileSource.Schema.Resolutions.Keys)}");
        Console.WriteLine($"Format: {tileSource.Schema.Format}");
        Console.WriteLine($"Rows: {tileSource.Schema.YAxis}");
        // --8<-- [end:open]

        // --8<-- [start:read]
        // The visible part of the map, in meters in EPSG:3857, on a map control of 400 by 300 pixels
        var view = new Extent(0, 6000000, 2000000, 7500000);

        foreach (var tileInfo in tileSource.Schema.GetTileInfos(view, view.Width / 400))
        {
            var tile = await tileSource.GetTileAsync(tileInfo); // Null when the file does not have the tile
            Console.WriteLine($"level {tileInfo.Index.Level}, col {tileInfo.Index.Col}, row {tileInfo.Index.Row}: " +
                $"{tile?.Length ?? 0} bytes");
        }
        // --8<-- [end:read]

        // --8<-- [start:options]
        var tileSourceFromTiles = new MbTilesTileSource(
            new SQLiteConnectionString("Resources/world.mbtiles", false),
            determineZoomLevelsFromTilesTable: true,
            determineTileRangeFromTilesTable: true);
        // --8<-- [end:options]
        Console.WriteLine($"Levels in the tiles table: {tileSourceFromTiles.Schema.Resolutions.Count}");

        // --8<-- [start:close]
        var connectionString = new SQLiteConnectionString("Resources/world.mbtiles", false);
        await new SQLiteAsyncConnection(connectionString).CloseAsync();
        // --8<-- [end:close]

        // Throws when the file is still open
        using (File.Open("Resources/world.mbtiles", FileMode.Open, FileAccess.Read, FileShare.None))
            Console.WriteLine("The file is closed");
    }
}
