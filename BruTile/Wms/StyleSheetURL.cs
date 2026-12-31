// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link to a style sheet that describes how a style draws the data.
/// </summary>
public class StyleSheetURL : XmlObject
{
    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public StyleSheetURL()
    { }

    /// <summary>
    /// Reads the element 'StyleSheetURL' of a capabilities document.
    /// </summary>
    public StyleSheetURL(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("Format", @namespace));
        Format = element == null ? "png" : element.Value;

        element = node.Element(XName.Get("OnlineResource", @namespace));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// Creates the XML element of this object. Its name is 'StyleURL' and not 'StyleSheetURL'.
    /// </summary>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("StyleURL", @namespace),
                            new XElement(XName.Get("Format", @namespace), Format),
                            OnlineResource.ToXElement(@namespace));
    }

    /// <summary>
    /// The MIME type of the style sheet, such as 'text/xsl'. It is 'png', which is not a MIME type, when the document
    /// does not say it.
    /// </summary>
    public string Format { get; set; }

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

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteElementString("Format", Format);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
    }

    #endregion Overrides of XmlObject
}
