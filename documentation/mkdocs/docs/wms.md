# WMS and WMS-C

A [WMS](https://www.ogc.org/standards/wms/) (Web Map Service) has no tiles. It draws an image of any area that you ask for. BruTile can use one as a tile source: it requests each tile as an image of the area of that tile.

[WMS-C](https://wiki.osgeo.org/wiki/WMS_Tile_Caching#WMS-C_as_WMS_Profile) is a WMS that also describes a tile schema in its capabilities document, so that it can keep the tiles ready.

## Which one do you have

| | WMS | WMS-C |
| - | --- | ----- |
| Who chooses the tile schema | You | The service |
| In the capabilities document | Layers, formats and coordinate systems | Also `TileSet` elements in `VendorSpecificCapabilities` |
| Create the tile source with | `WmscUrlBuilder` and `HttpTileSource` | `WmscCapabilitiesParser` |

If the service also offers [WMTS](wmts.md), use that. A plain WMS normally draws each tile when you ask for it.

## Use a WMS

Despite its name, `WmscUrlBuilder` is also the class for a plain WMS. You choose the schema:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmsSample.cs:wms"
```

This is the URL of the tile at level 1, column 1, row 0:

```console
https://example.com/wms?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&BBOX=0,0,20037508.342789,20037508.342789&FORMAT=image/png&WIDTH=256&HEIGHT=256&CRS=EPSG:3857&LAYERS=roads,rivers&STYLES=,&TRANSPARENT=TRUE
```

- **Pass the schema twice**, to the URL builder and to the tile source. It has to be the same one.
- **Coordinate system:** any system that the service supports. `Srs` of the schema goes into the URL, so it has to be written as the service writes it.
- **Levels and tile size:** what you like, because the service draws any area.
- **Row direction:** it makes no difference. The URL has the area of the tile, not its row.
- **`version`:** with `1.3.0` or higher the URL has `CRS`, and otherwise `SRS`. Without this argument there is no `VERSION` in the URL.
- **`customParameters`:** parameters that are added to the end of the URL, such as `TRANSPARENT`.

### Read what the service offers

`WmsCapabilities` reads the capabilities document, so that you can look up the layers, formats and coordinate systems. It does not create a tile source.

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmsSample.cs:wms-capabilities"
```

Output, for the capabilities document of a German service in the tests of BruTile:

```console
Version: 1.3.0
Formats: image/png, image/png8, image/png24
Layer: web, EPSG:3857: True
Layer: web_grau, EPSG:3857: True
Layer: p250, EPSG:3857: True
```

- Layers can contain other layers, in `ChildLayers`.
- The coordinate systems are in `CRS` for version 1.3.0, and in `SRS` for older versions.
- In WMS a layer inherits things from the layers above it, such as coordinate systems and styles. BruTile does only a part of that: it adds the `CRS` values of the layer directly above. It does not add those of layers further up, and it does not do this for `SRS`, styles or bounding boxes. When a layer lacks one of these, look at the layers above it.

## Use a WMS-C

`WmscCapabilitiesParser` creates one tile source for each `TileSet` in the document:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/WmsSample.cs:wmsc"
```

Output:

```console
EPSG:4326, image/jpeg, 20 levels, rows: TMS
```

The schema comes from the `TileSet`:

- **Resolutions:** a list of units per pixel. BruTile numbers the levels from 0, in the order of the list.
- **Extent and origin:** the bounding box. The origin is its bottom left corner, and the rows are numbered from the bottom (`YAxis.TMS`).
- **Name:** `Schema.Name` has the names of the layers, with commas. The `Name` of the tile source is empty.

`Parse` has no arguments for a [cache](caches.md) or headers. Set `PersistentCache` on the tile source, and set the [User-Agent](user-agent.md) on the `HttpClient`.

## Common mistakes

- **The format is `png`.** A WMS wants a MIME type such as `image/png`. `GlobalSphericalMercator` has `png` by default, and BruTile puts the format in the URL as it is. Pass `"image/png"`.
- **North and east are swapped with version 1.3.0 and a system in degrees.** In that version the standard uses the axis order of the coordinate system itself. For EPSG:4326 and some others, such as EPSG:4258, that is latitude first. BruTile always writes x, the longitude, first. Use version `1.1.1`, or `CRS:84` when the service supports it.
- **No styles.** Without the `styles` argument the URL has no `STYLES`, and some services refuse that. Pass an empty text for each layer to get the default styles.
- **`VERSION` is in the URL twice.** BruTile keeps the parameters of the base URL and adds its own. Use a base URL without `SERVICE`, `REQUEST` and `VERSION`.
- **A tile is not an image.** A WMS can send an error as an XML text with HTTP status 200. BruTile checks the status, not the content, so you get the XML as the data of the tile, and a cache stores it. If your images do not decode, look at the data as text.
- **Letting BruTile fetch the document.** `WmsCapabilities.CreateAsync` and `WmscCapabilitiesParser.Parse(Uri)` send no User-Agent, and some services refuse that. Fetch the document yourself, as above. Write `SERVICE`, `REQUEST` and `VERSION` in the address then, because `CreateAsync` adds those for you and an `HttpClient` does not.
- **Using `WmscCapabilitiesParser` for a plain WMS.** It throws when the document has no `VendorSpecificCapabilities`, and returns nothing when that has no `TileSet`.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/WmsSample.cs) when the documentation is built.
