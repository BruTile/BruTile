# BruTile.Osmdroid

BruTile.Osmdroid reads map tiles from an [Osmdroid](https://github.com/osmdroid/osmdroid) sqlite tile archive, so that an app can show a map without a connection. It is an extension of [BruTile](https://www.nuget.org/packages/BruTile/).

BruTile does not display tiles. To show a map, use a mapping library such as [Mapsui](https://github.com/Mapsui/Mapsui), which is built on BruTile, or draw the tiles yourself.

## Install

```
dotnet add package BruTile.Osmdroid
```

## Use

```csharp
using BruTile;
using BruTile.Osmdroid;
using SQLite;

var tileSource = new OsmdroidTilesTileSource(new SQLiteConnectionString("tiles.sqlite", false));
var tile = await tileSource.GetTileAsync(new TileInfo { Index = new TileIndex(0, 0, 0) });
```

`tile` is the content of an image file, as a byte array, or `null` when the file has no such tile.

## Good to know

- **Pass the zoom levels when you know them.** Without the `zoomLevels` argument the constructor works them out from the tiles in the file, which can take long for a large file.
- **Do not call `SQLitePCL.Batteries.Init()`.** Since version 6.1.0 this package uses `sqlite-net-pcl`, which sets up sqlite by itself. The call is not needed and no longer compiles, unless you reference `SQLitePCLRaw.config.e_sqlite3` yourself.

## More

- [Documentation](https://brutile.github.io/BruTile/)
- [Release notes](https://github.com/BruTile/BruTile/releases)
- [Source code and issues](https://github.com/BruTile/BruTile)
