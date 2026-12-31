// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BruTile.Web;

namespace BruTile.Wmts;

/// <summary>
/// Creates the URL of a tile of a WMTS service. <see cref="WmtsCapabilitiesParser"/> creates it for you.
/// </summary>
/// <remarks>
/// It replaces the tags {TileMatrix}, {TileRow} and {TileCol}. The parser replaces {TileMatrixSet} and {Style} before it
/// creates the URL builder. When you create one yourself, fill in these two in the templates first.
/// </remarks>
/// <param name="resourceUrls">The templates of the URLs, at least one. When there are several they are used in turn.</param>
/// <param name="levelToIdentifier">The name that the service uses for each zoom level, which is the value for
/// {TileMatrix}.</param>
public class WmtsUrlBuilder(IEnumerable<ResourceUrl> resourceUrls, IDictionary<int, string> levelToIdentifier) : IUrlBuilder
{
    /// <summary>
    /// Tag to be replaced by the column.
    /// </summary>
    public const string XTag = "{TileCol}";
    /// <summary>
    /// Tag to be replaced by the row. The row is used as it is. WMTS counts the rows from the top, so the tile schema
    /// has to have <see cref="YAxis.OSM"/>, as <see cref="WmtsTileSchema"/> has.
    /// </summary>
    public const string YTag = "{TileRow}";
    /// <summary>
    /// Tag to be replaced by the name that the service uses for the zoom level.
    /// </summary>
    public const string ZTag = "{TileMatrix}";
    /// <summary>
    /// Tag for the identifier of the tile matrix set. This class does not replace it.
    /// </summary>
    public const string TileMatrixSetTag = "{TileMatrixSet}";
    /// <summary>
    /// Tag for the identifier of the style. This class does not replace it.
    /// </summary>
    public const string StyleTag = "{Style}";

    private readonly List<ResourceUrl> _resourceUrls = resourceUrls.ToList();
    private int _resourceUrlCounter;
    private readonly object _syncLock = new();
    private readonly IDictionary<int, string> _levelToIdentifier = levelToIdentifier;

    /// <inheritdoc />
    /// <exception cref="KeyNotFoundException">The service has no name for the zoom level of the tile.</exception>
    public Uri GetUrl(TileInfo info)
    {
        var urlFormatter = GetNextServerNode();
        var stringBuilder = new StringBuilder(urlFormatter.Template);

        // For wmts we need to map the level int to an identifier of type string.
        var identifier = _levelToIdentifier[info.Index.Level];
        stringBuilder.Replace(XTag, info.Index.Col.ToString(CultureInfo.InvariantCulture));
        stringBuilder.Replace(YTag, info.Index.Row.ToString(CultureInfo.InvariantCulture));
        stringBuilder.Replace(ZTag, identifier);

        return new Uri(stringBuilder.ToString());
    }

    private ResourceUrl GetNextServerNode()
    {
        lock (_syncLock)
        {
            var serverNode = _resourceUrls[_resourceUrlCounter++];
            if (_resourceUrlCounter >= _resourceUrls.Count) _resourceUrlCounter = 0;
            return serverNode;
        }
    }
}

/// <summary>
/// The old name of <see cref="WmtsUrlBuilder"/>. Use that instead.
/// </summary>
/// <param name="resourceUrls">The templates of the URLs, at least one.</param>
/// <param name="levelToIdentifier">The name that the service uses for each zoom level.</param>
[Obsolete("Use WmtsUrlBuilder instead.")]
public class WmtsRequest(IEnumerable<ResourceUrl> resourceUrls, IDictionary<int, string> levelToIdentifier) :
    WmtsUrlBuilder(resourceUrls, levelToIdentifier), IRequest
{ }
