# BruTile

BruTile is a .NET library to access map tile services such as OpenStreetMap, WMTS, TMS and WMS-C. It calculates which tiles are needed for a map view and fetches them as raw image data.

BruTile has no dependency on a UI framework and does not display tiles. To show a map, use a mapping library such as [Mapsui](https://github.com/Mapsui/Mapsui), which is built on BruTile, or draw the tiles yourself.

## Install

```
dotnet add package BruTile
```

## Use

```csharp
using System.Net.Http;
using System.Threading;
using BruTile;
using BruTile.Predefined;
using BruTile.Web;

// 1) Create a tile source. This one is OpenStreetMap.
var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
    "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
    name: "OSM");

// 2) Calculate which tiles are needed for an extent and a resolution (map units per pixel).
var extent = new Extent(-20037508, -20037508, 20037508, 20037508);
var screenWidthInPixels = 400; // The width of the map on screen in pixels
var resolution = extent.Width / screenWidthInPixels;
var tileInfos = tileSource.Schema.GetTileInfos(extent, resolution);

// 3) Fetch the tiles. A tile is the content of an image file, as a byte array.
using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("User-Agent", "User-Agent-For-BruTile-GettingStarted-Sample");
foreach (var tileInfo in tileInfos)
{
    var tile = await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
}
```

## Good to know

- **Set a User-Agent that is specific to your application.** BruTile does not fetch a tile without one, because tile services such as OpenStreetMap block requests that have none. An app that runs in the browser (WebAssembly) cannot set it and does not need to. See [User-Agent](https://brutile.github.io/BruTile/user-agent/).
- **Predefined tile sources.** `KnownTileSources.Create(KnownTileSource.OpenStreetMap)` creates a tile source in one line. Some services need your own API key; `KnownTileSources.RequiresApiKey` tells which. See [Predefined tile sources](https://brutile.github.io/BruTile/predefined-tile-sources/).
- **Tile services.** WMTS, TMS, OSM style URL templates, WMS-C, tiled requests to a WMS, Bing quadkeys and the ArcGIS tile server.
- **Tiles in a file.** [BruTile.MbTiles](https://www.nuget.org/packages/BruTile.MbTiles/) reads MBTiles files, [BruTile.Osmdroid](https://www.nuget.org/packages/BruTile.Osmdroid/) reads Osmdroid sqlite files.

## More

- [Documentation](https://brutile.github.io/BruTile/), which starts with [Getting Started](https://brutile.github.io/BruTile/getting-started/)
- [Release notes](https://github.com/BruTile/BruTile/releases)
- [Source code and issues](https://github.com/BruTile/BruTile)
