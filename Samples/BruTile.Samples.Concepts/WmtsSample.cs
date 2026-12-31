// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using BruTile.Cache;
using BruTile.Wmts;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/wmts.md.
/// </summary>
internal static class WmtsSample
{
    public static async Task RunAsync()
    {
        using var webServer = new FakeWebServer("Resources/wmts-capabilities-pdok.xml");
        using var httpClient = new HttpClient(webServer);

        // --8<-- [start:parse]
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.2");

        using var stream = await httpClient.GetStreamAsync(
            "https://example.com/wmts?SERVICE=WMTS&REQUEST=GetCapabilities");
        var tileSources = WmtsCapabilitiesParser.Parse(stream);

        foreach (var source in tileSources.Take(5))
        {
            var info = (WmtsTileSchema)source.Schema;
            Console.WriteLine($"{info.Layer} | {info.Style} | {info.Format} | {info.TileMatrixSet} | {info.Srs}");
        }
        // --8<-- [end:parse]
        Console.WriteLine();

        // --8<-- [start:choose]
        var tileSource = tileSources.First(s => s.Schema is WmtsTileSchema
        {
            Layer: "brtachtergrondkaart",
            Format: "image/png",
            TileMatrixSet: "EPSG:25831:RWS"
        });
        tileSource.Attribution = new Attribution("The text that the service asks for");
        tileSource.PersistentCache = new FileCache("tile-cache/brtachtergrondkaart", "png", TimeSpan.FromDays(7));
        // --8<-- [end:choose]

        // --8<-- [start:levels]
        foreach (var resolution in tileSource.Schema.Resolutions.Values.Take(4))
            Console.WriteLine($"level {resolution.Level}: 1:{resolution.ScaleDenominator}, " +
                $"{resolution.UnitsPerPixel:0.##} units per pixel, " +
                $"origin ({resolution.Left:F0}, {resolution.Top:F0}), " +
                $"{resolution.MatrixWidth} x {resolution.MatrixHeight} tiles");
        // --8<-- [end:levels]
        Console.WriteLine();

        // --8<-- [start:url]
        var view = new Extent(500000, 5700000, 700000, 5800000); // In the coordinate system of the schema
        var tileInfo = tileSource.Schema.GetTileInfos(view, view.Width / 400).First();
        Console.WriteLine(tileSource.GetUrl(tileInfo));
        // --8<-- [end:url]

        var degrees = tileSources.First(s => s.Schema is WmtsTileSchema { TileMatrixSet: "GlobalCRS84Scale" })
            .Schema.Resolutions[0];
        Console.WriteLine();
        Console.WriteLine($"In degrees: 1:{degrees.ScaleDenominator}, {degrees.UnitsPerPixel:F4} units per pixel");
    }
}
