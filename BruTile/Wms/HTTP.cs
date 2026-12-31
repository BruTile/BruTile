// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The addresses for requests over HTTP.
/// </summary>
public class Http : XmlObject
{
    private Get _getField;

    private Post _postField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public Http()
    { }

    /// <summary>
    /// Reads the element 'HTTP' of a capabilities document.
    /// </summary>
    public Http(XElement node, string ns)
    {
        var element = node.Element(XName.Get("Get", ns));
        if (element != null) _getField = new Get(element, ns);
        element = node.Element(XName.Get("Post", ns));
        if (element != null) _postField = new Post(element, ns);
    }

    /// <summary>
    /// The address for GET requests. Never null.
    /// </summary>
    public Get Get
    {
        get => _getField ??= new Get();
        set => _getField = value;
    }

    /// <summary>
    /// The address for POST requests, which not every service has. Never null: when there is none, the
    /// <see cref="Wms.OnlineResource.Href"/> of its <see cref="DCPTypeElement.OnlineResource"/> is null.
    /// </summary>
    public Post Post
    {
        get => _postField ??= new Post();
        set => _postField = value;
    }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "HTTP"))
            return;

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "Get":
                        Get = new Get();
                        Get.ReadXml(reader);
                        break;
                    case "Post":
                        _postField = new Post();
                        Post.ReadXml(reader);
                        break;
                    default:
                        reader.Skip();
                        break;
                }
            }
            else
                reader.Read();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        WriteXmlItem("Get", Namespace, writer, Get);
        WriteXmlItem("Post", Namespace, writer, _postField);
    }

    /// <summary>
    /// Creates the XML element of this object.
    /// </summary>
    /// <remarks>
    /// The element itself gets the namespace <see cref="XmlObject.Namespace"/>, and not the argument. This is a known
    /// shortcoming.
    /// </remarks>
    /// <param name="namespace">The XML namespace of the child elements.</param>
    /// <returns>The new element.</returns>
    public override XElement ToXElement(string @namespace)
    {
        if (_postField != null)
        {
            return new XElement(XName.Get("HTTP", Namespace),
                Get.ToXElement(@namespace), Post.ToXElement(@namespace));
        }
        return new XElement(XName.Get("HTTP", Namespace),
            Get.ToXElement(@namespace));
    }

    #endregion Overrides of XmlObject
}
