# Getting Started

### 1) Create an app and add the BruTile NuGet package
Create a .NET Console app in Visual Studio. The the BruTile NuGet package. Use the package manager tools in Visual Studio or add it from the package manager console:
```
PM> install-package BruTile 
```

### 2) Create a tile source
```c#
--8<-- "Samples/BruTile.GettingStarted/Program.cs:tile-source"
```
### 3) Calculate which tiles you need
```c#
--8<-- "Samples/BruTile.GettingStarted/Program.cs:tile-infos"
```
See [Tile schemas](tile-schemas.md) for how this works.

### 4) Fetch the tiles from the service

```c#
--8<-- "Samples/BruTile.GettingStarted/Program.cs:fetch"
```
BruTile does not fetch a tile without a User-Agent. Use one that is specific to your application. See [User-Agent](user-agent.md) for the reason.

Output:
```console
    tile col: 0, tile row: 0, tile level: 1 , tile size 11276
    tile col: 0, tile row: 1, tile level: 1 , tile size 3260
    tile col: 1, tile row: 0, tile level: 1 , tile size 10679
    tile col: 1, tile row: 1, tile level: 1 , tile size 4009
```

### 5) Try some of the known tile sources 

```c#
--8<-- "Samples/BruTile.GettingStarted/Program.cs:known-tile-sources"
```
The predefined tile sources are defined in a single file. Take a look at that file [here](https://github.com/BruTile/BruTile/blob/main/BruTile/Predefined/KnownTileSources.cs) to learn how you could create any tile source.


### 6) Use MBTiles, the sqlite format for tile data, to work with tiles stored on your device.

```c#
--8<-- "Samples/BruTile.GettingStarted/Program.cs:mbtiles"
```
Output:
```console
This is a byte array of an image file loaded from MBTiles with size: 27412
```
See [MBTiles](mbtiles.md) for the options.

The code on this page is taken from the sample [BruTile.GettingStarted](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.GettingStarted/Program.cs) when the documentation is built, so it is the code that compiles against the current version.
