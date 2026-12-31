// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BruTile.Web;

namespace BruTile.Wmsc;

/// <summary>
/// Creates the URL of a tile as a GetMap request to a WMS service, for the area of that tile. It works for a WMS-C service and
/// also to get tiles from an ordinary WMS service.
/// </summary>
/// <remarks>
/// The BBOX in the URL always has x first, also for WMS version 1.3.0. That version asks for y first for some coordinate
/// systems, such as EPSG:4326. For those use version 1.1.1.
/// </remarks>
/// <param name="baseUrl">The address of the service. It can have a query.</param>
/// <param name="schema">The tile schema. Its <see cref="ITileSchema.Srs"/>, <see cref="ITileSchema.Format"/> and tile size are
/// part of the URL, so the format has to be a MIME type such as 'image/png'.</param>
/// <param name="layers">The names of the layers to draw in the tiles.</param>
/// <param name="styles">The names of the styles of the layers. When it is null or empty the URL has no STYLES.</param>
/// <param name="customParameters">Names and values to add to the query of each URL, for example TRANSPARENT and TRUE. They are
/// added as they are, so encode special characters yourself.</param>
/// <param name="version">The WMS version, for example '1.1.1'. From 1.3.0 the URL has CRS instead of SRS. When it is null or
/// empty the URL has no VERSION.</param>
public class WmscUrlBuilder(Uri baseUrl, ITileSchema schema, IEnumerable<string> layers, IEnumerable<string>? styles = null,
    IDictionary<string, string>? customParameters = null, string? version = null) : IUrlBuilder
{
    private readonly Uri _baseUrl = baseUrl;
    private readonly IDictionary<string, string>? _customParameters = customParameters;
    private readonly IList<string> _layers = layers.ToList();
    private readonly ITileSchema _schema = schema;
    private readonly List<string>? _styles = styles?.ToList();
    private readonly string? _version = version;

    /// <summary>
    /// Creates the URL builder with the address of the service as text.
    /// </summary>
    /// <param name="baseUrl">The address of the service. It can have a query.</param>
    /// <param name="schema">The tile schema. Its <see cref="ITileSchema.Srs"/>, <see cref="ITileSchema.Format"/> and tile size are
    /// part of the URL, so the format has to be a MIME type such as 'image/png'.</param>
    /// <param name="layers">The names of the layers to draw in the tiles.</param>
    /// <param name="styles">The names of the styles of the layers. When it is null or empty the URL has no STYLES.</param>
    /// <param name="customParameters">Names and values to add to the query of each URL, for example TRANSPARENT and TRUE. They are
    /// added as they are, so encode special characters yourself.</param>
    /// <param name="version">The WMS version, for example '1.1.1'. From 1.3.0 the URL has CRS instead of SRS. When it is null or
    /// empty the URL has no VERSION.</param>
    public WmscUrlBuilder(string baseUrl, ITileSchema schema, IEnumerable<string> layers, IEnumerable<string>? styles = null,
        IDictionary<string, string>? customParameters = null, string? version = null) :
        this(new Uri(baseUrl), schema, layers, styles, customParameters, version)
    { }

    /// <inheritdoc />
    public Uri GetUrl(TileInfo info)
    {
        var url = new StringBuilder(_baseUrl.AbsoluteUri);
        url.Append(string.IsNullOrWhiteSpace(_baseUrl.Query) ? "?SERVICE=WMS" : "&SERVICE=WMS");
        if (!string.IsNullOrEmpty(_version)) url.AppendFormat("&VERSION={0}", _version);
        url.Append("&REQUEST=GetMap");
        url.AppendFormat("&BBOX={0}", TileTransform.TileToWorld(new TileRange(info.Index.Col, info.Index.Row), info.Index.Level, _schema));
        url.AppendFormat("&FORMAT={0}", _schema.Format);
        url.AppendFormat("&WIDTH={0}", _schema.GetTileWidth(info.Index.Level));
        url.AppendFormat("&HEIGHT={0}", _schema.GetTileHeight(info.Index.Level));
        var crsFormat = !string.IsNullOrEmpty(_version) && string.CompareOrdinal(_version, "1.3.0") >= 0 ? "&CRS={0}" : "&SRS={0}";
        url.AppendFormat(crsFormat, _schema.Srs);
        url.AppendFormat("&LAYERS={0}", ToCommaSeparatedValues(_layers));
        if (_styles != null && _styles.Count > 0) url.AppendFormat("&STYLES={0}", ToCommaSeparatedValues(_styles));
        AppendCustomParameters(url);
        return new Uri(url.ToString());
    }

    private static string ToCommaSeparatedValues(IEnumerable<string> items)
    {
        var result = new StringBuilder();
        foreach (var str in items)
        {
            result.AppendFormat(CultureInfo.InvariantCulture, ",{0}", str);
        }
        if (result.Length > 0) result.Remove(0, 1);
        return result.ToString();
    }

    private void AppendCustomParameters(StringBuilder url)
    {
        if (_customParameters != null && _customParameters.Count > 0)
        {
            foreach (var name in _customParameters.Keys)
            {
                url.AppendFormat("&{0}={1}", name, _customParameters[name]);
            }
        }
    }
}

/// <summary>
/// The old name of <see cref="WmscUrlBuilder"/>. Use that instead.
/// </summary>
/// <param name="baseUrl">The address of the service. It can have a query.</param>
/// <param name="schema">The tile schema. Its <see cref="ITileSchema.Srs"/>, <see cref="ITileSchema.Format"/> and tile size are
/// part of the URL, so the format has to be a MIME type such as 'image/png'.</param>
/// <param name="layers">The names of the layers to draw in the tiles.</param>
/// <param name="styles">The names of the styles of the layers. When it is null or empty the URL has no STYLES.</param>
/// <param name="customParameters">Names and values to add to the query of each URL, for example TRANSPARENT and TRUE. They are
/// added as they are, so encode special characters yourself.</param>
/// <param name="version">The WMS version, for example '1.1.1'. From 1.3.0 the URL has CRS instead of SRS. When it is null or
/// empty the URL has no VERSION.</param>
[Obsolete("Use WmscUrlBuilder instead.")]
public class WmscRequest(Uri baseUrl, ITileSchema schema, IEnumerable<string> layers, IEnumerable<string>? styles = null,
       IDictionary<string, string>? customParameters = null, string? version = null) :
    WmscUrlBuilder(baseUrl, schema, layers, styles, customParameters, version), IRequest
{ }