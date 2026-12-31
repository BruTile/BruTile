# BruTile.MbTiles

BruTile.MbTiles reads map tiles from an [MBTiles](https://github.com/mapbox/mbtiles-spec) file, a sqlite database with tiles, so that an app can show a map without a connection. It is an extension of [BruTile](https://www.nuget.org/packages/BruTile/).

BruTile does not display tiles. To show a map, use a mapping library such as [Mapsui](https://github.com/Mapsui/Mapsui), which is built on BruTile, or draw the tiles yourself.

## Install

```
dotnet add package BruTile.MbTiles
```

## Use

```csharp
using BruTile;
using BruTile.MbTiles;
using SQLite;

var mbTilesTileSource = new MbTilesTileSource(new SQLiteConnectionString("Resources/world.mbtiles", false));
var mbTilesTile = await mbTilesTileSource.GetTileAsync(new TileInfo { Index = new TileIndex(0, 0, 0) });
```

`mbTilesTile` is the content of an image file, as a byte array, or `null` when the file has no such tile.

## Good to know

- **Do not call `SQLitePCL.Batteries.Init()`.** Since version 6.1.0 this package uses `sqlite-net-pcl`, which sets up sqlite by itself. The call is not needed and no longer compiles, unless you reference `SQLitePCLRaw.config.e_sqlite3` yourself.

## More

- [Documentation](https://brutile.github.io/BruTile/), which starts with [Getting Started](https://brutile.github.io/BruTile/getting-started/)
- [MBTiles](https://brutile.github.io/BruTile/mbtiles/): the options, the row direction and where the schema comes from
- [Release notes](https://github.com/BruTile/BruTile/releases)
- [Source code and issues](https://github.com/BruTile/BruTile)
