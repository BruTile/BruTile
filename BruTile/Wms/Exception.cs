// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The ways in which a WMS can report an error.
/// </summary>
/// <remarks>
/// This is not a .NET exception, and BruTile itself does not use this class: <see cref="Capability.Exception"/> has
/// the formats of a capabilities document. A file that uses this namespace and <c>System</c> has to write
/// <c>System.Exception</c> for the .NET class.
/// </remarks>
public class Exception : XmlObject
{
    /// <summary>
    /// Reads the element 'Exception' of a capabilities document.
    /// </summary>
    public Exception(XElement node, string @namespace)
    {
        foreach (var format in node.Elements(XName.Get("Format", @namespace)))
            Format.Add(format.Value);
    }

    /// <summary>
    /// The formats, such as 'XML', 'INIMAGE' and 'BLANK'.
    /// </summary>
    public List<string> Format { get; } = [];

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "Exception"))
            return;

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                if (reader.LocalName == "Format")
                    Format.Add(reader.ReadElementContentAsString());
                else
                    reader.Skip();
            }
            else
            {
                reader.Read();
            }
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        WriteXmlList("Format", Namespace, writer, Format);
    }

    /// <summary>
    /// Creates the XML element of this object.
    /// </summary>
    /// <remarks>
    /// The elements get the namespace <see cref="XmlObject.Namespace"/>, and not the argument. This is a known
    /// shortcoming.
    /// </remarks>
    /// <param name="namespace">Is not used.</param>
    /// <returns>The new element.</returns>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("Exception", Namespace),
            Format.Select(format => new XElement(XName.Get("Format", Namespace), format)).ToArray<object>());
    }

    #endregion Overrides of XmlObject
}
