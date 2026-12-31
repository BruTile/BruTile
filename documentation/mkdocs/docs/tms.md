# TMS

TMS (Tile Map Service) is a [specification](https://wiki.osgeo.org/wiki/Tile_Map_Service_Specification) for tile services with URLs like `https://example.com/tms/1.0.0/landscape/{z}/{x}/{y}.png`. That looks the same as the URL of OpenStreetMap, but **the rows are numbered from the bottom**.

## When to use it

- The service says that it is TMS, or the tiles were made with a tool that writes TMS.
- You see [north and south swapped](tile-schemas.md#north-and-south-are-swapped) with a `{z}/{x}/{y}` URL. The service then probably uses TMS rows.

## From a URL

For tiles in EPSG:3857 with the usual zoom levels, use an `HttpTileSource` with `YAxis.TMS`:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TmsSample.cs:url"
```

This is the simplest way, and you need no document of the service.

## From the document of the service

A TMS service describes each map in an XML document with the root `TileMap`. It has the coordinate system, extent, origin, tile size and levels. Use it when the map has a coordinate system or zoom levels of its own:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TmsSample.cs:parse"
```

Output:

```console
Landscape, EPSG:3857, rows: TMS
https://example.com/tms/1.0.0/landscape/1/1/0.png
```

`CreateTileSource` has more arguments:

- `overrideUrl`: a base URL for the tiles, used in place of the URLs in the document. BruTile then adds `/{level}/{column}/{row}.{format}` to it.
- `customParameters`: parameters that are added to the URL of each tile.
- `persistentCache`: a [cache](caches.md).
- `configureHttpRequestMessage`: adds headers to the tile requests, such as a [User-Agent](user-agent.md).

### Find the document of a map

A TMS service has three kinds of documents. Each one links to the next:

| Document | Read it with | What you get |
| -------- | ------------ | ------------ |
| The list of services | `TmsRootParser.CreateFromResource` | The URL, title and version of each service |
| A service, with its maps | `TileMapService.CreateFromResource` | The URL, title and coordinate system of each map |
| A map | `TileMapParser.CreateTileSource` | The tile source |

If you have the URL of the map, you need only the last one.

## The schema

- **Rows:** `YAxis.TMS`. Row 0 is at the bottom, and the origin is the bottom left corner.
- **Levels:** the `order` of each `TileSet` in the document is the zoom level. Its `units-per-pixel` is the resolution, so there is nothing to convert.
- **Coordinate system, extent, origin and tile size:** as in the document, the same for all levels.
- **Format:** the file extension, for example `png`. BruTile puts it at the end of the URL.

See [Tile schemas](tile-schemas.md) for what these mean.

## Common mistakes

- **Using the default schema.** `new GlobalSphericalMercator()` has `YAxis.OSM`. Pass `YAxis.TMS`.
- **Using `YAxis.TMS` for every URL with "tms" in it.** Some services use that name and number the rows from the top. Look at a tile at level 1 to be sure: with TMS, `1/0/0` is the south west of the world.
- **A document with relative URLs.** The `href` of each `TileSet` has to be a full URL. With a relative one, such as `href="0"`, `CreateTileSource` throws a `UriFormatException`, also when you pass `overrideUrl`. Create the tile source from a URL instead.
- **Using `TileMapParser.CreateTileSourceAsync`.** Despite its name you can not `await` it: it returns `void` and calls your callback with the tile source or the error. It fetches the document without a User-Agent, and it has no argument for a cache or headers. Fetch the document yourself, as above.
- **Showing `Name`.** The tile source has an empty name. The title of the map is in `Schema.Name`.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/TmsSample.cs) when the documentation is built.
