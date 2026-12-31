// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link in a capabilities document.
/// </summary>
public class OnlineResource : XmlObject
{
    /// <summary>
    /// Creates a link of the type 'simple', without an address.
    /// </summary>
    public OnlineResource()
    {
        Type = "simple";
    }

    /// <summary>
    /// Reads the element 'OnlineResource' of a capabilities document.
    /// </summary>
    public OnlineResource(XElement node)
    {
        Href = node.Attribute(XName.Get("href", WmsNamespaces.Xlink))?.Value;
        Type = node.Attribute(XName.Get("type", WmsNamespaces.Xlink))?.Value;
    }

    /// <summary>
    /// Creates the XML element of this object, with its attributes.
    /// </summary>
    /// <remarks>
    /// A link without an address, such as an empty <see cref="OnlineResource"/>, gives an exception. This is a known
    /// shortcoming.
    /// </remarks>
    /// <param name="ns">The XML namespace of the element.</param>
    /// <returns>The new element.</returns>
    /// <exception cref="System.ArgumentNullException"><see cref="Href"/> or <see cref="Type"/> is null.</exception>
    public override XElement ToXElement(string ns)
    {
        return new XElement(XName.Get("OnlineResource", ns),
            new XAttribute(XName.Get("href", WmsNamespaces.Xlink), Href),
            new XAttribute(XName.Get("type"), Type));
    }

    /// <summary>
    /// The address, or null when there is none.
    /// </summary>
    [System.Xml.Serialization.XmlAttribute]
    public string Href { get; set; }

    /// <summary>
    /// The kind of XLink. The only value that WMS uses is 'simple'. It is null when the document does not say it. You can
    /// ignore it.
    /// </summary>
    public string Type { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        Href = reader.GetAttribute("href", WmsNamespaces.Xlink);
        Type = reader.GetAttribute("type");
        var isEmptyElement = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmptyElement)
            reader.ReadEndElement();
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteAttributeString("href", WmsNamespaces.Xlink, Href);
        writer.WriteAttributeString("type", Type);
    }

    #endregion Overrides of XmlObject
}
