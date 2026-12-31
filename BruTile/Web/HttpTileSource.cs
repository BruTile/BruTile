// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BruTile.Cache;

namespace BruTile.Web;

/// <summary>
/// A tile source for a tile service on the web. It creates the URL of a tile, gets the tile and can store it in a cache.
/// To use a well known service see <see cref="BruTile.Predefined.KnownTileSources"/>.
/// </summary>
/// <remarks>
/// Outside the browser each request needs a User-Agent header that is specific to your application. See
/// <see cref="GetTileAsync(HttpClient, TileInfo, CancellationToken?)"/>.
/// </remarks>
/// <param name="tileSchema">The tile schema of the service. For most web maps this is a
/// <see cref="BruTile.Predefined.GlobalSphericalMercator"/>.</param>
/// <param name="urlBuilder">Creates the URL of a tile. For a URL with tags such as {z}, {x} and {y} use the constructor
/// that takes a text.</param>
/// <param name="name">The name of the tile source. Null gives an empty name.</param>
/// <param name="persistentCache">Stores the tiles, so that each tile is requested only once, for example a
/// <see cref="FileCache"/>. Null means that tiles are not stored.</param>
/// <param name="attribution">The attribution to show on or near the map.</param>
/// <param name="configureHttpRequestMessage">Is called for each request before it is sent. Use it to add headers that the
/// service needs, such as 'User-Agent' or 'Referer'.</param>
public class HttpTileSource(
    ITileSchema tileSchema,
    IUrlBuilder urlBuilder,
    string? name = null,
    IPersistentCache<byte[]>? persistentCache = null,
    Attribution? attribution = null,
    Action<HttpRequestMessage>? configureHttpRequestMessage = null) : IHttpTileSource, IUrlBuilder
{
    private readonly IUrlBuilder _urlBuilder = urlBuilder;

    /// <summary>
    /// Creates a tile source for a service that has the column, row and zoom level of a tile in its URL.
    /// </summary>
    /// <param name="tileSchema">The tile schema of the service. For most web maps this is a
    /// <see cref="BruTile.Predefined.GlobalSphericalMercator"/>.</param>
    /// <param name="urlFormatter">The URL of a tile, with tags that are replaced for each tile, for example
    /// 'https://tile.openstreetmap.org/{z}/{x}/{y}.png'. The tags are {z} for the zoom level, {x} for the column, {y} for the
    /// row, {quadkey} for the quadkey that Bing Maps uses, {s} for one of the <paramref name="serverNodes"/> and {k} for the
    /// <paramref name="apiKey"/>.</param>
    /// <param name="serverNodes">The values for the {s} tag, for a service that has several servers. They are used in
    /// turn.</param>
    /// <param name="apiKey">The value for the {k} tag. When it is null or empty the tag stays in the URL.</param>
    /// <param name="name">The name of the tile source. Null gives an empty name.</param>
    /// <param name="persistentCache">Stores the tiles, so that each tile is requested only once, for example a
    /// <see cref="FileCache"/>. Null means that tiles are not stored.</param>
    /// <param name="attribution">The attribution to show on or near the map.</param>
    /// <param name="configureHttpRequestMessage">Is called for each request before it is sent. Use it to add headers that the
    /// service needs, such as 'User-Agent' or 'Referer'.</param>
    public HttpTileSource(
        ITileSchema tileSchema,
        string urlFormatter,
        IEnumerable<string>? serverNodes = null,
        string? apiKey = null,
        string? name = null,
        IPersistentCache<byte[]>? persistentCache = null,
        Attribution? attribution = null,
        Action<HttpRequestMessage>? configureHttpRequestMessage = null)
        : this(tileSchema, new BasicUrlBuilder(urlFormatter, serverNodes, apiKey), name ?? "", persistentCache, attribution, configureHttpRequestMessage)
    { }

    /// <inheritdoc />
    public string Name { get; set; } = name ?? "";
    /// <inheritdoc />
    public ITileSchema Schema => tileSchema;
    /// <inheritdoc />
    public Attribution Attribution { get; set; } = attribution ?? new Attribution();
    /// <summary>
    /// The cache in which the tiles are stored. A tile that is in the cache is not requested again. The default is a
    /// <see cref="NullCache"/>, which stores nothing.
    /// </summary>
    public IPersistentCache<byte[]> PersistentCache { get; set; } = persistentCache ?? new NullCache();
    /// <summary>
    /// Is called for each request before it is sent, to add headers for example. It is set in the constructor. Null means
    /// that the request is sent as it is.
    /// </summary>
    public Action<HttpRequestMessage>? ConfigureHttpRequestMessage => configureHttpRequestMessage;

    /// <inheritdoc />
    public Uri GetUrl(TileInfo tileInfo) => _urlBuilder.GetUrl(tileInfo);

    /// <summary>
    /// Gets the data of a tile. When the tile is in <see cref="PersistentCache"/> it comes from there and no request is
    /// sent. Otherwise it is requested from the tile service and added to the cache.
    /// </summary>
    /// <remarks>
    /// Outside the browser the request needs a User-Agent header that is specific to your application. Set it in
    /// the <see cref="HttpClient.DefaultRequestHeaders"/> of <paramref name="httpClient"/>, or with the
    /// <c>configureHttpRequestMessage</c> argument of the constructor. BruTile has no default User-Agent, because
    /// a tile service blocks a User-Agent that many applications share as soon as one of them misuses the service.
    /// See https://brutile.github.io/BruTile/user-agent/.
    /// </remarks>
    /// <param name="httpClient">The client to send the request with. Use one client for all requests.</param>
    /// <param name="tileInfo">The tile to get. You normally get it from
    /// <see cref="ITileSchema.GetTileInfos(Extent, double)"/> of <see cref="Schema"/>.</param>
    /// <param name="cancellationToken">Cancels the request, for example when the tile is not in view anymore. Null means that
    /// the request can not be canceled.</param>
    /// <returns>The content of the tile as the service sends it, usually an encoded image such as a png or jpeg file. This
    /// class does not return null: it throws when the service does not give the tile.</returns>
    /// <exception cref="Exception">The request has no User-Agent header, and the code does not run in the browser.</exception>
    /// <exception cref="HttpRequestException">The request failed, or the service answered with an error status such as 404 or
    /// 401. See <see cref="HttpRequestException.StatusCode"/>.</exception>
    /// <exception cref="OperationCanceledException">The request was canceled or took longer than
    /// <see cref="HttpClient.Timeout"/>.</exception>
    public virtual async Task<byte[]?> GetTileAsync(HttpClient httpClient, TileInfo tileInfo,
        CancellationToken? cancellationToken = null)
    {
        var bytes = PersistentCache.Find(tileInfo.Index);

        if (bytes != null)
            return bytes;

        bytes = await GetTileAsync(httpClient, tileInfo, cancellationToken ?? CancellationToken.None);

        if (bytes != null)
            PersistentCache.Add(tileInfo.Index, bytes);

        return bytes;
    }

    private async Task<byte[]?> GetTileAsync(HttpClient httpClient, TileInfo tileInfo,
        CancellationToken cancellationToken)
    {
        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, GetUrl(tileInfo));
        if (ConfigureHttpRequestMessage is not null)
            ConfigureHttpRequestMessage(requestMessage);
        // A tile service needs to be able to tell applications apart, so that abuse by one application does not
        // get all users of BruTile blocked. Outside the browser the User-Agent does that. In the browser the
        // request is sent by the browser, which identifies itself and the web page, so no User-Agent is needed.
        if (!OperatingSystem.IsBrowser()
            && httpClient.DefaultRequestHeaders.UserAgent.Count == 0 && requestMessage.Headers.UserAgent.Count == 0)
            throw new Exception("Set a User-Agent header that is specific to your application or to this tile service.");
        using var response = await httpClient.SendAsync(requestMessage, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}
