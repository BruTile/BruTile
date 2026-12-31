# Tile schemas

A tile schema describes how a map is divided into tiles. BruTile uses it to calculate which tiles you need for the part of the map that is visible, and where each tile belongs on the map.

Every tile source has one, in `ITileSource.Schema`. For most web maps it is a `GlobalSphericalMercator`.

## The parts of a schema

| Part | What it is | In `ITileSchema` |
| ---- | ---------- | ---------------- |
| Coordinate system | The system of all coordinates in the schema, for example `EPSG:3857`. Its units are the *map units*, for example meters. | `Srs` |
| Extent | The area for which there are tiles, in map units. | `Extent` |
| Zoom levels | Each level has a number and a resolution. | `Resolutions` |
| Resolution | The number of map units per pixel. A lower value shows more detail. | `Resolution.UnitsPerPixel` |
| Tile size | The width and height of a tile in pixels, often 256 by 256. | `GetTileWidth`, `GetTileHeight` |
| Origin | The point from which the columns and rows are counted, in map units. | `GetOriginX`, `GetOriginY` |
| Row direction | Whether the row numbers increase upwards or downwards. | `YAxis` |

This is how they fit together:

- A tile covers *tile size × resolution* map units. At level 0 of `GlobalSphericalMercator` that is 256 pixels × 156543 meters per pixel, about 40075017 meters: the whole width of the map in one tile.
- In `GlobalSphericalMercator` the resolution is halved at each next level, so there are twice as many columns and rows. Other schemas can have other steps.
- Column 0 starts at the origin, and the columns are numbered to the right. Row 0 also starts at the origin, and the rows are numbered up or down.
- The extent does not change the numbers. When a schema covers only a part of the world, its first column and row are usually not 0.

X increases to the right and Y increases upwards, whatever the row direction is.

## BruTile does not transform coordinates

All coordinates that you pass to a schema must be in the coordinate system of that schema. `GlobalSphericalMercator` uses meters in EPSG:3857, from about -20037508 to 20037508. If you have longitude and latitude in degrees, transform them first, with your mapping library or another library.

With degrees you get no error. The whole world is then read as an area of 360 by 180 meters near the point where longitude and latitude are 0.

## From a view to tiles

`GetTileInfos` needs two things: the extent of the view in map units, and the resolution of the view. The resolution is the width of the view in map units divided by its width in pixels.

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TileSchemaSample.cs:view-to-tiles"
```

Output:

```console
level 5, col 16, row 10: draw at (0.0, -2.8), 250.5 pixels wide
level 5, col 16, row 11: draw at (0.0, 247.7), 250.5 pixels wide
level 5, col 17, row 10: draw at (250.5, -2.8), 250.5 pixels wide
level 5, col 17, row 11: draw at (250.5, 247.7), 250.5 pixels wide
```

A `TileInfo` has both things that you need for a tile:

- `Index`: the column, row and zoom level. The tile source uses it to request the tile.
- `Extent`: the area that the tile covers, in map units. Use it to draw the tile in the right place.

Good to know:

- **You have to scale the tiles.** BruTile takes the level with the resolution that is nearest to that of the view. Here that is level 5, with 4892 map units per pixel, for a view with 5000. So a tile of 256 pixels is drawn 250.5 pixels wide.
- **Tiles reach outside the view.** You get whole tiles, so the first row starts 2.8 pixels above the view.
- **Outside the extent of the schema there are no tiles.** The result is then empty.
- **Be careful when the lowest level is not 0.** When the view is zoomed out further than the lowest level, BruTile still uses that level. If that is level 10, a view of the whole world gives 1024 × 1024 tiles.
- **Mind the type of the second argument.** An `int` is a zoom level, a `double` is a resolution. So `GetTileInfos(view, 2)` gives level 2, and `GetTileInfos(view, 2.0)` gives the level for 2 map units per pixel.

## The direction of the rows

There are two ways to number the rows, and tile services use both:

- `YAxis.OSM`: row 0 is at the top. OpenStreetMap, WMTS and most services with a `{z}/{x}/{y}` URL use this.
- `YAxis.TMS`: row 0 is at the bottom. TMS and MBTiles use this.

This is the world at level 1, with the column and row of each tile:

```text
        YAxis.OSM                       YAxis.TMS

origin
     o-------+-------+               +-------+-------+
     | col 0 | col 1 |               | col 0 | col 1 |
     | row 0 | row 0 |   north       | row 1 | row 1 |
     +-------+-------+               +-------+-------+
     | col 0 | col 1 |               | col 0 | col 1 |
     | row 1 | row 1 |   south       | row 0 | row 0 |
     +-------+-------+               o-------+-------+
                                origin
```

The same place has another row number:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TileSchemaSample.cs:row-direction"
```

Output:

```console
OSM row: 0
TMS row: 1
```

### North and south are swapped

If the tiles of the north show up in the south, the schema has the wrong `YAxis`. At level 0 you do not see it, because there is only one row.

- Create the schema with the row direction of the service, for example `new GlobalSphericalMercator(YAxis.TMS)`.
- Do not change the row numbers yourself. `HttpTileSource` puts `Index.Row` in the URL as it is, so with the right `YAxis` the URL is right too.
- `GlobalSphericalMercator` has `YAxis.OSM` when you do not pass a direction. A new `TileSchema` has `YAxis.TMS`.

If you have a row number from somewhere else, you can convert it:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TileSchemaSample.cs:convert-row"
```

## Which schema to use

- **A web map:** `GlobalSphericalMercator`. You can pass the zoom levels, the row direction, the format and an extent.
- **A predefined tile source:** nothing to do, [KnownTileSources](predefined-tile-sources.md) creates the schema.
- **A service with a capabilities document:** BruTile creates the schema from it. See [WMTS](wmts.md), [TMS](tms.md) and [WMS-C](wms.md#use-a-wms-c).
- **Another service with its own coordinate system:** fill in a `TileSchema` yourself, with the values that the service gives.

```c#
--8<-- "Samples/BruTile.Samples.Concepts/TileSchemaSample.cs:own-schema"
```

`OriginY` is the bottom of row 0 with `YAxis.TMS`, and the top of row 0 with `YAxis.OSM`.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/TileSchemaSample.cs) when the documentation is built.
