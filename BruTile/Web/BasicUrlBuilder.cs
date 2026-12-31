// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BruTile.Web;

/// <summary>
/// Creates the URL of a tile from a text with tags, for example 'https://tile.openstreetmap.org/{z}/{x}/{y}.png'.
/// </summary>
/// <remarks>
/// The tags are {z} for the zoom level, {x} for the column, {y} for the row, {quadkey} for the quadkey that Bing Maps
/// uses, {s} for a server node and {k} for the API key. {0}, {1} and {2} are old names for {z}, {x} and {y}. The row is
/// used as it is: BruTile does not convert it, so the direction of the rows in the tile schema
/// (<see cref="ITileSchema.YAxis"/>) has to be the one of the service.
/// </remarks>
public class BasicUrlBuilder : IUrlBuilder
{
    /// <summary>
    /// Tag to be replaced by the quadkey that Bing Maps uses: a text of the digits 0 to 3, one for each zoom level,
    /// that represents the column, row and zoom level together. It is empty at level 0. A URL with this tag does not
    /// need the {x}, {y} and {z} tags.
    /// </summary>
    public const string QuadKeyTag = "{quadkey}";
    /// <summary>
    /// Tag to be replaced by column value.
    /// </summary>
    private const string XTag = "{x}";
    /// <summary>
    /// Tag to be replaced by row value.
    /// </summary>
    private const string YTag = "{y}";
    /// <summary>
    /// Tag to be replaced by zoom level value.
    /// </summary>
    private const string ZTag = "{z}";
    /// <summary>
    /// Tag to be replaced by server node entries, if any.
    /// </summary>
    private const string ServerNodeTag = "{s}";
    /// <summary>
    /// Tag to be replaced by api key, if defined.
    /// </summary>
    private const string ApiKeyTag = "{k}";
    private readonly string _urlFormatter;
    private int _nodeCounter;
    private readonly List<string>? _serverNodes;
    private readonly object _nodeCounterLock = new();

    /// <summary>
    /// Creates a URL builder.
    /// </summary>
    /// <param name="urlFormatter">The URL of a tile, with tags that are replaced for each tile.</param>
    /// <param name="serverNodes">The values for the {s} tag, for a service that has several servers. They are used in turn.
    /// When it is null or empty the tag stays in the URL.</param>
    /// <param name="apiKey">The value for the {k} tag. When it is null or empty the tag stays in the URL.</param>
    public BasicUrlBuilder(string urlFormatter, IEnumerable<string>? serverNodes = null, string? apiKey = null)
    {
        _urlFormatter = urlFormatter;
        _serverNodes = serverNodes?.ToList();

        // For backward compatibility
        _urlFormatter = _urlFormatter.Replace("{0}", ZTag);
        _urlFormatter = _urlFormatter.Replace("{1}", XTag);
        _urlFormatter = _urlFormatter.Replace("{2}", YTag);

        if (!string.IsNullOrEmpty(apiKey))
            _urlFormatter = _urlFormatter.Replace(ApiKeyTag, apiKey);
    }

    /// <inheritdoc />
    /// <exception cref="UriFormatException">The text is not a valid absolute URL after the tags are replaced.</exception>
    public Uri GetUrl(TileInfo info)
    {
        var stringBuilder = new StringBuilder(_urlFormatter);
        stringBuilder.Replace(XTag, info.Index.Col.ToString(CultureInfo.InvariantCulture));
        stringBuilder.Replace(YTag, info.Index.Row.ToString(CultureInfo.InvariantCulture));
        stringBuilder.Replace(ZTag, info.Index.Level.ToString(CultureInfo.InvariantCulture));
        stringBuilder.Replace(QuadKeyTag, TileXyToQuadKey(info.Index.Col, info.Index.Row, info.Index.Level));

        InsertServerNode(stringBuilder, _serverNodes);

        return new Uri(stringBuilder.ToString());
    }

    private void InsertServerNode(StringBuilder baseUrl, List<string>? serverNodes)
    {
        if (serverNodes != null && serverNodes.Count > 0)
        {
            var serverNode = GetNextServerNode(serverNodes);
            baseUrl.Replace(ServerNodeTag, serverNode);
        }
    }

    private string GetNextServerNode(List<string> serverNodes)
    {
        lock (_nodeCounterLock)
        {
            var serverNode = serverNodes[_nodeCounter++];
            if (_nodeCounter >= serverNodes.Count)
                _nodeCounter = 0;
            return serverNode;
        }
    }

    /// <summary>
    /// Gets the URL with its tags and the server nodes as text, for debugging. The API key is part of it, so do not write it to a
    /// log that others can read.
    /// </summary>
    /// <returns>The URL builder as text.</returns>
    public override string ToString()
    {
        var sb = new StringBuilder("[BasicRequest:");
        sb.AppendFormat("{0}", _urlFormatter);
        if (_serverNodes != null)
        {
            sb.AppendFormat(",(\"{0}\"", _serverNodes[0]);
            foreach (var serverNode in _serverNodes.Skip(1))
                sb.AppendFormat(",\"{0}\"", serverNode);
            sb.Append(')');
        }
        sb.Append(']');
        return sb.ToString();
    }

    /// <summary>
    /// Converts tile XY coordinates into a QuadKey at a specified level of detail.
    /// </summary>
    /// <param name="tileX">Tile X coordinate.</param>
    /// <param name="tileY">Tile Y coordinate.</param>
    /// <param name="level">Level of detail, from 1 (lowest detail)
    /// to 23 (highest detail).</param>
    /// <returns>A string containing the QuadKey.</returns>
    /// Stole this method from this nice blog: http://www.silverlightshow.net/items/Virtual-earth-deep-zooming.aspx. PDD.
    private static string TileXyToQuadKey(int tileX, int tileY, int level)
    {
        var quadKey = new StringBuilder();

        for (var i = level; i > 0; i--)
        {
            var digit = '0';
            var mask = 1 << (i - 1);

            if ((tileX & mask) != 0)
            {
                digit++;
            }

            if ((tileY & mask) != 0)
            {
                digit++;
                digit++;
            }

            quadKey.Append(digit);
        }

        return quadKey.ToString();
    }
}

/// <summary>
/// The old name of <see cref="BasicUrlBuilder"/>. Use that instead.
/// </summary>
/// <param name="urlFormatter">The URL of a tile, with tags that are replaced for each tile.</param>
/// <param name="serverNodes">The values for the {s} tag.</param>
/// <param name="apiKey">The value for the {k} tag.</param>
[Obsolete("Use BasicUrlBuilder instead.")]
public class BasicRequest(string urlFormatter, IEnumerable<string>? serverNodes = null, string? apiKey = null) :
    BasicUrlBuilder(urlFormatter, serverNodes, apiKey), IUrlBuilder
{ }