// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Net.Http;
using BruTile.Cache;
using BruTile.Web;

namespace BruTile.Predefined;

/// <summary>
/// The tile services for which BruTile has a predefined tile source. Pass one of them to
/// <see cref="KnownTileSources.Create"/>.
/// </summary>
/// <remarks>
/// BruTile does not own these services and has no agreement with them. Read the terms of a service before you use it in
/// your application.
/// </remarks>
public enum KnownTileSource
{
    /// <summary>
    /// The standard map of OpenStreetMap. It needs no API key.
    /// </summary>
    OpenStreetMap,
    /// <summary>
    /// The OpenCycleMap style of Thunderforest. It needs an API key of Thunderforest, passed as the
    /// <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tiles have
    /// 'API Key Required' printed on them.
    /// </summary>
    OpenCycleMap,
    /// <summary>
    /// The Transport style of Thunderforest. It needs an API key of Thunderforest, passed as the
    /// <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tiles have
    /// 'API Key Required' printed on them.
    /// </summary>
    OpenCycleMapTransport,
    /// <summary>
    /// The aerial and satellite images of Bing Maps. The terms of Bing Maps ask for an API key, see
    /// <see cref="KnownTileSources.RequiresApiKey"/>.
    /// </summary>
    BingAerial,
    /// <summary>
    /// The aerial and satellite images of Bing Maps with roads and labels. The terms of Bing Maps ask for an API key, see
    /// <see cref="KnownTileSources.RequiresApiKey"/>.
    /// </summary>
    BingHybrid,
    /// <summary>
    /// The road map of Bing Maps. The terms of Bing Maps ask for an API key, see
    /// <see cref="KnownTileSources.RequiresApiKey"/>.
    /// </summary>
    BingRoads,
    /// <summary>
    /// Does not work anymore. It points at a staging server of Bing Maps, which refuses all requests with HTTP
    /// status 400. Use <see cref="BingAerial"/>.
    /// </summary>
    [Obsolete("The staging server of Bing Maps does not serve tiles anymore. Use KnownTileSource.BingAerial.")]
    BingAerialStaging,
    /// <summary>
    /// Does not work anymore. It points at a staging server of Bing Maps, which refuses all requests with HTTP
    /// status 400. Use <see cref="BingHybrid"/>.
    /// </summary>
    [Obsolete("The staging server of Bing Maps does not serve tiles anymore. Use KnownTileSource.BingHybrid.")]
    BingHybridStaging,
    /// <summary>
    /// Does not work anymore. It points at a staging server of Bing Maps, which refuses all requests with HTTP
    /// status 400. Use <see cref="BingRoads"/>.
    /// </summary>
    [Obsolete("The staging server of Bing Maps does not serve tiles anymore. Use KnownTileSource.BingRoads.")]
    BingRoadsStaging,
    /// <summary>
    /// The Stamen Toner style, which Stadia Maps serves since 2023. It needs an API key of Stadia Maps, passed
    /// as the <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request
    /// fails with HTTP status 401.
    /// </summary>
    StamenToner,
    /// <summary>
    /// The Stamen Toner Lite style, which Stadia Maps serves since 2023. It needs an API key of Stadia Maps, passed
    /// as the <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request
    /// fails with HTTP status 401.
    /// </summary>
    StamenTonerLite,
    /// <summary>
    /// The Stamen Watercolor style, which Stadia Maps serves since 2023. It needs an API key of Stadia Maps, passed
    /// as the <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request
    /// fails with HTTP status 401.
    /// </summary>
    StamenWatercolor,
    /// <summary>
    /// The Stamen Terrain style, which Stadia Maps serves since 2023. It needs an API key of Stadia Maps, passed
    /// as the <c>apiKey</c> argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request
    /// fails with HTTP status 401.
    /// </summary>
    StamenTerrain,
    /// <summary>
    /// The topographic map of Esri, with borders, cities, water, roads and shaded relief. It needs no API key.
    /// </summary>
    EsriWorldTopo,
    /// <summary>
    /// The physical map of Esri, which shows the natural landscape. It has only low zoom levels. It needs no API key.
    /// </summary>
    EsriWorldPhysical,
    /// <summary>
    /// The height of the land as shaded relief, from Esri. It needs no API key.
    /// </summary>
    EsriWorldShadedRelief,
    /// <summary>
    /// Borders, cities, water and roads on a transparent background, from Esri. Draw it on top of another map. It needs no
    /// API key.
    /// </summary>
    EsriWorldReferenceOverlay,
    /// <summary>
    /// Roads, railways and airports, from Esri. It is meant to be drawn on top of another map. It needs no API key.
    /// </summary>
    EsriWorldTransportation,
    /// <summary>
    /// Borders and place names, from Esri. It is meant to be drawn on top of another map. It needs no API key.
    /// </summary>
    EsriWorldBoundariesAndPlaces,
    /// <summary>
    /// A dark gray map with few details, from Esri, to use as a background for your own data. It needs no API key.
    /// </summary>
    EsriWorldDarkGrayBase,
    /// <summary>
    /// The TopPlusOpen world map in color, of the German mapping agency BKG. It needs no API key.
    /// </summary>
    BKGTopPlusColor,
    /// <summary>
    /// The TopPlusOpen world map in shades of gray, of the German mapping agency BKG. It needs no API key.
    /// </summary>
    BKGTopPlusGrey,
    /// <summary>
    /// The standard street map (style explore.day) of HERE, from its Raster Tile API v3. It needs an API key of HERE, passed as the <c>apiKey</c>
    /// argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request fails with HTTP
    /// status 401.
    /// </summary>
    HereNormal,
    /// <summary>
    /// The satellite imagery (style satellite.day) of HERE, from its Raster Tile API v3. It needs an API key of HERE, passed as the <c>apiKey</c>
    /// argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request fails with HTTP
    /// status 401.
    /// </summary>
    HereSatellite,
    /// <summary>
    /// The satellite imagery with roads and labels (style explore.satellite.day) of HERE, from its Raster Tile API v3. It needs an API key of HERE, passed as the <c>apiKey</c>
    /// argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request fails with HTTP
    /// status 401.
    /// </summary>
    HereHybrid,
    /// <summary>
    /// The topographic map (style topo.day) of HERE, from its Raster Tile API v3. It needs an API key of HERE, passed as the <c>apiKey</c>
    /// argument of <see cref="KnownTileSources.Create"/>. Without a key the tile request fails with HTTP
    /// status 401.
    /// </summary>
    HereTerrain
}

/// <summary>
/// Creates tile sources for a number of well known tile services, so that you do not have to look up a URL.
/// </summary>
public static class KnownTileSources
{
    private static readonly Attribution OpenStreetMapAttribution = new(
        "© OpenStreetMap contributors", "https://www.openstreetmap.org/copyright");
    private static readonly string CurrentYear = DateTime.Today.Year.ToString();
    private static readonly Attribution BKGAttribution = new("© Bundesamt für Kartographie und Geodäsie (" + CurrentYear + ")",
                     "https://sg.geodatenzentrum.de/web_public/Datenquellen_TopPlus_Open.pdf");
    private static readonly Attribution ThunderforestAttribution = new(
        "Maps © Thunderforest, Data © OpenStreetMap contributors", "https://www.thunderforest.com");
    private static readonly Attribution HereAttribution = new("© HERE (" + CurrentYear + ")", "https://www.here.com");
    private static readonly Attribution StamenAttribution = new(
        "© Stadia Maps © Stamen Design © OpenMapTiles © OpenStreetMap contributors", "https://stadiamaps.com");

    /// <summary>
    /// Creates a tile source for a known tile service.
    /// </summary>
    /// <remarks>
    /// The Esri sources and the obsolete staging sources of Bing Maps have no attribution text. Look up in the terms
    /// of the service which text you have to show.
    /// </remarks>
    /// <param name="source">The tile service.</param>
    /// <param name="apiKey">The API key of the tile service, for the sources that use one: OpenCycleMap,
    /// OpenCycleMapTransport, the Stamen sources, the Bing sources and the Here sources. BruTile has no API keys
    /// of its own. You get a key from the tile service, under its terms. The other sources ignore this argument.
    /// See <see cref="RequiresApiKey"/> for the sources that do not work without a key.</param>
    /// <param name="persistentCache">Stores the tiles, so that each tile is requested only once, for example a
    /// <see cref="FileCache"/>. Null means that tiles are not stored.</param>
    /// <param name="configureHttpRequestMessage">Some http tile sources require specific headers, like a 'User-Agent' or 'Referer'. These can be added through this configuration method.</param>
    /// <param name="minZoomLevel">The lowest zoom level that you want. Levels that BruTile does not have for the service
    /// are left out, so the lowest level can be higher.</param>
    /// <param name="maxZoomLevel">The highest zoom level that you want. Levels that BruTile does not have for the
    /// service are left out, so the highest level can be lower.</param>
    /// <returns>The tile source. Its name is the name of <paramref name="source"/>. The zoom levels that it has are in
    /// <see cref="ITileSchema.Resolutions"/> of its schema.</returns>
    /// <exception cref="NotSupportedException"><paramref name="source"/> is not a value of
    /// <see cref="KnownTileSource"/>.</exception>
    public static HttpTileSource Create(KnownTileSource source = KnownTileSource.OpenStreetMap, string? apiKey = null,
        IPersistentCache<byte[]>? persistentCache = null, Action<HttpRequestMessage>? configureHttpRequestMessage = null,
        int minZoomLevel = 0, int maxZoomLevel = 20)
    {
        return source switch
        {
            KnownTileSource.OpenStreetMap => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(18, maxZoomLevel)),
                "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
                name: source.ToString(), persistentCache: persistentCache,
                attribution: OpenStreetMapAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.OpenCycleMap => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(17, maxZoomLevel)),
                ThunderforestUrl("cycle", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: ThunderforestAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.OpenCycleMapTransport => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(20, maxZoomLevel)),
                ThunderforestUrl("transport", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: ThunderforestAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BingAerial => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://t{s}.tiles.virtualearth.net/tiles/a{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: new Attribution("© Microsoft"), configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BingHybrid => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://t{s}.tiles.virtualearth.net/tiles/h{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: new Attribution("© Microsoft"), configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BingRoads => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://t{s}.tiles.virtualearth.net/tiles/r{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: new Attribution("© Microsoft"), configureHttpRequestMessage: configureHttpRequestMessage),
#pragma warning disable CS0618 // The staging sources are obsolete, but can still be created until they are removed
            KnownTileSource.BingAerialStaging => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "http://t{s}.staging.tiles.virtualearth.net/tiles/a{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BingHybridStaging => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "http://t{s}.staging.tiles.virtualearth.net/tiles/h{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BingRoadsStaging => new HttpTileSource(new GlobalSphericalMercator(Math.Max(1, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "http://t{s}.staging.tiles.virtualearth.net/tiles/r{quadkey}.jpeg?g=517&token={k}",
                ["0", "1", "2", "3", "4", "5", "6", "7"], apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                configureHttpRequestMessage: configureHttpRequestMessage),
#pragma warning restore CS0618
            KnownTileSource.StamenToner => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                StadiaUrl("stamen_toner", "png", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: StamenAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.StamenTonerLite => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                StadiaUrl("stamen_toner_lite", "png", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: StamenAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.StamenWatercolor => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(16, maxZoomLevel)),
                StadiaUrl("stamen_watercolor", "jpg", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: StamenAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.StamenTerrain => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                StadiaUrl("stamen_terrain", "png", apiKey),
                apiKey: apiKey, name: source.ToString(),
                persistentCache: persistentCache,
                attribution: StamenAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldTopo => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldPhysical => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(8, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/World_Physical_Map/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldShadedRelief => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(13, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/World_Shaded_Relief/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldReferenceOverlay => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(13, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/Reference/World_Reference_Overlay/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldTransportation => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/Reference/World_Transportation/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldBoundariesAndPlaces => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://server.arcgisonline.com/ArcGIS/rest/services/Reference/World_Boundaries_and_Places/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.EsriWorldDarkGrayBase => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(16, maxZoomLevel)),
                "https://server.arcgisonline.com/arcgis/rest/services/Canvas/World_Dark_Gray_Base/MapServer/tile/{z}/{y}/{x}",
                name: source.ToString(), persistentCache: persistentCache, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BKGTopPlusColor => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://sg.geodatenzentrum.de/wmts_topplus_open/tile/1.0.0/web_scale/default/WEBMERCATOR/{z}/{y}/{x}.png",
                name: source.ToString(), persistentCache: persistentCache,
                attribution: BKGAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.BKGTopPlusGrey => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(19, maxZoomLevel)),
                "https://sg.geodatenzentrum.de/wmts_topplus_open/tile/1.0.0/web_scale_grau/default/WEBMERCATOR/{z}/{y}/{x}.png",
                name: source.ToString(), persistentCache: persistentCache,
                attribution: BKGAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.HereNormal => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(20, maxZoomLevel)),
                HereUrl("explore.day", "png8", apiKey),
                apiKey: apiKey, name: source.ToString(), persistentCache: persistentCache,
                attribution: HereAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.HereSatellite => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(20, maxZoomLevel)),
                HereUrl("satellite.day", "jpeg", apiKey),
                apiKey: apiKey, name: source.ToString(), persistentCache: persistentCache,
                attribution: HereAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.HereHybrid => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(20, maxZoomLevel)),
                HereUrl("explore.satellite.day", "jpeg", apiKey),
                apiKey: apiKey, name: source.ToString(), persistentCache: persistentCache,
                attribution: HereAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            KnownTileSource.HereTerrain => new HttpTileSource(new GlobalSphericalMercator(Math.Max(0, minZoomLevel), Math.Min(20, maxZoomLevel)),
                HereUrl("topo.day", "png8", apiKey),
                apiKey: apiKey, name: source.ToString(), persistentCache: persistentCache,
                attribution: HereAttribution, configureHttpRequestMessage: configureHttpRequestMessage),
            _ => throw new NotSupportedException("KnownTileSource not known"),
        };
    }

    /// <summary>
    /// Tells if a known tile source gives no usable tiles without an API key. Use it to tell the user that a
    /// key is missing, instead of showing a map that stays empty. For these sources pass your own key as the
    /// <c>apiKey</c> argument of <see cref="Create"/>. BruTile has no API keys of its own.
    /// </summary>
    /// <remarks>
    /// Without a key the OpenCycleMap sources give tiles that have 'API Key Required' printed on them, and the
    /// tile requests of the Stamen and Here sources fail with HTTP status 401. The Bing sources are not included: the terms of Bing
    /// Maps ask for a key, but the tiles are served without one.
    /// </remarks>
    /// <param name="source">The source</param>
    /// <returns>True if the source needs an API key</returns>
    public static bool RequiresApiKey(KnownTileSource source)
    {
        return source is KnownTileSource.OpenCycleMap or KnownTileSource.OpenCycleMapTransport
            or KnownTileSource.StamenToner or KnownTileSource.StamenTonerLite
            or KnownTileSource.StamenWatercolor or KnownTileSource.StamenTerrain
            or KnownTileSource.HereNormal or KnownTileSource.HereSatellite
            or KnownTileSource.HereHybrid or KnownTileSource.HereTerrain;
    }

    // Without an API key Thunderforest still answers, with tiles that have 'API Key Required' printed on them.
    // So the key is left out of the url when there is none, instead of sending an invalid one, which gives a 401.
    private static string ThunderforestUrl(string style, string? apiKey)
    {
        var url = $"https://tile.thunderforest.com/{style}/{{z}}/{{x}}/{{y}}.png";
        return string.IsNullOrEmpty(apiKey) ? url : url + "?apikey={k}";
    }

    // Stadia Maps serves the Stamen styles since 2023. Without an API key it answers with a 401, also when the
    // url has no key at all, so there is nothing to gain by sending an empty one.
    private static string StadiaUrl(string style, string extension, string? apiKey)
    {
        var url = $"https://tiles.stadiamaps.com/tiles/{style}/{{z}}/{{x}}/{{y}}.{extension}";
        return string.IsNullOrEmpty(apiKey) ? url : url + "?api_key={k}";
    }

    // The Raster Tile API v3 of HERE. It replaces the Map Tile API v2, which HERE has switched off. Without an
    // API key it answers with a 401, also when the url has no key at all.
    private static string HereUrl(string style, string format, string? apiKey)
    {
        var url = $"https://maps.hereapi.com/v3/base/mc/{{z}}/{{x}}/{{y}}/{format}?style={style}&size=256";
        return string.IsNullOrEmpty(apiKey) ? url : url + "&apiKey={k}";
    }
}
