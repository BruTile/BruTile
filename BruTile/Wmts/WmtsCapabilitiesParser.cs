// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using BruTile.Web;
using BruTile.Wmts.Generated;

namespace BruTile.Wmts;

/// <summary>
/// Tells which number comes first in the corners of a bounding box in a WMTS capabilities document. Servers do not agree on
/// this for coordinate systems such as EPSG:4326, which has the latitude first.
/// </summary>
public enum BoundingBoxAxisOrderInterpretation
{
    /// <summary>
    /// First x (longitude), then y (latitude), for all coordinate systems.
    /// </summary>
    Natural,

    /// <summary>
    /// The order that the definition of the coordinate system gives. BruTile looks it up with
    /// <see cref="CrsAxisOrderRegistry"/>.
    /// </summary>
    CRS,

    /// <summary>
    /// First y (latitude), then x (longitude), for all coordinate systems.
    /// </summary>
    Geographic

}

/// <summary>
/// Creates tile sources from the capabilities document of a WMTS service, the XML document that describes the layers of the
/// service and how they are divided into tiles.
/// </summary>
public class WmtsCapabilitiesParser
{
    /// <summary>
    /// According to OGC SLD 1.0 specification:
    /// The "standardized rendering pixel size" is defined to be 0.28mm × 0.28mm (millimeters).
    /// </summary>
    private const double ScaleHint = 0.00028;

    /// <summary>
    /// Creates the tile sources from a WMTS capabilities document. You get a tile source for each combination of a layer, a tile
    /// matrix set, a style and an image format, so one layer can give several.
    /// </summary>
    /// <remarks>
    /// The name of a tile source is the title of the layer, which is empty when the document has no title. The schema is a
    /// <see cref="WmtsTileSchema"/>. Use its <see cref="WmtsTileSchema.Layer"/>, <see cref="WmtsTileSchema.TileMatrixSet"/>,
    /// <see cref="WmtsTileSchema.Style"/> and <see cref="WmtsTileSchema.Format"/> to choose the tile source that you need.
    /// <para>
    /// A layer without a style, a format that is not an image, and a combination for which the document has no tile URL
    /// are left out. The tile sources have no attribution and no cache. You can set
    /// <see cref="HttpTileSource.Attribution"/> and <see cref="HttpTileSource.PersistentCache"/> yourself.
    /// </para>
    /// </remarks>
    /// <param name="source">The content of the capabilities document. It is closed after reading. BruTile does not download the
    /// document for you.</param>
    /// <param name="axisOrder">The order of the numbers in the bounding box of a tile matrix set. Try another value when
    /// <see cref="ITileSchema.Extent"/> of the schema has x and y swapped. It has no influence on the origin of the tiles, for
    /// which the order of the coordinate system is always used.</param>
    /// <param name="configureHttpRequestMessage">Is called for each tile request before it is sent. Use it to add headers that the
    /// service needs, such as 'User-Agent' or 'Referer'.</param>
    /// <returns>The tile sources.</returns>
    /// <exception cref="InvalidOperationException">The document is not a WMTS capabilities document, or a layer uses a
    /// tile matrix set that is not in the document or of which the identifier of the coordinate system can not be split
    /// into its parts (see <see cref="CrsIdentifier.TryParse"/>). A coordinate system that BruTile does not know does
    /// not throw: it is treated as meters with x first. This is a known shortcoming, because the resolutions are then
    /// wrong for a system in degrees.</exception>
    /// <exception cref="FormatException">A coordinate system has the authority EPSG and an identifier that is not a
    /// number.</exception>
    /// <exception cref="NullReferenceException">The document has no 'Contents' or no tile matrix sets.</exception>
    public static List<HttpTileSource> Parse(Stream source,
        BoundingBoxAxisOrderInterpretation axisOrder = BoundingBoxAxisOrderInterpretation.Natural,
        Action<HttpRequestMessage>? configureHttpRequestMessage = null)
    {
#pragma warning disable IL2026
        var serializer = new XmlSerializer(typeof(Capabilities));
        Capabilities capabilities;

        using (var reader = new StreamReader(source))
            capabilities = (Capabilities)serializer.Deserialize(reader);
#pragma warning restore IL2026        

        var tileSchemas = GetTileMatrixSets(capabilities.Contents.TileMatrixSet, axisOrder);
        var tileSources = GetLayers(capabilities, tileSchemas, configureHttpRequestMessage);

        return tileSources;
    }

    /// <summary>
    /// Method to extract all image layers from a wmts capabilities document.
    /// </summary>
    /// <param name="capabilities">The capabilities document</param>
    /// <param name="tileSchemas">A set of</param>
    /// <param name="configureHttpRequestMessage">Adds headers to the tile requests of the tile sources, like a 'User-Agent' or 'Referer'.</param>
    /// <returns></returns>
    private static List<HttpTileSource> GetLayers(Capabilities capabilities, List<WmtsTileSchema> tileSchemas,
        Action<HttpRequestMessage>? configureHttpRequestMessage = null)
    {
        var tileSources = new List<HttpTileSource>();

        foreach (var layer in capabilities.Contents.Layers)
        {
            var identifier = layer.Identifier.Value;
            var title = layer.Title?[0].Value;
            var @abstract = layer.Abstract != null ? layer.Abstract[0].Value : string.Empty;

            foreach (var tileMatrixLink in layer.TileMatrixSetLink)
            {
                if (layer.Style == null)
                    continue;

                foreach (var style in layer.Style)
                {
                    var styleName = style.Identifier.Value ?? "default";
                    foreach (var format in layer.Format)
                    {
                        if (!format.StartsWith("image/"))
                            continue;

                        var tileMatrixSet = tileMatrixLink.TileMatrixSet;
                        var tileSchema = tileSchemas.First(s => Equals(s.Name, tileMatrixSet));
                        var schema = tileSchema.CreateSpecific(title, identifier, @abstract, tileMatrixSet, styleName, format);
                        var wmtsRequest = CreateUrlBuilder(capabilities, layer, tileMatrixLink, format, tileSchema, styleName);
                        if (wmtsRequest == null)
                            continue; // No url to fetch tiles from.
                        var tileSource = new HttpTileSource(schema, wmtsRequest, name: title, configureHttpRequestMessage: configureHttpRequestMessage);

                        tileSources.Add(tileSource);
                    }
                }
            }
        }
        return tileSources;
    }

    private static WmtsUrlBuilder? CreateUrlBuilder(Capabilities capabilities, LayerType? layer, TileMatrixSetLink? tileMatrixLink, string? format, WmtsTileSchema tileSchema, string styleName)
    {
        // A ResourceURL can also be for other resources than tiles, like FeatureInfo or TileJSON.
        // Only the tile templates should be used to fetch tiles.
        var tileResourceUrls = GetTileResourceUrls(layer.ResourceURL, format);

        var resourceUrls = tileResourceUrls.Count > 0
            ? CreateResourceUrlsFromResourceUrlNode(
                tileResourceUrls,
                styleName,
                tileMatrixLink.TileMatrixSet)
            : CreateResourceUrlsFromOperations(
                capabilities.OperationsMetadata?.Operation ?? [],
                format,
                capabilities.ServiceIdentification.ServiceTypeVersion.First(),
                layer.Identifier.Value,
                styleName,
                tileMatrixLink.TileMatrixSet).ToList();

        if (resourceUrls.Count == 0)
            return null;

        return new WmtsUrlBuilder(resourceUrls, tileSchema.LevelToIdentifier);
    }

    private static List<URLTemplateType> GetTileResourceUrls(IEnumerable<URLTemplateType>? resourceUrls, string? format)
    {
        if (resourceUrls == null)
            return [];

        // resourceType is required by the spec, but treat a missing one as tile to be lenient to servers that omit it.
        var tileResourceUrls = resourceUrls
            .Where(r => string.IsNullOrEmpty(r.resourceType) || string.Equals(r.resourceType, "tile", StringComparison.OrdinalIgnoreCase))
            .ToList();

        // A layer can have templates for several formats. Use only those of the requested format,
        // but fall back to all tile templates if none of them matches (servers are not always consistent).
        var tileResourceUrlsOfFormat = tileResourceUrls
            .Where(r => string.Equals(r.format, format, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return tileResourceUrlsOfFormat.Count > 0 ? tileResourceUrlsOfFormat : tileResourceUrls;
    }

    private static IEnumerable<ResourceUrl> CreateResourceUrlsFromOperations(IEnumerable<Operation> operations,
        string format, string version, string layer, string style, string tileMatrixSet)
    {
        var list = new List<KeyValuePair<string, string>>();
        foreach (var operation in operations)
        {
            if (!operation.name.ToLower().Equals("gettile"))
                continue;

            foreach (var dcp in operation.DCP)
            {
                foreach (var item in dcp.Http.Items)
                {
                    if (item.Constraint != null)
                    {
                        foreach (var constraint in item.Constraint)
                        {
                            foreach (var allowedValue in constraint.AllowedValues)
                            {
                                list.Add(new KeyValuePair<string, string>(((Generated.ValueType)allowedValue).Value, item.href));
                            }
                        }
                    }
                    else
                    {
                        list.Add(item.href.Contains('?')
                            ? new KeyValuePair<string, string>("kvp", item.href)
                            : new KeyValuePair<string, string>(string.Empty, item.href));
                    }
                }
            }
        }

        return list.Select(s => new ResourceUrl
        {
            Template = s.Key.Equals("kvp", StringComparison.CurrentCultureIgnoreCase) ?
                    CreateKvpFormatter(s.Value, format, version, layer, style, tileMatrixSet) :
                    CreateRestfulFormatter(s.Value, format, style, tileMatrixSet),
            ResourceType = "tile",
            Format = format
        });
    }

    private static string CreateRestfulFormatter(string baseUrl, string format, string style, string tileMatrixSet)
    {
        if (!baseUrl.EndsWith('/'))
            baseUrl += "/";
        // The format is a mime type like image/png. The extension is the part after the slash.
        var extension = format.Substring(format.LastIndexOf('/') + 1);
        return new StringBuilder(baseUrl).Append(style).Append('/').Append(tileMatrixSet)
            .Append("/{TileMatrix}/{TileRow}/{TileCol}").Append('.').Append(extension).ToString();
    }

    private static string CreateKvpFormatter(string baseUrl, string format, string version, string layer, string style, string tileMatrixSet)
    {
        var requestBuilder = new StringBuilder(baseUrl);
        if (!baseUrl.Contains('?')) requestBuilder.Append('?');
        requestBuilder
            .Append("SERVICE=").Append("WMTS")
            .Append("&REQUEST=").Append("GetTile")
            .Append("&VERSION=").Append(version)
            .Append("&LAYER=").Append(layer)
            .Append("&STYLE=").Append(style)
            .Append("&TILEMATRIXSET=").Append(tileMatrixSet)
            .Append("&TILEMATRIX=").Append(WmtsUrlBuilder.ZTag)
            .Append("&TILEROW=").Append(WmtsUrlBuilder.YTag)
            .Append("&TILECOL=").Append(WmtsUrlBuilder.XTag)
            .Append("&FORMAT=").Append(format);
        return requestBuilder.ToString();
    }

    private static List<ResourceUrl> CreateResourceUrlsFromResourceUrlNode(
        IEnumerable<URLTemplateType> inputResourceUrls, string style, string tileMatrixSet)
    {
        var resourceUrls = new List<ResourceUrl>();
        foreach (var resourceUrl in inputResourceUrls)
        {
            var template = resourceUrl.template.Replace(WmtsUrlBuilder.TileMatrixSetTag, tileMatrixSet);
            template = Regex.Replace(template, WmtsUrlBuilder.StyleTag, style, RegexOptions.IgnoreCase);
            resourceUrls.Add(new ResourceUrl
            {
                Format = resourceUrl.format,
                ResourceType = resourceUrl.resourceType,
                Template = template
            });
        }
        return resourceUrls;
    }

    private static List<WmtsTileSchema> GetTileMatrixSets(IEnumerable<TileMatrixSet> tileMatrixSets,
        BoundingBoxAxisOrderInterpretation axisOrder)
    {
        // Get a set of well known scale sets. For these we don't need to have
        var wellKnownScaleSets = new WellKnownScaleSets();

        // Axis order registry
        var crsAxisOrder = new CrsAxisOrderRegistry();
        // Unit of measure registry
        var crsUnitOfMeasure = new CrsUnitOfMeasureRegistry();

        var tileSchemas = new List<WmtsTileSchema>();
        foreach (var tileMatrixSet in tileMatrixSets)
        {
            // Check if a Well-Known scale set is used, either by Identifier or WellKnownScaleSet property
            var ss = wellKnownScaleSets[tileMatrixSet.Identifier.Value];
            if (ss == null && !string.IsNullOrEmpty(tileMatrixSet.WellKnownScaleSet))
                ss = wellKnownScaleSets[tileMatrixSet.WellKnownScaleSet.Split(':').Last()];

            // Try to parse the Crs
            var supportedCrs = tileMatrixSet.SupportedCRS;

            // Hack to fix broken crs spec
            supportedCrs = supportedCrs.Replace("6.18:3", "6.18.3");

            if (!CrsIdentifier.TryParse(supportedCrs, out var crs))
            {
                // If we cannot parse the crs, we cannot compute tile schema, thus ignore.
                // Todo: Log this
                continue;
            }

            // Get the ordinate order for the crs (x, y) or (y, x) aka (lat, long)
            var ordinateOrder = crsAxisOrder[crs];
            // Get the unit of measure for the crs
            var unitOfMeasure = crsUnitOfMeasure[crs];

            // Create a new WMTS tile schema 
            var tileSchema = new WmtsTileSchema();

            var tileMatrices = SetLevelOnTileTileMatrix(tileMatrixSet);

            // Add the resolutions
            foreach (var tileMatrix in tileMatrices)
            {
                tileSchema.Resolutions.Add(ToResolution(tileMatrix, ordinateOrder, unitOfMeasure.ToMeter, ss));
            }

            tileSchema.Extent = ToExtent(tileMatrixSet, tileSchema, GetOrdinateOrder(axisOrder, ordinateOrder));

            // Fill in the remaining properties
            tileSchema.Name = tileMatrixSet.Identifier.Value;
            tileSchema.YAxis = YAxis.OSM;
            tileSchema.Srs = supportedCrs;
            tileSchema.SupportedSRS = crs;

            foreach (var tileMatrix in tileMatrices)
            {
                tileSchema.LevelToIdentifier[tileMatrix.Level] = tileMatrix.Identifier.Value;
            }

            // Record the tile schema
            tileSchemas.Add(tileSchema);
        }
        return tileSchemas;
    }

    private static List<TileMatrix> SetLevelOnTileTileMatrix(TileMatrixSet tileMatrixSet)
    {
        var tileMatrices = tileMatrixSet.TileMatrix.OrderByDescending(m => m.ScaleDenominator).ToList();
        var count = 0;
        foreach (var tileMatrix in tileMatrices)
        {
            tileMatrix.Level = count;
            count++;
        }

        return tileMatrices;
    }

    private static int[] GetOrdinateOrder(BoundingBoxAxisOrderInterpretation axisOrder, int[] ordinateOrder)
    {
        return axisOrder switch
        {
            BoundingBoxAxisOrderInterpretation.Natural => [0, 1],
            BoundingBoxAxisOrderInterpretation.Geographic => [1, 0],
            _ => ordinateOrder,
        };
    }

    private static Extent ToExtent(TileMatrixSet tileMatrixSet, WmtsTileSchema tileSchema, int[] ordinateOrder)
    {
        var boundingBox = tileMatrixSet.Item;
        if (boundingBox != null)
        {
            // the BoundingBox element should always be in the same CRS as the SupportedCRS, we make a check anyway
            if (string.IsNullOrEmpty(boundingBox.crs) || boundingBox.crs == tileMatrixSet.SupportedCRS)
            {
                var lowerCorner = boundingBox.LowerCorner;
                var upperCorner = boundingBox.UpperCorner;

                var lowerCornerDimensions = GetDimensions(lowerCorner);
                var upperCornerDimensions = GetDimensions(upperCorner);

                var xi = ordinateOrder[0];
                var yi = ordinateOrder[1];

                return new Extent(
                    lowerCornerDimensions[xi],
                    lowerCornerDimensions[yi],
                    upperCornerDimensions[xi],
                    upperCornerDimensions[yi]);
            }
        }

        // Compute the extent of the tile schema
        var resolution = tileSchema.Resolutions.Last();
        return ToExtent(resolution.Value);
    }

    private static double[] GetDimensions(string s)
    {
        var dims = s.Split(' ');
        return
        [
            double.Parse(dims[0], CultureInfo.InvariantCulture.NumberFormat),
            double.Parse(dims[1], CultureInfo.InvariantCulture.NumberFormat)
        ];
    }

    private static Extent ToExtent(Resolution tileMatrix)
    {
        return new Extent(
            tileMatrix.Left,
            tileMatrix.Top - tileMatrix.UnitsPerPixel * tileMatrix.TileHeight * tileMatrix.MatrixHeight,
            tileMatrix.Left + tileMatrix.UnitsPerPixel * tileMatrix.TileWidth * tileMatrix.MatrixWidth,
            tileMatrix.Top);
    }

    private static KeyValuePair<int, Resolution> ToResolution(TileMatrix tileMatrix,
        int[] ordinateOrder, double metersPerUnit = 1, ScaleSet? scaleSet = null)
    {
        // Get the coordinates
        var coordinates = tileMatrix.TopLeftCorner.Trim().Split(' ');

        // Try to get units per pixel from passed scale set
        var unitsPerPixel = tileMatrix.ScaleDenominator * ScaleHint / metersPerUnit;
        if (unitsPerPixel == 0 || double.IsNaN(unitsPerPixel))
        {
            ArgumentNullException.ThrowIfNull(scaleSet);
            unitsPerPixel = scaleSet[tileMatrix.ScaleDenominator].GetValueOrDefault(0d);
        }

        return new KeyValuePair<int, Resolution>(tileMatrix.Level,
            new Resolution(
                tileMatrix.Level,
                unitsPerPixel,
                tileMatrix.TileWidth,
                tileMatrix.TileHeight,
                Convert.ToDouble(coordinates[ordinateOrder[0]],
                CultureInfo.InvariantCulture),
                Convert.ToDouble(coordinates[ordinateOrder[1]],
                CultureInfo.InvariantCulture),
                (long)tileMatrix.MatrixWidth,
                (long)tileMatrix.MatrixHeight,
                tileMatrix.ScaleDenominator));
    }
}
