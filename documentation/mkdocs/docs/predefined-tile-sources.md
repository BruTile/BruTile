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
| `Esri...` | No | |
| `BKGTopPlusColor`, `BKGTopPlusGrey` | No | |
| `Here...` | Yes | HERE |

Sources that need no key ignore the `apiKey` argument.

## A service that is not in the list

A predefined source is no more than an `HttpTileSource` with a URL template. You can create one for any service that uses such a URL, with the key in the template:

```c#
var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
    "https://example.com/tiles/{z}/{x}/{y}.png?key={k}",
    apiKey: "your-api-key",
    name: "My tile service");
```

The tags in the template are `{z}`, `{x}` and `{y}` for the zoom level, column and row, `{k}` for the API key, `{s}` for one of the server nodes, and `{quadkey}` for the quadkey that Bing uses. See [KnownTileSources.cs](https://github.com/BruTile/BruTile/blob/main/BruTile/Predefined/KnownTileSources.cs) for how the predefined sources are defined.
