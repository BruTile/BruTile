// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A request that a WMS supports, such as GetMap, with its formats and addresses.
/// </summary>
public class OperationType : XmlObject
{
    private List<string> _formatField;
    private List<DCPType> _DCpTypeField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public OperationType()
    { }

    /// <summary>
    /// Reads the element of a request, such as 'GetMap', of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The document has no 'Format' or no 'DCPType'.</exception>
    public OperationType(XElement node, string @namespace)
    {
        foreach (var formatNode in node.Elements(XName.Get("Format", @namespace)))
            Format.Add(formatNode.Value);

        foreach (var dcptype in node.Elements(XName.Get("DCPType", @namespace)))
            DCPType.Add(new DCPType(dcptype, @namespace));

        if (Format.Count < 1)
            throw WmsParsingException.ElementNotFound("Format");
        if (DCPType.Count < 1)
            throw WmsParsingException.ElementNotFound("DCPType");
    }

    /// <summary>
    /// The MIME types that you can ask for in the request, such as 'image/png' for GetMap.
    /// </summary>
    public List<string> Format
    {
        get => _formatField ??= [];
        set => _formatField = value;
    }

    /// <summary>
    /// The addresses for the request. In practice there is one, with the address in
    /// <c>DCPType[0].Http.Get.OnlineResource.Href</c>.
    /// </summary>
    public List<DCPType> DCPType
    {
        get => _DCpTypeField ??= [];
        set => _DCpTypeField = value;
    }

    // ReSharper restore InconsistentNaming

    #region Overrides of XmlObject

    /// <summary>
    /// Reads nothing, which is a known shortcoming. The constructor with an <see cref="XElement"/> does work.
    /// </summary>
    /// <param name="reader">A reader that is at the element of this object.</param>
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "Format":
                        Format.Add(reader.ReadElementContentAsString());
                        break;
                    case "DCPType":
                        var tmp = new DCPType();
                        tmp.ReadXml(reader);
                        DCPType.Add(tmp);
                        break;
                    default:
                        reader.Skip();
                        break;
                }
            }
            else
            {
                reader.Read();
            }
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        WriteXmlList("Format", Namespace, writer, _formatField);
        WriteXmlList("DCPType", Namespace, writer, _DCpTypeField);
    }

    /// <summary>
    /// Not implemented.
    /// </summary>
    /// <exception cref="System.NotImplementedException">Always.</exception>
    public override XElement ToXElement(string @namespace)
    {
        throw new System.NotImplementedException();
    }

    #endregion Overrides of XmlObject
}
