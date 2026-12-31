// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// Who provides a layer: a title, a link and a logo, which you can show with the map.
/// </summary>
public class Attribution : XmlObject
{
    private OnlineResource _onlineResourceField;
    private LogoURL _logoUrlField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public Attribution()
    {
        Title = string.Empty;
    }

    /// <summary>
    /// Reads the element 'Attribution' of a capabilities document.
    /// </summary>
    public Attribution(XElement node, string @namespace)
        : this()
    {
        var element = node.Element(XName.Get("Title"));
        if (element != null) Title = element.Value;

        element = node.Element(XName.Get("OnlineResource"));
        if (element != null) OnlineResource = new OnlineResource(element);

        element = node.Element(XName.Get("LogoURL", @namespace));
        if (element != null) LogoURL = new LogoURL(element, @namespace);
    }

    /// <summary>
    /// The name of the provider, or an empty string.
    /// </summary>
    /// <remarks>
    /// It is only read from documents without an XML namespace, so before WMS 1.3.0. For a normal 1.3.0 document it is
    /// empty. This also applies to <see cref="OnlineResource"/>.
    /// </remarks>
    public string Title { get; set; }

    /// <summary>
    /// The address of the provider. Never null. See <see cref="Title"/> for WMS 1.3.0.
    /// </summary>
    public OnlineResource OnlineResource
    {
        get => _onlineResourceField ??= new OnlineResource();
        set => _onlineResourceField = value;
    }

    /// <summary>
    /// The logo of the provider. Never null: when there is none, its <see cref="Wms.LogoURL.Format"/> is null.
    /// </summary>
    public LogoURL LogoURL
    {
        get => _logoUrlField ??= new LogoURL();
        set => _logoUrlField = value;
    }

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        var isEmpty = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmpty)
        {
            reader.ReadStartElement("Title");
            Title = reader.ReadContentAsString();
            reader.ReadEndElement();
            OnlineResource.ReadXml(reader);
            LogoURL.ReadXml(reader);
            reader.ReadEndElement();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteElementString("Title", Namespace, Title);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
        writer.WriteStartElement("LogoURL", Namespace);
        LogoURL.WriteXml(writer);
        writer.WriteEndElement();
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("Attribution", @namespace),
            new XElement(XName.Get("Title", @namespace), Title),
            OnlineResource.ToXElement(@namespace),
            LogoURL.ToXElement(@namespace));
    }
}
