// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BruTile.MbTiles;
using BruTile.Predefined;
using BruTile.Web;
using SQLite;

namespace BruTile.GettingStarted;

internal class Program
{
    private static async Task Main()
    {
        // The 'getting started' page of the documentation shows the code of this file. It includes the
        // sections between the '--8<-- [start:name]' and '--8<-- [end:name]' comments, so a change here
        // changes the documentation. Keep the section names in sync with
        // documentation/mkdocs/docs/getting-started.md.

        // 1) Create a tile source

        // --8<-- [start:tile-source]
        // This is an example that creates the OpenStreetMap tile source:
        var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
            "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
            name: "OSM");
        // --8<-- [end:tile-source]

        // 2) Calculate which tiles you need

        // --8<-- [start:tile-infos]
        // The extent of the visible map changes but lets start with the whole world
        var extent = new Extent(-20037508, -20037508, 20037508, 20037508);
        var screenWidthInPixels = 400; // The width of the map on screen in pixels
        var resolution = extent.Width / screenWidthInPixels;
        var tileInfos = tileSource.Schema.GetTileInfos(extent, resolution);
        // --8<-- [end:tile-infos]

        // 3) Fetch the tiles from the service

        // --8<-- [start:fetch]
        Console.WriteLine("Show tile info");
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("User-Agent", "User-Agent-For-BruTile-GettingStarted-Sample");
        foreach (var tileInfo in tileInfos)
        {
            var tile = await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);

            Console.WriteLine(
                $"tile col: {tileInfo.Index.Col}, " +
                $"tile row: {tileInfo.Index.Row}, " +
                $"tile level: {tileInfo.Index.Level} , " +
                $"tile size {tile?.Length ?? 0}");
        }
        // --8<-- [end:fetch]

        // 4) Try some of the known tile sources

        // --8<-- [start:known-tile-sources]
        // You can easily create an ITileSource for a number of predefined tile servers
        // with single line statements like:
        var tileSource1 = KnownTileSources.Create(); // The default is OpenStreetMap
        var tileSource2 = KnownTileSources.Create(KnownTileSource.BingAerial);
        var tileSource3 = KnownTileSources.Create(KnownTileSource.BingHybrid);
        var tileSource4 = KnownTileSources.Create(KnownTileSource.StamenTonerLite);
        var tileSource5 = KnownTileSources.Create(KnownTileSource.EsriWorldShadedRelief);
        // --8<-- [end:known-tile-sources]

        // 5) Use MBTiles, the sqlite format for tile data, to work with tiles stored on your device.

        // --8<-- [start:mbtiles]
        var mbTilesTileSource = new MbTilesTileSource(new SQLiteConnectionString("Resources/world.mbtiles", false));
        var mbTilesTile = await mbTilesTileSource.GetTileAsync(new TileInfo { Index = new TileIndex(0, 0, 0) });
        Console.WriteLine();
        Console.WriteLine("MBTiles");
        Console.WriteLine($"This is a byte array of an image file loaded from MBTiles with size: {mbTilesTile?.Length ?? 0}");
        // --8<-- [end:mbtiles]
    }
}
