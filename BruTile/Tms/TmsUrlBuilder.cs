// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BruTile.Web;

namespace BruTile.Tms;

/// <summary>
/// Creates the URL of a tile of a TMS service: 'address/level/column/row.extension', for example
/// 'http://tileserver.com/3/1/2.png'. When there is an address for each zoom level, the level is not added:
/// 'address/column/row.extension'.
/// </summary>
/// <remarks>
/// TMS numbers the rows upwards, so the tile schema has to have <see cref="YAxis.TMS"/>. This class does not check or convert
/// that. For most web maps, which number the rows downwards, use <see cref="BasicUrlBuilder"/>.
/// </remarks>
public class TmsUrlBuilder : IUrlBuilder
{
    private readonly string? _baseUrl;
    private readonly IDictionary<int, Uri>? _baseUrls;
    private readonly string _imageFormat;
    private readonly Dictionary<string, string>? _customParameters;
    private readonly IList<string>? _serverNodes;
    private readonly Random _random = new();
    private const string ServerNodeTag = "{S}";

    /// <summary>
    /// Creates a URL builder with one address for all zoom levels, and optionally several servers.
    /// </summary>
    /// <param name="baseUrl">The address of the map, without the zoom level. It can have the tag {S}, with a capital, for a service
    /// that has several servers.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="serverNodes">The values for the {S} tag. For each URL one is chosen at random.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    /// <exception cref="Exception">The address has the {S} tag and there are no server nodes, or the other way around.</exception>
    public TmsUrlBuilder(string baseUrl, string imageFormat, IList<string>? serverNodes = null,
     Dictionary<string, string>? customParameters = null)
        : this(imageFormat, serverNodes, customParameters)
    {
        _baseUrl = baseUrl;

        if (_baseUrl.Contains(ServerNodeTag))
        {
            if (serverNodes == null || serverNodes.Count == 0)
                throw new Exception("The '" + ServerNodeTag + "' tag was set but no server nodes were specified");
        }
        else
        {
            if (serverNodes != null && serverNodes.Count > 0)
                throw new Exception("Server nodes were specified but no '" + ServerNodeTag + "' tag was set");
        }
    }

    /// <summary>
    /// Creates a URL builder with one address for all zoom levels.
    /// </summary>
    /// <param name="baseUrl">The address of the map, without the zoom level.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    public TmsUrlBuilder(Uri baseUrl, string imageFormat, Dictionary<string, string>? customParameters = null)
        : this(imageFormat, null, customParameters)
    {
        _baseUrl = baseUrl.ToString();
    }

    /// <summary>
    /// Creates a URL builder with an address for each zoom level, as a TMS service gives them.
    /// </summary>
    /// <param name="baseUrls">The address for each zoom level. The zoom level is not added to it.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    public TmsUrlBuilder(IDictionary<int, Uri> baseUrls, string imageFormat,
        Dictionary<string, string>? customParameters = null)
        : this(imageFormat, null, customParameters)
    {
        _baseUrls = baseUrls;
    }

    private TmsUrlBuilder(string imageFormat, IList<string>? serverNodes = null,
        Dictionary<string, string>? customParameters = null)
    {
        _imageFormat = imageFormat;
        _serverNodes = serverNodes;
        _customParameters = customParameters;
    }

    /// <inheritdoc />
    public Uri GetUrl(TileInfo info)
    {
        var url = new StringBuilder(GetUrlForLevel(info.Index.Level));
        InsertRandomServerNode(url, _serverNodes, _random);
        AppendXY(url, info);
        AppendImageFormat(url, _imageFormat);
        AppendCustomParameters(url, _customParameters);
        return new Uri(url.ToString());
    }

    private string GetUrlForLevel(int level)
    {
        var url = new StringBuilder();
        // If a single url is specified for all levels return that one plus the level id
        if (_baseUrl != null)
        {
            url.Append(_baseUrl);
            if (!_baseUrl.EndsWith('/'))
                url.Append('/');
            url.Append(level).Append('/');
        }
        else if (_baseUrls != null)
        {
            url.Append(_baseUrls[level]);
            if (!_baseUrls[level].ToString().EndsWith('/'))
                url.Append('/');
        }
        else
        {
            throw new Exception("Both _baseUrl and _baseUrls where null. This should never happen.");
        }
        return url.ToString();
    }

    private static void InsertRandomServerNode(StringBuilder baseUrl, IList<string>? serverNodes, Random random)
    {
        if (serverNodes != null)
        {
            baseUrl.Replace(ServerNodeTag, serverNodes[random.Next(serverNodes.Count)]);
        }
    }

    private static void AppendImageFormat(StringBuilder url, string imageFormat)
    {
        if (!string.IsNullOrEmpty(imageFormat))
        {
            url.AppendFormat(CultureInfo.InvariantCulture, ".{0}", imageFormat);
        }
    }

    private static void AppendXY(StringBuilder url, TileInfo info)
    {
        url.AppendFormat(CultureInfo.InvariantCulture, "{0}/{1}", info.Index.Col, info.Index.Row);
    }

    private static void AppendCustomParameters(StringBuilder url, Dictionary<string, string>? customParameters)
    {
        if (customParameters == null) return;

        var first = true;
        foreach (var name in customParameters.Keys)
        {
            var value = customParameters[name];
            url.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}={2}", first ? "?" : "&", name, value);
            first = false;
        }
    }
}

/// <summary>
/// The old name of <see cref="TmsUrlBuilder"/>. Use that instead.
/// </summary>
[Obsolete("Use TmsUrlBuilder instead.")]
public class TmsRequest : TmsUrlBuilder, IUrlBuilder
{
    /// <summary>
    /// Creates a URL builder with one address for all zoom levels, and optionally several servers.
    /// </summary>
    /// <param name="baseUrl">The address of the map, without the zoom level. It can have the tag {S}, with a capital, for a service
    /// that has several servers.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="serverNodes">The values for the {S} tag. For each URL one is chosen at random.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    /// <exception cref="Exception">The address has the {S} tag and there are no server nodes, or the other way around.</exception>
    public TmsRequest(string baseUrl, string imageFormat, IList<string>? serverNodes = null,
               Dictionary<string, string>? customParameters = null)
        : base(baseUrl, imageFormat, serverNodes, customParameters)
    { }

    /// <summary>
    /// Creates a URL builder with one address for all zoom levels.
    /// </summary>
    /// <param name="baseUrl">The address of the map, without the zoom level.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    public TmsRequest(Uri baseUrl, string imageFormat, Dictionary<string, string>? customParameters = null)
        : base(baseUrl, imageFormat, customParameters)
    { }

    /// <summary>
    /// Creates a URL builder with an address for each zoom level, as a TMS service gives them.
    /// </summary>
    /// <param name="baseUrls">The address for each zoom level. The zoom level is not added to it.</param>
    /// <param name="imageFormat">The extension at the end of the URL, without a point, for example 'png'. When it is empty the URL has
    /// no extension.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example an API key. They are added as they
    /// are, so encode special characters yourself.</param>
    public TmsRequest(IDictionary<int, Uri> baseUrls, string imageFormat, Dictionary<string, string>? customParameters = null)
        : base(baseUrls, imageFormat, customParameters)
    { }
}
