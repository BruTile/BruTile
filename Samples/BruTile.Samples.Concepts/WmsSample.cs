// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using BruTile.Predefined;
using BruTile.Web;
using BruTile.Wms;
using BruTile.Wmsc;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/wms.md.
/// </summary>
internal static class WmsSample
{
    public static async Task RunAsync()
    {
        CreateWmsTileSource();
        Console.WriteLine();
        await ReadWmsCapabilitiesAsync();
        Console.WriteLine();
        await ReadWmscCapabilitiesAsync();
    }

    private static void CreateWmsTileSource()
    {
        // --8<-- [start:wms]
        // The format has to be a MIME type here, because it goes into the URL
        var schema = new GlobalSphericalMercator("image/png", YAxis.OSM, 0, 18);

        var urlBuilder = new WmscUrlBuilder("https://example.com/wms", schema,
            layers: ["roads", "rivers"],
            styles: ["", ""], // The default style of each layer
            customParameters: new Dictionary<string, string> { ["TRANSPARENT"] = "TRUE" },
            version: "1.3.0");

        var tileSource = new HttpTileSource(schema, urlBuilder, name: "Roads and rivers");
        // --8<-- [end:wms]

        Console.WriteLine(tileSource.GetUrl(new TileInfo { Index = new TileIndex(1, 0, 1) }));
    }

    private static async Task ReadWmsCapabilitiesAsync()
    {
        using var webServer = new FakeWebServer("Resources/wms_topplus_web_open.xml");
        using var httpClient = new HttpClient(webServer);
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.2");

        // --8<-- [start:wms-capabilities]
        using var stream = await httpClient.GetStreamAsync(
            "https://example.com/wms?SERVICE=WMS&REQUEST=GetCapabilities&VERSION=1.3.0");
        var capabilities = new WmsCapabilities(stream);

        Console.WriteLine($"Version: {capabilities.Version.VersionString}");
        Console.WriteLine($"Formats: {string.Join(", ", capabilities.Capability.Request.GetMap.Format.Take(3))}");
        foreach (var layer in capabilities.Capability.Layer.ChildLayers.Take(3))
            Console.WriteLine($"Layer: {layer.Name}, EPSG:3857: {layer.CRS.Contains("EPSG:3857")}");
        // --8<-- [end:wms-capabilities]
    }

    private static async Task ReadWmscCapabilitiesAsync()
    {
        using var webServer = new FakeWebServer("Resources/WmscCapabilities_1_1_1.xml");
        using var httpClient = new HttpClient(webServer);
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.2");

        // --8<-- [start:wmsc]
        using var stream = await httpClient.GetStreamAsync(
            "https://example.com/wms-c?SERVICE=WMS&REQUEST=GetCapabilities&VERSION=1.1.1");
        var tileSources = WmscCapabilitiesParser.Parse(XDocument.Load(stream)).ToList();

        var tileSource = tileSources.First(s => s.Schema.Name == "boston"); // The names of the layers
        Console.WriteLine($"{tileSource.Schema.Srs}, {tileSource.Schema.Format}, " +
            $"{tileSource.Schema.Resolutions.Count} levels, rows: {tileSource.Schema.YAxis}");
        // --8<-- [end:wmsc]
    }
}
