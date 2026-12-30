|   | Status  | 
| ------------- |:-------------:|
| Build | [![Build status](https://github.com/brutile/brutile/actions/workflows/build.yml/badge.svg)](https://github.com/BruTile/BruTile/actions/workflows/build.yml?query=branch%3Amaster) |
| NuGet BruTile | [![NuGet Status](http://img.shields.io/nuget/v/BruTile.svg?style=flat)](https://www.nuget.org/packages/BruTile/) |
| NuGet BruTile.MbTiles | [![NuGet Status](http://img.shields.io/nuget/v/BruTile.MbTiles.svg?style=flat)](https://www.nuget.org/packages/BruTile.MbTiles/) |
| Documentation | [brutile.github.io/BruTile](https://brutile.github.io/BruTile/) |

### BruTile
BruTile is a .NET library to access tile services like OpenStreetMap and Bing. Such tile services store pre-rendered tiles for a certain area and for various levels of detail. BruTile helps to determine which tiles to fetch for a certain viewport of a map. 
BruTile returns tiles as raw image streams and has no dependency on a specific client platform. BruTile does not display those tiles. You need to use a mapping library like SharpMap, ArcBruTile or [Mapsui](https://github.com/Mapsui/Mapsui) or write your own code to display tiles. 

What BruTile does is:

1. Helps to construct a tile source, an object that has all information about a tile service.
2. Helps to calculate which tiles you need, given a certain map extent and a map resolution (units per pixel). 
3. Helps you fetch those tiles.

### Supported .NET versions

**BruTile 6** consists of 2 NuGet packages.

| Library                  |   Targeted Framework  |
| ------------------------ | --------------------- |
| BruTile                  |  .NET 8 and .NET 9    |
| BruTile.MbTiles          |  .NET 8 and .NET 9    |

### Demo
For a demo showing various data sources download the source code and run BruTile.Demo in the Samples folder

## Getting Started

Add the BruTile NuGet package to your project:
```
dotnet add package BruTile
```

Then follow [Getting Started](https://brutile.github.io/BruTile/getting-started/) in the documentation. It shows how to create a tile source, calculate which tiles you need and fetch them. Its code is taken from the sample [BruTile.GettingStarted](Samples/BruTile.GettingStarted/Program.cs), which you can also run yourself.

BruTile does not fetch a tile without a User-Agent that is specific to your application. See [User-Agent](https://brutile.github.io/BruTile/user-agent/) for the reason.

### Supported tile service protocols:
* [WMTS](http://www.opengeospatial.org/standards/wmts)
* [TMS](https://wiki.osgeo.org/wiki/Tile_Map_Service_Specification)
* [OSM](http://wiki.openstreetmap.org/wiki/Slippy_map_tilenames) (Like TMS with inverted y-axis)
* [WMS](http://www.opengeospatial.org/standards/wms) (tiled requests to a regular WMS)
* [ArcGIS Tile Server](http://resources.arcgis.com/en/help/rest/apiref/tile.html)
* [WMS-C](https://wiki.osgeo.org/wiki/WMS_Tile_Caching#WMS-C_as_WMS_Profile)

### Roadmap
- Stability is currently our primary focus.

### Projects that use BruTile

* [ArcBruTile](https://bertt.itch.io/arcbrutile) a plugin for ArcGIS
* [SharpMap](https://github.com/SharpMap/SharpMap) a GIS library
* [Mapsui](https://github.com/Mapsui/Mapsui) a MapComponent for Xamarin.Android. Xamarin.iOS, UWP and WPF
* [DotSpatial](https://github.com/DotSpatial/DotSpatial) a GIS library that is used in [HydroDesktop](https://github.com/CUAHSI/HydroDesktop)

### License
[Apache 2.0](https://raw.githubusercontent.com/BruTile/BruTile/main/license.txt)
