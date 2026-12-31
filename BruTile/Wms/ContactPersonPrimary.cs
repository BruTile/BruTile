// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The contact person for a WMS. A property is null when the document has no value for it.
/// </summary>
public class ContactPersonPrimary : XmlObject
{
    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public ContactPersonPrimary()
    { }

    /// <summary>
    /// Reads the element 'ContactPersonPrimary' of a capabilities document.
    /// </summary>
    public ContactPersonPrimary(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("ContactPerson", @namespace));
        if (element != null) ContactPerson = element.Value;

        element = node.Element(XName.Get("ContactOrganization", @namespace));
        if (element != null) ContactOrganization = element.Value;
    }

    /// <summary>
    /// The name of the person.
    /// </summary>
    public string ContactPerson { get; set; }

    /// <summary>
    /// The organization of the person.
    /// </summary>
    public string ContactOrganization { get; set; }

    /// <summary>
    /// True when none of the properties has a value.
    /// </summary>
    public bool IsEmpty => string.IsNullOrEmpty(ContactPerson) & string.IsNullOrEmpty(ContactOrganization);

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "ContactPersonPrimary"))
            return;

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                var isEmpty = reader.IsEmptyElement;
                switch (reader.LocalName)
                {
                    case "ContactPerson":
                        ContactPerson = isEmpty ? string.Empty : reader.ReadElementContentAsString();
                        break;
                    case "ContactOrganization":
                        ContactOrganization = isEmpty ? string.Empty : reader.ReadElementContentAsString();
                        break;

                    default:
                        reader.Skip();
                        break;
                }
            }
            else if (reader.NodeType == XmlNodeType.EndElement)
            {
                reader.ReadEndElement();
                return;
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
        writer.WriteElementString("ContactPerson", Namespace, ContactPerson);
        writer.WriteElementString("ContactOrganization", Namespace, ContactOrganization);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("ContactPersonPrimary", @namespace),
            new XElement(XName.Get("ContactPerson", @namespace), ContactPerson),
            new XElement(XName.Get("ContactOrganization", @namespace), ContactOrganization));
    }

    #endregion Overrides of XmlObject
}
