// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link to an image with the logo of the provider of a layer.
/// </summary>
public class LogoURL : XmlObject
{
    private OnlineResource _onlineResourceField;
    private int _width;
    private int _height;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public LogoURL()
    { }

    /// <summary>
    /// Reads the element 'LogoURL' of a capabilities document.
    /// </summary>
    /// <exception cref="System.Exception">The document has no width or no height.</exception>
    /// <exception cref="WmsPropertyException">The width or the height is less than 1.</exception>
    public LogoURL(XElement node, string ns)
    {
        var widthAttribute = node.Attribute(XName.Get("width"))
            ?? throw new System.Exception("Width node is null in xml");
        Width = int.Parse(widthAttribute.Value, NumberFormatInfo.InvariantInfo);
        var heightAttribute = node.Attribute(XName.Get("height"))
            ?? throw new System.Exception("Height node is null in xml");
        Height = int.Parse(heightAttribute.Value, NumberFormatInfo.InvariantInfo);

        var element = node.Element(XName.Get("Format", ns));
        Format = element?.Value ?? "png";

        element = node.Element(XName.Get("OnlineResource", ns));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// Creates the XML element of this object. Its name is 'StyleURL' and not 'LogoURL'.
    /// </summary>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("StyleURL", @namespace),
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
    /// The width of the image in pixels. It is 0 as long as it is not set.
    /// </summary>
    /// <exception cref="WmsPropertyException">The value is less than 1.</exception>
    public int Width
    {
        get => _width;
        set
        {
            if (value < 1)
                throw WmsPropertyException.PositiveInteger("Width", value);
            _width = value;
        }
    }

    /// <summary>
    /// The height of the image in pixels. It is 0 as long as it is not set.
    /// </summary>
    /// <exception cref="WmsPropertyException">The value is less than 1.</exception>
    public int Height
    {
        get => _height;
        set
        {
            if (value < 1)
                throw WmsPropertyException.PositiveInteger("Height", value);
            _height = value;
        }
    }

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
