// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

// This file was created by Tim Ebben (Geodan) 2009

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BruTile.Cache;
using BruTile.Web;

namespace BruTile.Tms;

/// <summary>
/// Creates a tile source from the description of a map of a TMS service. In TMS this is the 'TileMap' resource, an XML document
/// with the extent, the origin and the zoom levels of one map.
/// </summary>
/// <remarks>
/// To find the maps of a service use <see cref="TmsRootParser"/> and <see cref="TileMapService"/>.
/// </remarks>
public static class TileMapParser
{
    /// <summary>
    /// Receives the result of <see cref="CreateTileSourceAsync(string, CreateTileSourceCompleted)"/>.
    /// </summary>
    /// <param name="tileSource">The tile source, or null when it could not be created.</param>
    /// <param name="error">What went wrong, or null when the tile source was created.</param>
    public delegate void CreateTileSourceCompleted(ITileSource? tileSource, Exception? error);

    /// <summary>
    /// Creates a tile source from the XML document of a 'TileMap' resource.
    /// </summary>
    /// <remarks>
    /// The zoom levels are the 'order' values in the document and the rows are numbered upwards
    /// (<see cref="YAxis.TMS"/>). The name of the tile source is empty, which is a known shortcoming. The title of the
    /// map is in <see cref="ITileSchema.Name"/> of its schema.
    /// </remarks>
    /// <param name="tileMapResource">The content of the document. It is not closed after reading.</param>
    /// <param name="overrideUrl">The address of the map, to use instead of the addresses in the document. The zoom
    /// level, column and row are added to it. The addresses in the document still have to be absolute. Null or empty
    /// means that the addresses in the document are used.</param>
    /// <param name="customParameters">Names and values to add to the query of each tile URL, for example an API key. They are added
    /// as they are, so encode special characters yourself.</param>
    /// <param name="persistentCache">Stores the tiles, so that each tile is requested only once, for example a
    /// <see cref="FileCache"/>. Null means that tiles are not stored.</param>
    /// <param name="configureHttpRequestMessage">Is called for each tile request before it is sent. Use it to add headers that the
    /// service needs, such as 'User-Agent' or 'Referer'.</param>
    /// <returns>The tile source.</returns>
    /// <exception cref="InvalidOperationException">The document is not a 'TileMap' resource.</exception>
    /// <exception cref="UriFormatException">An address in the document, or <paramref name="overrideUrl"/>, is not
    /// absolute.</exception>
    public static HttpTileSource CreateTileSource(Stream tileMapResource, string? overrideUrl = null,
        Dictionary<string, string>? customParameters = null, IPersistentCache<byte[]>? persistentCache = null,
        Action<HttpRequestMessage>? configureHttpRequestMessage = null)
    {
        var reader = new StreamReader(tileMapResource);
#pragma warning disable IL2026
        var serializer = new XmlSerializer(typeof(TileMap))
                         ?? throw new InvalidOperationException("Failed to create XmlSerializer");
        var tileMap = (TileMap?)serializer.Deserialize(reader)
#pragma warning restore IL2026                      
            ?? throw new InvalidOperationException("Failed to deserialize TileMap");
        var tileSchema = CreateSchema(tileMap);

        var tileUrls = new Dictionary<int, Uri>();
        foreach (var ts in tileMap.TileSets.TileSet)
        {
            tileUrls[int.Parse(ts.order)] = new Uri(ts.href);
        }
        var urlBuilder = CreateUrlBuilder(tileUrls, tileSchema.Format, overrideUrl, customParameters);
        var httpTileSource = new HttpTileSource(tileSchema, urlBuilder, persistentCache: persistentCache,
            configureHttpRequestMessage: configureHttpRequestMessage);

        return httpTileSource;
    }

    /// <summary>
    /// Downloads the XML document of a 'TileMap' resource and creates a tile source from it. The method returns at once and gives
    /// the result to the callback.
    /// </summary>
    /// <remarks>
    /// It has no way to wait for it or to cancel it, and the request has no User-Agent header. To avoid this download the document
    /// yourself and use <see cref="CreateTileSource"/>.
    /// </remarks>
    /// <param name="tileMapResourceUrl">The address of the document.</param>
    /// <param name="callback">Is called when the tile source is created or when it failed. This does not happen on the UI
    /// thread.</param>
    public static void CreateTileSourceAsync(string tileMapResourceUrl, CreateTileSourceCompleted callback)
    {
        CreateTileSourceAsync(tileMapResourceUrl, callback, null);
    }

    /// <summary>
    /// Does the same as <see cref="CreateTileSourceAsync(string, CreateTileSourceCompleted)"/>, with another address for the
    /// tiles.
    /// </summary>
    /// <param name="url">The address of the document.</param>
    /// <param name="callback">Is called when the tile source is created or when it failed. This does not happen on the UI
    /// thread.</param>
    /// <param name="overrideUrl">The address of the map, to use instead of the addresses in the document, which still
    /// have to be absolute. Null or empty means that the addresses in the document are used.</param>
    public static void CreateTileSourceAsync(string url, CreateTileSourceCompleted callback, string? overrideUrl)
    {
        var httpClientHandler = new HttpClientHandler();
        var httpClient = new HttpClient(httpClientHandler);

        _ = Task.Run(async () =>
        {
            HttpTileSource? httpTileSource = null;
            Exception? error = null;
            try
            {
                var stream = await httpClient.GetStreamAsync(new Uri(url)).ConfigureAwait(false);
                httpTileSource = CreateTileSource(stream, overrideUrl);
            }
            catch (Exception ex)
            {
                error = ex;
            }

            callback?.Invoke(httpTileSource, error);

        });
    }

    private static TileSchema CreateSchema(TileMap tileMap)
    {
        var schema = new TileSchema
        {
            OriginX = double.Parse(tileMap.Origin.x, CultureInfo.InvariantCulture),
            OriginY = double.Parse(tileMap.Origin.y, CultureInfo.InvariantCulture),
            Srs = tileMap.SRS,
            Name = tileMap.Title,
            Format = tileMap.TileFormat.extension,
            YAxis = YAxis.TMS,
            Extent = new Extent(
                double.Parse(tileMap.BoundingBox.minx, CultureInfo.InvariantCulture),
                double.Parse(tileMap.BoundingBox.miny, CultureInfo.InvariantCulture),
                double.Parse(tileMap.BoundingBox.maxx, CultureInfo.InvariantCulture),
                double.Parse(tileMap.BoundingBox.maxy, CultureInfo.InvariantCulture))
        };

        foreach (var tileSet in tileMap.TileSets.TileSet)
        {
            var unitsPerPixel = double.Parse(tileSet.unitsperpixel, CultureInfo.InvariantCulture);
            var level = int.Parse(tileSet.order);
            schema.Resolutions[level] = new Resolution
            (
                level,
                unitsPerPixel,
                int.Parse(tileMap.TileFormat.width),
                int.Parse(tileMap.TileFormat.height)
            );
        }

        return schema;
    }

    private static TmsUrlBuilder CreateUrlBuilder(IDictionary<int, Uri> tileUrls, string format, string? overrideUrl = null,
        Dictionary<string, string>? customParameters = null)
    {
        if (string.IsNullOrEmpty(overrideUrl))
            return new TmsUrlBuilder(tileUrls, format, customParameters);

        return new TmsUrlBuilder(new Uri(overrideUrl), format, customParameters);
    }
}
