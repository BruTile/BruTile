// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A link to a list of the features in a layer.
/// </summary>
public class FeatureListURL : XmlObject
{
    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public FeatureListURL()
    { }

    /// <summary>
    /// Reads the element 'FeatureListURL' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The document has no 'Format' or no 'OnlineResource'.</exception>
    public FeatureListURL(XElement node, string ns)
    {
        var element = node.Element(XName.Get("Format", ns)) ?? throw WmsParsingException.ElementNotFound("Format");
        Format = element.Value;

        element = node.Element(XName.Get("OnlineResource", ns));
        if (element == null)
            throw WmsParsingException.ElementNotFound("OnlineResource");
        OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// The MIME type of the list.
    /// </summary>
    public string Format { get; set; }

    /// <summary>
    /// The address. It is never null: when there is none, its <see cref="Wms.OnlineResource.Href"/> is null.
    /// </summary>
    public OnlineResource OnlineResource
    {
        get => _onlineResourceField ??= new OnlineResource();
        set => _onlineResourceField = value;
    }

    #region Overrides of XmlObject

    /// <summary>
    /// Reads nothing, which is a known shortcoming. The constructor with an <see cref="XElement"/> does work.
    /// </summary>
    /// <param name="reader">A reader that is at the element of this object.</param>
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        if (reader.IsEmptyElement) { reader.Read(); return; }

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "Format":
                        Format = reader.ReadElementContentAsString();
                        break;
                    case "OnlineResource":
                        OnlineResource = new OnlineResource();
                        OnlineResource.ReadXml(reader);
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
        writer.WriteElementString("Format", Namespace, Format);
        writer.WriteStartElement("OnlineResource", Namespace);
        OnlineResource.WriteXml(writer);
        writer.WriteEndElement();
    }

    /// <summary>
    /// Creates the XML element of this object. Its name is 'DataURL' and not 'FeatureListURL'.
    /// </summary>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("DataURL", @namespace),
            new XElement(XName.Get("Format", @namespace), Format),
            OnlineResource.ToXElement(@namespace));
    }

    #endregion Overrides of XmlObject
}
