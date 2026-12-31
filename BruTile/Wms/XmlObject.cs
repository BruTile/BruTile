// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace BruTile.Wms;

/// <summary>
/// The XML namespaces and addresses that BruTile uses for WMS documents.
/// </summary>
public static class WmsNamespaces
{
    /// <summary>
    /// The namespace of XLink. The addresses in a capabilities document are in its 'href' attribute.
    /// </summary>
    public static string Xlink => "http://www.w3.org/1999/xlink";

    /// <summary>
    /// The namespace of XML Schema instances, for the 'schemaLocation' attribute.
    /// </summary>
    public static string Xsi => "http://www.w3.org/2001/XMLSchema-instance";

    /// <summary>
    /// The address of the website with the OGC schemas.
    /// </summary>
    /// <remarks>
    /// This is not the namespace of WMS 1.3.0 documents. That is <see cref="XmlObject.WmsNamespaceUri"/>.
    /// </remarks>
    public static string Wms => "http://schemas.opengis.net";

    /// <summary>
    /// Gives the address of the DTD of a WMS document on the website with the OGC schemas.
    /// </summary>
    /// <remarks>
    /// Only the address for 1.1.1 is right: 'http://schemas.opengis.net/wms/1.1.1/capabilities_1_1_1.dtd'. For other
    /// versions the three numbers are in the reverse order, so 1.3.0 gives
    /// 'http://schemas.opengis.net/wms/0.3.1/capabilities_0_3_1.dtd'. This is a known shortcoming.
    /// </remarks>
    /// <param name="version">The WMS version.</param>
    /// <param name="schemaName">The name of the document, such as 'capabilities' or 'exception'.</param>
    /// <returns>The address. It always ends with '.dtd'.</returns>
    public static string WmsSchemaUrl(WmsVersionEnum version, string schemaName)
    {
        const string urlFormat = "http://schemas.opengis.net/wms/{0}.{1}.{2}/{3}_{0}_{1}_{2}.dtd";
        var versionBytes = BitConverter.GetBytes((int)version);

        if (!BitConverter.IsLittleEndian) Array.Reverse(versionBytes);
        return string.Format(urlFormat, versionBytes[0], versionBytes[1], versionBytes[2], schemaName);
    }
}

/// <summary>
/// The base class of the parts of a WMS capabilities document. Each class holds the values of one XML element.
/// </summary>
/// <remarks>
/// You normally do not create or read these objects yourself: <see cref="WmsCapabilities"/> reads the complete
/// document.
/// <para>
/// The constructors with an <see cref="XElement"/> read the values from that element. Their second argument is the
/// XML namespace of the child elements: <see cref="WmsNamespaceUri"/> for WMS 1.3.0 and an empty string for older
/// versions, which have no namespace.
/// </para>
/// <para>
/// Writing is not complete. <see cref="Capability"/>, <see cref="Service"/>, <see cref="Request"/>,
/// <see cref="OperationType"/> and <see cref="ServiceExceptionReport"/> do not implement <see cref="ToXElement"/>, so
/// their <see cref="ToString"/> throws too, and <see cref="Layer"/> gives an empty element.
/// </para>
/// </remarks>
public abstract class XmlObject : IXmlSerializable
{
    /// <summary>
    /// The XML namespace of the elements in a WMS 1.3.0 capabilities document.
    /// </summary>
    public const string WmsNamespaceUri = "http://www.opengis.net/wms";

    static XmlObject()
    {
        Namespace = WmsNamespaceUri;
    }

    #region Implementation of IXmlSerializable

    /// <summary>
    /// Always gives null, as <see cref="IXmlSerializable"/> asks.
    /// </summary>
    public XmlSchema GetSchema()
    {
        return null;
    }

    /// <summary>
    /// The XML namespace that <see cref="WriteXml"/> and <see cref="ToString"/> give to the elements.
    /// </summary>
    /// <remarks>
    /// There is one value for the whole program. Reading a <see cref="WmsCapabilities"/> document changes it to the
    /// namespace of that document, which is an empty string for a version before 1.3.0. The default is
    /// <see cref="WmsNamespaceUri"/>.
    /// <para>
    /// This is a known shortcoming: it is not safe when threads read or write documents of different versions at the same
    /// time. When you create XML, use <see cref="ToXElement"/> with the namespace that you need, or set this property
    /// just before writing.
    /// </para>
    /// </remarks>
    public static string Namespace { get; set; }

    /// <summary>
    /// Sets the properties from XML.
    /// </summary>
    /// <remarks>
    /// To read a capabilities document use <see cref="WmsCapabilities.CreateAsync(string, System.Net.ICredentials)"/> or
    /// a constructor of <see cref="WmsCapabilities"/>, which do not use this method.
    /// <para>
    /// Do not use it. It does not work in every class, which is a known shortcoming: <see cref="Capability"/>,
    /// <see cref="Layer"/>, <see cref="Service"/> and <see cref="ServiceExceptionReport"/> throw, <see cref="Request"/>,
    /// <see cref="OperationType"/>, <see cref="Style"/> and <see cref="FeatureListURL"/> read nothing, and
    /// <see cref="ExGeographicBoundingBox"/>, <see cref="MetadataURL"/> and <see cref="OnlineResource"/> miss a value.
    /// </para>
    /// </remarks>
    /// <param name="reader">A reader that is at the element of this object.</param>
    public abstract void ReadXml(XmlReader reader);

    /// <summary>
    /// Writes the attributes and the child elements of this object, in the namespace <see cref="Namespace"/>. The caller
    /// writes the start and the end of the element itself.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    public abstract void WriteXml(XmlWriter writer);

    /// <summary>
    /// Creates the XML element of this object, with its attributes and child elements.
    /// </summary>
    /// <param name="namespace">The XML namespace of the elements. An empty string gives elements without a
    /// namespace.</param>
    /// <returns>The new element.</returns>
    public abstract XElement ToXElement(string @namespace);

    /// <summary>
    /// Gives the XML of <see cref="ToXElement"/>, in the namespace <see cref="Namespace"/>.
    /// </summary>
    public override string ToString()
    {
        return ToXElement(Namespace).ToString();
    }

    #endregion Implementation of IXmlSerializable

    /// <summary>
    /// Writes an element for each text in a list.
    /// </summary>
    /// <param name="element">The name of the elements.</param>
    /// <param name="namespace">The XML namespace of the elements.</param>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="items">The texts. Nothing is written when the list is null or empty.</param>
    public static void WriteXmlList(string element, string @namespace, XmlWriter writer, IList<string> items)
    {
        if (items == null || items.Count == 0) return;

        foreach (var item in items)
            writer.WriteElementString(element, @namespace, item);
    }

    /// <summary>
    /// Writes an element for each object in a list. An object that is null is left out.
    /// </summary>
    /// <typeparam name="T">The type of the objects.</typeparam>
    /// <param name="element">The name of the elements.</param>
    /// <param name="namespace">The XML namespace of the elements.</param>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="items">The objects. Nothing is written when the list is null or empty.</param>
    protected static void WriteXmlList<T>(string element, string @namespace, XmlWriter writer, IList<T> items)
        where T : class, IXmlSerializable
    {
        if (items == null || items.Count == 0) return;

        foreach (var item in items)
        {
            WriteXmlItem(element, @namespace, writer, item);
        }
    }

    /// <summary>
    /// Writes an element with the content of an object.
    /// </summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="element">The name of the element.</param>
    /// <param name="namespace">The XML namespace of the element.</param>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="item">The object. Nothing is written when it is null.</param>
    internal protected static void WriteXmlItem<T>(string element, string @namespace, XmlWriter writer, T item)
        where T : class, IXmlSerializable
    {
        if (item == null)
            return;

        writer.WriteStartElement(element, @namespace);
        item.WriteXml(writer);
        writer.WriteEndElement();
    }

    /// <summary>
    /// Moves the reader to the next element and tells if that element is empty.
    /// </summary>
    /// <param name="reader">The reader to use.</param>
    /// <param name="localName">The name that the element must have. It is only checked when <paramref name="advance"/> is
    /// true.</param>
    /// <param name="advance">True to also read the start of the element, so that the reader is at its content.</param>
    /// <returns>True when the element is written as an empty element, such as '&lt;HTTP/&gt;'.</returns>
    /// <exception cref="XmlException"><paramref name="advance"/> is true and the element has another name.</exception>
    protected static bool CheckEmptyNode(XmlReader reader, string localName, bool advance = true)
    {
        reader.MoveToContent();
        var isEmpty = reader.IsEmptyElement;
        if (advance)
            reader.ReadStartElement(localName);
        return isEmpty;
    }
}
