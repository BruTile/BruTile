# BruTile
BruTile is a .NET library to access tile services like OpenStreetMap and Bing. Such tile services store pre-rendered tiles for a certain area and for various levels of detail. BruTile helps to determine which tiles to fetch for a certain viewport of a map. 

BruTile returns tiles as raw image streams and has no dependency on a specific client platform. BruTile does not display those tiles. You need to use a mapping library like [Mapsui](https://github.com/Mapsui/Mapsui) or write your own code to display tiles. 

What BruTile does is:

1. Helps to construct a tile source, an object that has all information about a tile service.
2. Helps to calculate which tiles you need, given a certain map extent and a map resolution (units per pixel). 
3. Helps you fetch those tiles.

## Getting Started

Add the BruTile NuGet package to your project:
```
dotnet add package BruTile
```

Then follow **[Getting Started](getting-started.md)**. It shows how to create a tile source, calculate which tiles you need and fetch them. Its code is taken from the sample [BruTile.GettingStarted](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.GettingStarted/Program.cs), which you can also run yourself.

BruTile does not fetch a tile without a User-Agent that is specific to your application. See [User-Agent](user-agent.md) for the reason.

Then read what you need:

* [Tile schemas](tile-schemas.md): how a map is divided into tiles, and why north and south can be swapped
* [Predefined tile sources](predefined-tile-sources.md): tile services that you can use with one line of code
* [WMTS](wmts.md), [TMS](tms.md), [WMS and WMS-C](wms.md): use a service that follows one of these standards
* [Caches](caches.md): keep tiles on disk or in memory
* [MBTiles](mbtiles.md): read tiles from a file, without a network

To see more tile services at work, download the source code and run BruTile.Demo in the Samples folder. It is a WPF app, so it needs Windows.

## Supported tile services
* [WMTS](https://www.ogc.org/standards/wmts/), see [how to use it](wmts.md)
* [TMS](https://wiki.osgeo.org/wiki/Tile_Map_Service_Specification), see [how to use it](tms.md)
* [OSM](https://wiki.openstreetmap.org/wiki/Slippy_map_tilenames) (like TMS with inverted y-axis)
* [WMS](https://www.ogc.org/standards/wms/) (tiled requests to a regular WMS), see [how to use it](wms.md)
* [WMS-C](https://wiki.osgeo.org/wiki/WMS_Tile_Caching#WMS-C_as_WMS_Profile), see [how to use it](wms.md#use-a-wms-c)
* [Bing](https://learn.microsoft.com/en-us/bingmaps/articles/bing-maps-tile-system) (tiles addressed by quadkey)
* [ArcGIS Tile Server](https://developers.arcgis.com/rest/services-reference/enterprise/map-tile/) (a URL template like OSM, with the row before the column)

## Roadmap
- Stability is currently our primary focus.

## Projects that use BruTile

* [Mapsui](https://github.com/Mapsui/Mapsui) a map component for .NET
* [DotSpatial](https://github.com/DotSpatial/DotSpatial) a GIS library

## Supported .NET versions

**BruTile 6** consists of 2 NuGet packages.

| Library                  |   Targeted Framework  |
| ------------------------ | --------------------- |
| BruTile                  |  .NET 8 and .NET 9    |
| BruTile.MbTiles          |  .NET 8 and .NET 9    |
