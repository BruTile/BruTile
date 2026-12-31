// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A way to send a request to a WMS. HTTP is the only one that exists.
/// </summary>
/// <remarks>
/// The name stands for Distributed Computing Platform.
/// </remarks>
public class DCPType : XmlObject
{
    /// <summary>
    /// Creates an object with an empty <see cref="Http"/>.
    /// </summary>
    public DCPType()
    {
        Http = new Http();
    }

    /// <summary>
    /// Reads the element 'DCPType' of a capabilities document.
    /// </summary>
    public DCPType(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("HTTP", @namespace));
        if (element != null)
            Http = new Http(element, @namespace);
    }

    /// <summary>
    /// The addresses for HTTP. It is null when the document has none.
    /// </summary>
    public Http Http { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "DCPType"))
            return;
        reader.MoveToContent();
        Http.ReadXml(reader.ReadSubtree());
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteStartElement("HTTP", Namespace);
        Http.WriteXml(writer);
        writer.WriteEndElement();
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("DCPType", @namespace),
            Http.ToXElement(@namespace));
    }

    #endregion Overrides of XmlObject
}

// ReSharper restore InconsistentNaming
