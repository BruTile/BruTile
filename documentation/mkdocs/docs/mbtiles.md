# MBTiles

An [MBTiles](https://github.com/mapbox/mbtiles-spec) file is a sqlite database with map tiles. With the package BruTile.MbTiles you can use one as a tile source, for maps that work without a network.

```
dotnet add package BruTile.MbTiles
```

BruTile reads MBTiles files. It does not create them or write to them.

## Open a file

```c#
--8<-- "Samples/BruTile.Samples.Concepts/MbTilesSample.cs:open"
```

Output:

```console
Name: world
Levels: 0, 1, 2, 3, 4, 5, 6
Format: Png
Rows: TMS
```

- `SQLiteConnectionString` is a class of the package [sqlite-net-pcl](https://github.com/praeclarum/sqlite-net), in the namespace `SQLite`. BruTile.MbTiles brings that package along.
- The constructor throws a `FileNotFoundException` when the file does not exist. It needs the path of a file on disk, so a file that is packed inside your app has to be copied to disk first.

### Do not call Batteries.Init

Older examples call `SQLitePCL.Batteries.Init()` first. Since version 6.1.0 that is not needed, and it no longer compiles. Remove the call. It only compiles when you reference `SQLitePCLRaw.config.e_sqlite3` yourself.

## Read tiles

`MbTilesTileSource` works like every tile source: its [schema](tile-schemas.md) calculates which tiles you need for a view. It is an `ILocalTileSource`, so `GetTileAsync` needs no `HttpClient` and no User-Agent.

```c#
--8<-- "Samples/BruTile.Samples.Concepts/MbTilesSample.cs:read"
```

Output:

```console
level 5, col 16, row 20: 8089 bytes
level 5, col 16, row 21: 12017 bytes
level 5, col 17, row 20: 12877 bytes
level 5, col 17, row 21: 8762 bytes
```

`GetTileAsync` returns null when the file does not have the tile. That is normal, because many files do not have all tiles of their area.

## Where the schema comes from

When you do not pass a schema, BruTile creates a `GlobalSphericalMercator` from the `metadata` table of the file:

| Part of the schema | Comes from | When it is missing |
| ------------------ | ---------- | ------------------ |
| Zoom levels | `minzoom` and `maxzoom` | Levels 0 to 19 |
| Extent | `bounds`, transformed from degrees to EPSG:3857 | The whole world |
| Format | `format` | `Png` |
| Row direction | Always `YAxis.TMS` | |

When you pass a schema, these values in the file are ignored. Do this when the metadata of the file is missing or wrong, or when the tiles are in another coordinate system.

## The row direction

In an MBTiles file row 0 is at the bottom, which is `YAxis.TMS`. The schema that BruTile creates has this direction, so the tiles of `GetTileInfos` are right.

It goes wrong, with [north and south swapped](tile-schemas.md#north-and-south-are-swapped), in two cases:

- **You pass a schema with `YAxis.OSM`.** `GetTileAsync` looks up `Index.Row` in the file as it is. `GlobalSphericalMercator` has `YAxis.OSM` by default, so pass `YAxis.TMS`.
- **You use the row of a `{z}/{x}/{y}` URL.** Those rows are usually numbered from the top. See [how to convert a row](tile-schemas.md#north-and-south-are-swapped).

## The format of the tiles

`Schema.Format` tells what kind of data the tiles are: the name of a value of `MbTilesFormat`, which has PNG, JPEG, WebP and PBF (vector tiles). It is `Png` when the file gives no format, or one that BruTile does not know.

BruTile returns the data as it is in the file. It does not decode images or vector tiles, and it does not decompress them.

## Options of the constructor

| Argument | What it does |
| -------- | ------------ |
| `schema` | Uses this schema, not the metadata of the file. |
| `type` | Sets `Type`: a base layer or an overlay. By default it is read from the file, and it is `BaseLayer` when the file does not tell. |
| `determineZoomLevelsFromTilesTable` | Reads which zoom levels really have tiles. Use it when `minzoom` and `maxzoom` are missing or wrong. It has no effect when you pass a schema. |
| `determineTileRangeFromTilesTable` | Reads the first and last column and row of each level. A request outside that range then returns null without a query. |

```c#
--8<-- "Samples/BruTile.Samples.Concepts/MbTilesSample.cs:options"
```

Both `determine...` options are off by default, because they read the `tiles` table in the constructor. That can take long for a large file.

## The file stays open

After the first `GetTileAsync` the connection to the file stays open, and `MbTilesTileSource` has no `Dispose`. On Windows you can not delete or replace the file then. `SQLiteAsyncConnection.ResetPool()` closes it. That is a method of sqlite-net-pcl, and it closes all files that are open through `SQLiteAsyncConnection`, not only this one.

## Osmdroid files

[Osmdroid](https://github.com/osmdroid/osmdroid), a map library for Android, has its own sqlite format for tiles. The package BruTile.Osmdroid reads it, with `OsmdroidTilesTileSource`. It works like `MbTilesTileSource`, with these differences:

- The file has no metadata. The extent is the whole world, and the format is found by looking at the first tile.
- Pass the zoom levels with the `zoomLevels` argument when you know them. Without it they are calculated from all tiles in the file, which can take long.

See the [readme of the package](https://github.com/BruTile/BruTile/blob/main/BruTile.Osmdroid/README.md) for an example.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/MbTilesSample.cs) when the documentation is built.
