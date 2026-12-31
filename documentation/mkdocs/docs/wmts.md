# WMTS

WMTS (Web Map Tile Service) is a [standard](https://www.ogc.org/standards/wmts/) for tile services. A WMTS service has a *capabilities document*, an XML file that lists its layers, coordinate systems, zoom levels and URLs. BruTile reads that document and creates the tile sources from it.

## When to use it

- **The service has a WMTS capabilities document.** You then do not have to fill in a schema or a URL yourself. This helps most when the service has a coordinate system or zoom levels of its own.
- **The service also has a plain `{z}/{x}/{y}` URL.** For a web map in EPSG:3857 that is simpler: use an `HttpTileSource` with that URL. See [Getting started](getting-started.md).

## Create the tile sources

Fetch the document and pass it to `WmtsCapabilitiesParser.Parse`:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmtsSample.cs:parse"
```

Output, for the capabilities document of a Dutch service in the tests of BruTile:

```console
brtachtergrondkaart | _null | image/png | EPSG:25831:RWS | urn:ogc:def:crs:EPSG::25831
brtachtergrondkaart | _null | image/png8 | EPSG:25831:RWS | urn:ogc:def:crs:EPSG::25831
brtachtergrondkaart | _null | image/png | EPSG:28992 | urn:ogc:def:crs:EPSG::28992
brtachtergrondkaart | _null | image/png8 | EPSG:28992 | urn:ogc:def:crs:EPSG::28992
top10nl | _null | image/png8 | EPSG:28992 | urn:ogc:def:crs:EPSG::28992
```

`Parse` does not fetch anything itself, so you can also pass a file. Write `SERVICE=WMTS` and `REQUEST=GetCapabilities` in the address yourself, unless the service gives you the address of a complete document.

### Choose the right one

You get one tile source for each combination of layer, style, format and *tile matrix set*. A tile matrix set is what WMTS calls a tile schema. So one layer often gives several tile sources, and they all have the same `Name`. Choose with the properties of `WmtsTileSchema`:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmtsSample.cs:choose"
```

- The tile matrix set has to be in the coordinate system of your map, because BruTile [does not transform coordinates](tile-schemas.md#brutile-does-not-transform-coordinates).
- The parser does not set an attribution or a [cache](caches.md). Set them on the tile source, as above.
- For headers such as `Referer`, pass `configureHttpRequestMessage` to `Parse`. The tile requests also need a [User-Agent](user-agent.md).

## Scale denominator and units per pixel

A WMTS document does not give the resolution of a level. It gives a *scale denominator*: 10000000 means a scale of 1:10000000. BruTile calculates the resolution from it:

```text
units per pixel = scale denominator × 0.00028 / meters per map unit
```

- 0.00028 is the size of a pixel in meters that the standard uses: 0.28 millimeter. It is not the size of a pixel on your screen.
- *Meters per map unit* depends on the coordinate system. It is 1 for a system in meters, and about 111319 for a system in degrees.

| Tile matrix set | Scale denominator | Units per pixel |
| --------------- | ----------------- | --------------- |
| `EPSG:25831:RWS`, in meters | 10000000 | 2800 meters |
| `GlobalCRS84Scale`, in degrees | 500000000 | 1.2576 degrees |

You normally need only `Resolution.UnitsPerPixel`. Pass units per pixel to `GetTileInfos`, never a scale denominator. `Resolution.ScaleDenominator` has the number of the document.

**Known shortcoming: an unknown coordinate system is read as meters.** BruTile knows the units of most EPSG codes and of `urn:ogc:def:crs:OGC:1.3:CRS84`. For any other system it takes meters, without a warning. When that system is in degrees, the units per pixel are about 111319 times too large, and a view gives the wrong tile.

To check this for a system in degrees, look at a level: `UnitsPerPixel` has to be about `ScaleDenominator` × 0.00028 / 111319. If it is `ScaleDenominator` × 0.00028, BruTile took meters.

## The schema

The schema of a WMTS tile source is a `WmtsTileSchema`. In most [tile schemas](tile-schemas.md) all levels have the same origin. In WMTS each level is a *tile matrix* with its own origin, tile size, and number of columns and rows:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmtsSample.cs:levels"
```

Output:

```console
level 0: 1:10000000, 2800 units per pixel, origin (-2404683, 8298458), 9 x 6 tiles
level 1: 1:5000000, 1400 units per pixel, origin (-2404683, 8298458), 17 x 12 tiles
level 2: 1:2500000, 700 units per pixel, origin (-2404683, 8119258), 34 x 23 tiles
level 3: 1:1000000, 280 units per pixel, origin (-2404683, 8083418), 85 x 57 tiles
```

Do not assume what is true for most web maps:

- **The origin can differ per level.** Here it moves down at level 2 and 3. Use `GetOriginX(level)` and `GetOriginY(level)`.
- **A level does not always have twice the resolution of the one before.** Here level 3 has 2.5 times that of level 2.
- **Level 0 is not always one tile.** Use `GetMatrixWidth(level)` and `GetMatrixHeight(level)`.

The other parts:

- **Rows:** always `YAxis.OSM`. Row 0 is at the top, and the origin is the top left corner.
- **Levels:** BruTile numbers them from 0, starting with the largest scale denominator. In the document a level has a name, such as `EPSG:25831:RWS:2`. BruTile puts that name in the URL for you.
- **Extent:** the bounding box of the tile matrix set. When it has none, or one in another coordinate system, it is the area of the tiles of the most detailed level. That can be smaller than the area of the other levels. It is not the area of the layer.
- **Coordinate system:** `Srs` is the text of the document, for example `urn:ogc:def:crs:EPSG::25831`. For only the number, use `SupportedSRS.Identifier`.

`GetTileInfos` works as for every schema, so you do not need these details to draw a map:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmtsSample.cs:url"
```

Output:

```console
http://geodata.nationaalgeoregister.nl/tiles/service/wmts/top10nl?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0&LAYER=brtachtergrondkaart&STYLE=_null&TILEMATRIXSET=EPSG:25831:RWS&TILEMATRIX=EPSG:25831:RWS:2&TILEROW=12&TILECOL=16&FORMAT=image/png
```

## What BruTile does and does not do

- **URLs:** it uses the URL templates of the layer (`ResourceURL`) when there are any, and otherwise the `GetTile` operation of the service. When there are several, it uses them in turn.
- **Only images:** formats that do not start with `image/` are skipped, for example vector tiles.
- **Layers without a style are skipped.**
- **No dimensions:** a template with another tag, such as `{Time}`, keeps that tag in the URL.
- **No area of the layer:** the bounding box and the tile limits of a layer are not read. So you can get tiles that the service does not have.

## Common mistakes

- **Taking the first tile source.** It can have another coordinate system than your map. Choose the tile matrix set.
- **Requests fail outside the area of the layer.** `GetTileAsync` throws an `HttpRequestException` when the service answers with an error such as 404. Handle it per tile, so that one missing tile does not stop the others.
- **`Schema.Extent` has x and y swapped.** Documents do not agree on the order in a bounding box. By default BruTile reads x first. Pass `BoundingBoxAxisOrderInterpretation.CRS` to `Parse` to use the order of the coordinate system. This changes only the extent, not the origins.
- **You get no tiles, or the wrong ones, because an origin has x and y swapped.** BruTile reads the origin of each level in the official axis order of the coordinate system, as far as it knows that order. Some documents write x first for a system that officially has y first. The origins are then swapped, and no option changes this. Compare `GetOriginX` and `GetOriginY` with the area where you expect the map.
- **Passing the wrong URL.** `Parse` throws when it gets something else than a WMTS document, such as an HTML page or a WMS document.
- **One bad coordinate system stops everything.** When a layer uses a tile matrix set with a coordinate system that BruTile can not split into an authority and a code, `Parse` throws "Sequence contains no matching element" for the whole document.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/WmtsSample.cs) when the documentation is built.
