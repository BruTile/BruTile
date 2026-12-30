|   | Status  | 
| ------------- |:-------------:|
| Build | [![Build status](https://github.com/brutile/brutile/actions/workflows/build.yml/badge.svg)](https://github.com/BruTile/BruTile/actions/workflows/build.yml?query=branch%3Amain) |
| NuGet BruTile | [![NuGet Status](http://img.shields.io/nuget/v/BruTile.svg?style=flat)](https://www.nuget.org/packages/BruTile/) |
| NuGet BruTile.MbTiles | [![NuGet Status](http://img.shields.io/nuget/v/BruTile.MbTiles.svg?style=flat)](https://www.nuget.org/packages/BruTile.MbTiles/) |
| Documentation | [brutile.github.io/BruTile](https://brutile.github.io/BruTile/) |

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

Then follow **[Getting Started](https://brutile.github.io/BruTile/getting-started/)** in the **[documentation](https://brutile.github.io/BruTile/)**. It shows how to create a tile source, calculate which tiles you need and fetch them. Its code is taken from the sample [BruTile.GettingStarted](Samples/BruTile.GettingStarted/Program.cs), which you can also run yourself.

BruTile does not fetch a tile without a User-Agent that is specific to your application. See [User-Agent](https://brutile.github.io/BruTile/user-agent/) for the reason.

To see more tile services at work, download the source code and run BruTile.Demo in the Samples folder. It is a WPF app, so it needs Windows.

## Supported tile services
* [WMTS](https://www.ogc.org/standards/wmts/)
* [TMS](https://wiki.osgeo.org/wiki/Tile_Map_Service_Specification)
* [OSM](https://wiki.openstreetmap.org/wiki/Slippy_map_tilenames) (like TMS with inverted y-axis)
* [WMS](https://www.ogc.org/standards/wms/) (tiled requests to a regular WMS)
* [WMS-C](https://wiki.osgeo.org/wiki/WMS_Tile_Caching#WMS-C_as_WMS_Profile)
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

## License
[Apache 2.0](https://raw.githubusercontent.com/BruTile/BruTile/main/license.txt)
