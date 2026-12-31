// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// An error that a WMS reports. It is a part of a <see cref="ServiceExceptionReport"/>, and not a .NET exception.
/// </summary>
public class ServiceException : XmlObject
{
    /// <summary>
    /// Reads the element 'ServiceException' of an error report.
    /// </summary>
    public ServiceException(XElement node)
    {
        var att = node.Attribute("code");
        Code = att != null ? att.Value : string.Empty;

        att = node.Attribute("locator");
        Locator = att != null ? att.Value : string.Empty;

        Value = node.Value;
    }

    /// <summary>
    /// The code of the error, such as 'InvalidUpdateSequence'. It is an empty string when the service gives none.
    /// </summary>
    public string Code
    {
        get;
        set;
    }

    /// <summary>
    /// The place in the request where the error is. It is an empty string when the service gives none.
    /// </summary>
    public string Locator
    {
        get;
        set;
    }

    /// <summary>
    /// The message of the error.
    /// </summary>
    public string Value { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        Code = reader.GetAttribute("code");
        Locator = reader.GetAttribute("locator");
        var isEmpty = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmpty)
        {
            Value = reader.ReadContentAsString();
            reader.ReadEndElement();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        if (!string.IsNullOrEmpty(Code))
            writer.WriteAttributeString("code", Code);
        if (!string.IsNullOrEmpty(Locator))
            writer.WriteAttributeString("locator", Locator);
        writer.WriteString(Value);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        var att = new List<XAttribute>();
        if (!string.IsNullOrEmpty(Code))
            att.Add(new XAttribute(XName.Get("code"), Code));
        if (!string.IsNullOrEmpty(Locator))
            att.Add(new XAttribute(XName.Get("locator"), Locator));

        return new XElement(XName.Get("ServiceException", @namespace), att.ToArray(), Value);
    }

    #endregion Overrides of XmlObject
}
