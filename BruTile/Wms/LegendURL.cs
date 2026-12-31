// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link to an image with the legend of a style.
/// </summary>
public class LegendURL : XmlObject
{
    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public LegendURL()
    { }

    /// <summary>
    /// Reads the element 'LegendURL' of a capabilities document.
    /// </summary>
    /// <exception cref="System.FormatException">The width or the height is not a number.</exception>
    public LegendURL(XElement node, string ns)
    {
        var widthAttribute = node.Attribute(XName.Get("width"));
        if (widthAttribute != null)
            Width = int.Parse(widthAttribute.Value, NumberFormatInfo.InvariantInfo);

        var heightAttribute = node.Attribute(XName.Get("height"));
        if (heightAttribute != null)
            Height = int.Parse(heightAttribute.Value, NumberFormatInfo.InvariantInfo);

        var element = node.Element(XName.Get("Format", ns));
        Format = element?.Value ?? "png";

        element = node.Element(XName.Get("OnlineResource", ns));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("LegendURL", @namespace),
                            new XAttribute(XName.Get("width"), Width.ToString(NumberFormatInfo.InvariantInfo)),
                            new XAttribute(XName.Get("height"), Height.ToString(NumberFormatInfo.InvariantInfo)),
                            new XElement(XName.Get("Format", @namespace), Format),
                            OnlineResource.ToXElement(@namespace));
    }

    /// <summary>
    /// The MIME type of the image, such as 'image/png'. It is 'png', which is not a MIME type, when the document does not
    /// say it.
    /// </summary>
    public string Format { get; set; }

    /// <summary>
    /// The width of the image in pixels, or 0 when the document does not say it.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// The height of the image in pixels, or 0 when the document does not say it.
    /// </summary>
    public int Height { get; set; }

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
        reader.MoveToContent();
        var val = reader.GetAttribute("width");
        if (val != null) Width = int.Parse(val, NumberFormatInfo.InvariantInfo);
        val = reader.GetAttribute("height");
        if (val != null) Height = int.Parse(val, NumberFormatInfo.InvariantInfo);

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
        writer.WriteAttributeString("width", Width.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteAttributeString("height", Height.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteElementString("Format", Format);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
    }

    #endregion Overrides of XmlObject
}
