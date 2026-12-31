// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Net.Http;
using System.Threading.Tasks;
using BruTile.Predefined;
using BruTile.Tms;
using BruTile.Web;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/tms.md.
/// </summary>
internal static class TmsSample
{
    public static async Task RunAsync()
    {
        using var webServer = new FakeWebServer("Resources/tilemapresource.xml");
        using var httpClient = new HttpClient(webServer);

        // --8<-- [start:parse]
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.2");

        using var stream = await httpClient.GetStreamAsync("https://example.com/tms/1.0.0/landscape");
        var tileSource = TileMapParser.CreateTileSource(stream);

        Console.WriteLine($"{tileSource.Schema.Name}, {tileSource.Schema.Srs}, rows: {tileSource.Schema.YAxis}");
        Console.WriteLine(tileSource.GetUrl(new TileInfo { Index = new TileIndex(1, 0, 1) }));
        // --8<-- [end:parse]

        // --8<-- [start:url]
        var tileSourceFromUrl = new HttpTileSource(new GlobalSphericalMercator("png", YAxis.TMS, 0, 18),
            "https://example.com/tms/1.0.0/landscape/{z}/{x}/{y}.png",
            name: "Landscape");
        // --8<-- [end:url]
        Console.WriteLine(tileSourceFromUrl.GetUrl(new TileInfo { Index = new TileIndex(1, 0, 1) }));
    }
}
