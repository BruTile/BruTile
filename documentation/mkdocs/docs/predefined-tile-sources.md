# Predefined tile sources

`KnownTileSources.Create` creates a tile source for a number of public tile services, so that you can see BruTile work without looking up a URL:

```c#
var tileSource = KnownTileSources.Create(KnownTileSource.EsriWorldTopo);
```

The predefined sources are examples. BruTile does not own these services and has no agreement with them. Before you use one in your application, read the terms of the service, and set a [User-Agent](user-agent.md) of your own.

## API keys

Some services need an API key. BruTile has no API keys of its own, and its samples do not contain one. You get a key from the tile service, under its terms, and pass it with the `apiKey` argument:

```c#
var tileSource = KnownTileSources.Create(KnownTileSource.OpenCycleMap, apiKey: "your-api-key");
```

BruTile puts the key in the URL of each tile request, in the place where the service expects it.

| Source | API key | Where to get it |
| ------ | ------- | --------------- |
| `OpenStreetMap` | No | |
| `OpenCycleMap`, `OpenCycleMapTransport` | Yes. Without a key the tiles have "API Key Required" printed on them. | [Thunderforest](https://www.thunderforest.com/) |
| `BingAerial`, `BingHybrid`, `BingRoads` | Yes, according to the terms of Bing Maps. | Microsoft |
| `BingAerialStaging`, `BingHybridStaging`, `BingRoadsStaging` | Obsolete. The staging server of Bing Maps does not serve tiles anymore. Use the three Bing sources above. | |
| `StamenToner`, `StamenTonerLite`, `StamenWatercolor`, `StamenTerrain` | Yes. Without a key the tile request fails with HTTP status 401. | [Stadia Maps](https://stadiamaps.com/), which serves the Stamen styles since 2023 |
| `Esri...` | No | |
| `BKGTopPlusColor`, `BKGTopPlusGrey` | No | |
| `HereNormal`, `HereSatellite`, `HereHybrid`, `HereTerrain` | Yes. Without a key the tile request fails with HTTP status 401. | [HERE](https://www.here.com/platform), for its Raster Tile API v3 |

Sources that need no key ignore the `apiKey` argument.

### Tell your user that a key is missing

A map that stays empty looks like a bug. `KnownTileSources.RequiresApiKey` tells you which sources give no usable tiles without a key, so that your application can say so:

```c#
if (KnownTileSources.RequiresApiKey(KnownTileSource.StamenToner) && apiKey is null)
    ShowMessage("This tile source needs an API key of its tile service.");
```

It is true for the OpenCycleMap, Stamen and Here sources. It is false for the Bing sources: the terms of Bing Maps ask for a key, but the tiles are served without one.

When a key is missing or not valid, most services answer with HTTP status 401 or 403. `GetTileAsync` then throws an `HttpRequestException` with that `StatusCode`. Catch it and show the reason. The sample BruTile.Demo does both: it labels the sources that need a key, has a box to type your key in, and shows a message when the tile service refuses a request.

## A service that is not in the list

A predefined source is no more than an `HttpTileSource` with a URL template. You can create one for any service that uses such a URL, with the key in the template:

```c#
var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
    "https://example.com/tiles/{z}/{x}/{y}.png?key={k}",
    apiKey: "your-api-key",
    name: "My tile service");
```

The tags in the template are `{z}`, `{x}` and `{y}` for the zoom level, column and row, `{k}` for the API key, `{s}` for one of the server nodes, and `{quadkey}` for the quadkey that Bing uses. See [KnownTileSources.cs](https://github.com/BruTile/BruTile/blob/main/BruTile/Predefined/KnownTileSources.cs) for how the predefined sources are defined.
