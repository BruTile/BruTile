// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// An identifier that an organization gave to the data of a layer.
/// </summary>
public class Identifier : XmlObject
{
    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public Identifier()
    { }

    /// <summary>
    /// Reads the element 'Identifier' of a capabilities document.
    /// </summary>
    public Identifier(XElement el)
    {
        var att = el.Attribute("authority");
        Authority = att?.Value ?? string.Empty;

        Value = el.Value;
    }

    /// <summary>
    /// The name of the organization. It refers to <see cref="AuthorityURL.Name"/>. It is an empty string when the
    /// document has none.
    /// </summary>
    public string Authority { get; set; }

    /// <summary>
    /// The identifier.
    /// </summary>
    [System.Xml.Serialization.XmlTextAttribute]
    public string Value { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        Authority = reader.GetAttribute("authority");
        var isEmpty = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmpty)
        {
            Value = reader.ReadContentAsString();
            reader.ReadEndElement();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        if (!string.IsNullOrEmpty(Authority))
            writer.WriteAttributeString("authority", Authority);
        writer.WriteString(Value);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        if (string.IsNullOrEmpty(Authority))
            return new XElement(XName.Get("Identifier", @namespace), Value);
        return new XElement(XName.Get("Identifier", @namespace),
            new XAttribute(XName.Get("authority"), Authority), Value);
    }

    #endregion Overrides of XmlObject
}
