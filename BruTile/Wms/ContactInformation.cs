// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// Whom to contact about a WMS. A text property is null when the document has no value for it.
/// </summary>
public class ContactInformation : XmlObject
{
    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public ContactInformation()
    { }

    /// <summary>
    /// Reads the element 'ContactInformation' of a capabilities document.
    /// </summary>
    public ContactInformation(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("ContactPersonPrimary", @namespace));
        if (element != null) ContactPersonPrimary = new ContactPersonPrimary(element, @namespace);

        element = node.Element(XName.Get("ContactPosition", @namespace));
        if (element != null) ContactPosition = element.Value;

        element = node.Element(XName.Get("ContactAddress", @namespace));
        if (element != null) ContactAddress = new ContactAddress(element, @namespace);

        element = node.Element(XName.Get("ContactVoiceTelephone", @namespace));
        if (element != null) ContactVoiceTelephone = element.Value;
        element = node.Element(XName.Get("ContactFacsimileTelephone", @namespace));
        if (element != null) ContactFacsimileTelephone = element.Value;
        element = node.Element(XName.Get("ContactElectronicMailAddress", @namespace));
        if (element != null) ContactElectronicMailAddress = element.Value;
    }

    /// <summary>
    /// True when none of the properties has a value.
    /// </summary>
    /// <remarks>
    /// It throws an exception as long as <see cref="ContactPersonPrimary"/> or <see cref="ContactAddress"/> is not in the
    /// document and was not used before. Read both properties first to prevent this.
    /// </remarks>
    /// <exception cref="System.NullReferenceException">There is no contact person or address yet.</exception>
    public bool IsEmpty =>
        _contactPersonPrimaryField.IsEmpty &
        string.IsNullOrEmpty(ContactPosition) &
        _contactAddressField.IsEmpty &
        string.IsNullOrEmpty(ContactVoiceTelephone) &
        string.IsNullOrEmpty(ContactFacsimileTelephone) &
        string.IsNullOrEmpty(ContactElectronicMailAddress);

    private ContactPersonPrimary _contactPersonPrimaryField;

    private ContactAddress _contactAddressField;

    /// <summary>
    /// The job title of the contact person.
    /// </summary>
    public string ContactPosition { get; set; }

    /// <summary>
    /// The telephone number.
    /// </summary>
    public string ContactVoiceTelephone { get; set; }

    /// <summary>
    /// The fax number.
    /// </summary>
    public string ContactFacsimileTelephone { get; set; }

    /// <summary>
    /// The email address.
    /// </summary>
    public string ContactElectronicMailAddress { get; set; }

    /// <summary>
    /// The contact person and the organization. Never null.
    /// </summary>
    public ContactPersonPrimary ContactPersonPrimary
    {
        get => _contactPersonPrimaryField ??= new ContactPersonPrimary();
        set => _contactPersonPrimaryField = value;
    }

    /// <summary>
    /// The postal address. Never null.
    /// </summary>
    public ContactAddress ContactAddress
    {
        get => _contactAddressField ??= new ContactAddress();
        set => _contactAddressField = value;
    }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "ContactInformation"))
            return;

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "ContactPersonPrimary":
                        ContactPersonPrimary.ReadXml(reader.ReadSubtree());
                        break;
                    case "ContactPosition":
                        ContactPosition = reader.ReadElementContentAsString();
                        break;
                    case "ContactAddress":
                        ContactAddress.ReadXml(reader.ReadSubtree());
                        break;
                    case "ContactVoiceTelephone":
                        ContactVoiceTelephone = reader.ReadElementContentAsString();
                        break;
                    case "ContactFacsimileTelephone":
                        ContactFacsimileTelephone = reader.ReadElementContentAsString();
                        break;
                    case "ContactElectronicMailAddress":
                        ContactElectronicMailAddress = reader.ReadElementContentAsString();
                        break;
                    default:
                        reader.Skip();
                        break;
                }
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
        if (!ContactPersonPrimary.IsEmpty)
        {
            writer.WriteStartElement("ContactPersonPrimary", Namespace);
            ContactPersonPrimary.WriteXml(writer);
            writer.WriteEndElement();
        }

        if (!string.IsNullOrEmpty(ContactPosition))
            writer.WriteElementString("ContactPosition", ContactPosition);

        if (!ContactAddress.IsEmpty)
        {
            writer.WriteStartElement("ContactAddress", Namespace);
            ContactAddress.WriteXml(writer);
            writer.WriteEndElement();
        }

        if (!string.IsNullOrEmpty(ContactVoiceTelephone))
            writer.WriteElementString("ContactVoiceTelephone", ContactVoiceTelephone);
        if (!string.IsNullOrEmpty(ContactFacsimileTelephone))
            writer.WriteElementString("ContactFacsimileTelephone", ContactFacsimileTelephone);
        if (!string.IsNullOrEmpty(ContactElectronicMailAddress))
            writer.WriteElementString("ContactElectronicMailAddress", ContactElectronicMailAddress);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        var elements = new List<object>();
        if (!ContactPersonPrimary.IsEmpty) elements.Add(ContactPersonPrimary.ToXElement(@namespace));
        if (!string.IsNullOrEmpty("ContactPosition")) elements.Add(new XElement(XName.Get("ContactPosition", @namespace), ContactPosition));
        if (!ContactAddress.IsEmpty) elements.Add(ContactAddress.ToXElement(@namespace));
        if (!string.IsNullOrEmpty("ContactPosition")) elements.Add(new XElement(XName.Get("ContactVoiceTelephone", @namespace), ContactVoiceTelephone));
        if (!string.IsNullOrEmpty("ContactPosition")) elements.Add(new XElement(XName.Get("ContactFacsimileTelephone", @namespace), ContactFacsimileTelephone));
        if (!string.IsNullOrEmpty("ContactPosition")) elements.Add(new XElement(XName.Get("ContactElectronicMailAddress", @namespace), ContactElectronicMailAddress));

        return new XElement(XName.Get("ContactInformation", @namespace), [.. elements]);
    }

    #endregion Overrides of XmlObject
}
