// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A keyword of a service or a layer.
/// </summary>
public class Keyword : XmlObject
{
    /// <summary>
    /// The list of words from which the keyword comes, or an empty string.
    /// </summary>
    /// <remarks>
    /// It is always empty after reading a document, also when the document has the attribute 'vocabulary'.
    /// </remarks>
    public string Vocabulary { get; set; }

    /// <summary>
    /// The keyword itself. It can be more than one word.
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public Keyword()
    { }

    /// <summary>
    /// Reads the element 'Keyword' of a capabilities document.
    /// </summary>
    public Keyword(XElement node, string @namespace)
    {
        var att = node.Attribute(XName.Get("Vocabulary", @namespace));
        Vocabulary = att != null ? att.Value : string.Empty;

        Value = node.Value;
    }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        Vocabulary = reader.GetAttribute("vocabulary");
        var isEmpty = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmpty)
        {
            Value = reader.ReadContentAsString();
            reader.ReadEndElement();
        }
    }

    /// <summary>
    /// Writes the keyword.
    /// </summary>
    /// <remarks>
    /// <see cref="Vocabulary"/> is not written when it has a value. This is a known shortcoming.
    /// </remarks>
    /// <param name="writer">The writer to write to.</param>
    public override void WriteXml(XmlWriter writer)
    {
        if (string.IsNullOrEmpty(Vocabulary))
            writer.WriteAttributeString("vocabulary", Vocabulary);
        writer.WriteString(Value);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        if (string.IsNullOrEmpty(Vocabulary))
            return new XElement(XName.Get("Keyword", @namespace), Value);

        return new XElement(XName.Get("Keyword", @namespace),
            new XAttribute(XName.Get("vocabulary"), Vocabulary), Value);
    }

    #endregion Overrides of XmlObject
}
