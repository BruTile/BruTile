// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BruTile.Tms;

/// <summary>
/// Reads the list of services of a TMS server. In TMS this is the root resource, the start of a server that can have several
/// services or versions.
/// </summary>
public class TmsRootParser
{
    /// <summary>
    /// Reads the list of services from the XML document of the root resource.
    /// </summary>
    /// <param name="result">The content of the document. It is not closed after reading.</param>
    /// <returns>The tile map services. Other kinds of services in the document are left out.</returns>
    /// <exception cref="System.Xml.XmlException">The document is not valid XML.</exception>
    public static IEnumerable<TileMapServiceItem> CreateFromResource(Stream result)
    {
        var xml = XDocument.Parse(new StreamReader(result).ReadToEnd());

        var services = new TmsRootParser();
        if (xml.Root is null)
            throw new InvalidDataException("The root of the tms xml was null");

        return xml.Root.Descendants("TileMapService")
            .Select(tileMapService => new TileMapServiceItem(
                tileMapService.Attribute("href")?.Value ?? string.Empty,
                tileMapService.Attribute("title")?.Value ?? string.Empty,
                tileMapService.Attribute("version")?.Value ?? string.Empty));
    }
}

/// <summary>
/// A service in the list of services of a TMS server. A value is empty when the document does not have it.
/// </summary>
/// <param name="Href">The address of the 'TileMapService' resource. Download it and pass it to
/// <see cref="TileMapService.CreateFromResource"/>.</param>
/// <param name="Title">The title of the service, to show to a user.</param>
/// <param name="Version">The version of the service, for example '1.0.0'.</param>
public record class TileMapServiceItem(string Href, string Title, string Version);

