// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// An organization that gives identifiers to data, with an address where you can read more. See
/// <see cref="Identifier"/>.
/// </summary>
public class AuthorityURL : XmlObject
{
    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public AuthorityURL() { }

    /// <summary>
    /// Reads the element 'AuthorityURL' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The document has no attribute 'name'.</exception>
    public AuthorityURL(XElement node, string @namespace)
    {
        var att = node.Attribute("name") ?? throw WmsParsingException.AttributeNotFound("name");
        Name = att.Value;

        var element = node.Element(XName.Get("OnlineResource", @namespace));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// The name of the organization. <see cref="Identifier.Authority"/> refers to it.
    /// </summary>
    public string Name { get; set; }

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
        Name = reader.GetAttribute("name");

        var isEmptyElement = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmptyElement)
        {
            OnlineResource.ReadXml(reader);
            reader.ReadEndElement();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteAttributeString("name", Name);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("AuthorityURL", @namespace),
                            new XAttribute(XName.Get("name"), Name),
                            OnlineResource.ToXElement(@namespace));
    }

    #endregion Overrides of XmlObject
}
