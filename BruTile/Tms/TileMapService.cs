// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

#nullable disable

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Tms;

/// <summary>
/// The list of maps of a TMS service. In TMS this is the 'TileMapService' resource.
/// </summary>
public class TileMapService
{
    /// <summary>
    /// The maps of the service.
    /// </summary>
    public IEnumerable<TileMapItem> TileMaps { get; set; }
    /// <summary>
    /// The version of the service. <see cref="CreateFromResource"/> does not fill it in, so it is null, also when the
    /// document has a version. This is a known shortcoming.
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Reads the list of maps from the XML document of a 'TileMapService' resource.
    /// </summary>
    /// <param name="result">The content of the document. It is not closed after reading.</param>
    /// <returns>The service with its maps. There are no maps when the document has no 'TileMap' elements.</returns>
    /// <exception cref="XmlException">The document is not valid XML.</exception>
    public static TileMapService CreateFromResource(Stream result)
    {
        var tileMapService = new TileMapService();

        var xml = XDocument.Parse(new StreamReader(result).ReadToEnd());

        if (xml.Root == null) throw new XmlException("TMS xml root is null");

        tileMapService.TileMaps = xml.Root.Descendants("TileMap").Select(tileMap => new TileMapItem
        {
            Href = tileMap.Attribute("href")?.Value,
            Srs = tileMap.Attribute("srs")?.Value,
            Title = tileMap.Attribute("title")?.Value,
            Profile = tileMap.Attribute("profile")?.Value
        });

        return tileMapService;
    }
}

/// <summary>
/// A map in the list of maps of a TMS service. A value is null when the document does not have it.
/// </summary>
public class TileMapItem
{
    /// <summary>
    /// The address of the 'TileMap' resource of the map. Download it and pass it to
    /// <see cref="TileMapParser.CreateTileSource"/>.
    /// </summary>
    public string Href { get; set; }
    /// <summary>
    /// The identifier of the coordinate system of the map, for example 'EPSG:4326'.
    /// </summary>
    public string Srs { get; set; }
    /// <summary>
    /// The title of the map, to show to a user.
    /// </summary>
    public string Title { get; set; }
    /// <summary>
    /// The name of the way in which the map is divided into tiles, for example 'global-geodetic'. BruTile does not use it.
    /// </summary>
    public string Profile { get; set; }
}
