// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link to metadata about the data of a layer.
/// </summary>
public class MetadataURL : XmlObject
{
    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public MetadataURL()
    { }

    /// <summary>
    /// Reads the element 'MetadataURL' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The document has no attribute 'type'.</exception>
    public MetadataURL(XElement node, string @namespace)
    {
        var att = node.Attribute("type") ?? throw WmsParsingException.AttributeNotFound("type");
        Type = att.Value;

        var element = node.Element(XName.Get("Format", @namespace));
        Format = element == null ? "png" : element.Value;

        element = node.Element(XName.Get("OnlineResource", @namespace));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// Creates the XML element of this object. Its name is 'StyleURL' and not 'MetadataURL'.
    /// </summary>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("StyleURL", @namespace),
            new XAttribute(XName.Get("type"), Type),
            new XElement(XName.Get("Format", @namespace), Format),
                            OnlineResource.ToXElement(@namespace));
    }

    /// <summary>
    /// The MIME type of the metadata, such as 'text/xml'. It is 'png', which is not a MIME type, when the document does
    /// not say it.
    /// </summary>
    public string Format { get; set; }

    /// <summary>
    /// The standard that the metadata follows, such as 'ISO19115:2003' or 'FGDC:1998'.
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// The address. It is never null: when there is none, its <see cref="Wms.OnlineResource.Href"/> is null.
    /// </summary>
    public OnlineResource OnlineResource
    {
        get => _onlineResourceField ??= new OnlineResource();
        set => _onlineResourceField = value;
    }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        var isEmptyElement = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmptyElement)
        {
            reader.ReadStartElement("Format");
            Format = reader.ReadContentAsString();
            reader.ReadEndElement();
            OnlineResource.ReadXml(reader);
        }
    }

    /// <summary>
    /// Writes the format and the address. <see cref="Type"/> is not written.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteElementString("Format", Format);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
    }

    #endregion Overrides of XmlObject
}
