// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The address for requests with one HTTP method. This is the base class of <see cref="Get"/> and <see cref="Post"/>.
/// </summary>
public class DCPTypeElement : XmlObject
{
    private readonly string _name;

    /// <summary>
    /// The HTTP method: 'Get' or 'Post'. It is also the name of the XML element.
    /// </summary>
    public string Name => _name;

    private OnlineResource _onlineResourceField;

    /// <summary>
    /// Creates an object without an address.
    /// </summary>
    /// <param name="name">The HTTP method.</param>
    protected DCPTypeElement(string name)
    {
        _name = name;
    }

    /// <summary>
    /// Reads the address from the element of the HTTP method in a capabilities document.
    /// </summary>
    /// <param name="name">The HTTP method.</param>
    /// <param name="node">The element.</param>
    /// <param name="namespace">The XML namespace of the child elements.</param>
    protected DCPTypeElement(string name, XElement node, string @namespace)
        : this(name)
    {
        var element = node.Element(XName.Get("OnlineResource", @namespace));
        if (element != null)
            OnlineResource = new OnlineResource(element);
    }

    /// <summary>
    /// The address to which you add the parameters of the request. Never null: when there is none, its
    /// <see cref="Wms.OnlineResource.Href"/> is null.
    /// </summary>
    /// <remarks>
    /// The address can already have a query, and it can end with '?' or '&amp;' or not.
    /// </remarks>
    public OnlineResource OnlineResource
    {
        get => _onlineResourceField ??= new OnlineResource();
        set => _onlineResourceField = value;
    }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, _name))

            OnlineResource = new OnlineResource();
        OnlineResource.ReadXml(reader);
        reader.ReadEndElement();
    }

    /// <summary>
    /// Writes the address.
    /// </summary>
    /// <remarks>
    /// It is in an element with the name of the HTTP method, and not in an element 'OnlineResource'. This is a known
    /// shortcoming.
    /// </remarks>
    /// <param name="writer">The writer to write to.</param>
    public override void WriteXml(XmlWriter writer)
    {
        WriteXmlItem(_name, Namespace, writer, OnlineResource);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get(_name, @namespace),
                            OnlineResource.ToXElement(@namespace));
    }

    #endregion Overrides of XmlObject
}
