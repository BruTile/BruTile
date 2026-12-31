// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// An extra dimension of a layer, such as the time or the elevation, with the values that you can ask for in a
/// request.
/// </summary>
public class Dimension : XmlObject
{
    /// <summary>
    /// Reads the element 'Dimension' of a capabilities document.
    /// </summary>
    /// <remarks>
    /// WMS versions before 1.3.0 have the values in a separate element 'Extent', which is not read.
    /// </remarks>
    /// <exception cref="WmsParsingException">The document has no attribute 'name' or no attribute 'units'.</exception>
    public Dimension(XElement el)
    {
        var att = el.Attribute("name") ?? throw WmsParsingException.AttributeNotFound("name");
        Name = att.Value;

        att = el.Attribute("units");
        if (att == null)
            throw WmsParsingException.AttributeNotFound("units");
        Units = att.Value;

        att = el.Attribute("unitSymbol");
        UnitSymbol = att != null ? att.Value : string.Empty;

        att = el.Attribute("default");
        Default = att != null ? att.Value : string.Empty;

        att = el.Attribute("multipleValues");
        if (att == null)
            MultipleValues = null;
        else
            MultipleValues = att.Value == "1";

        att = el.Attribute("nearestValue");
        if (att == null)
            NearestValue = null;
        else
            NearestValue = att.Value == "1";

        att = el.Attribute("current");
        if (att == null)
            Current = null;
        else
            Current = att.Value == "1";

        Value = el.Value;
    }

    /// <summary>
    /// The name of the dimension, such as 'time' or 'elevation'.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The units of the values, such as 'ISO8601' for a time or 'EPSG:5030' for an elevation.
    /// </summary>
    public string Units { get; set; }

    /// <summary>
    /// The symbol of the units, such as 'm'. It is an empty string when the document has none.
    /// </summary>
    public string UnitSymbol { get; set; }

    /// <summary>
    /// The value that the service uses when the request has none. It is an empty string when the document has none.
    /// </summary>
    public string Default { get; set; }

    /// <summary>
    /// True when you can ask for more than one value in a request. It is null when the document does not say it.
    /// </summary>
    /// <remarks>
    /// It is only true for the value '1' in the document. Any other value, also 'true', gives false. This also applies to
    /// <see cref="NearestValue"/> and <see cref="Current"/>.
    /// </remarks>
    public bool? MultipleValues { get; set; }

    /// <summary>
    /// True when the service takes the nearest value if there is no data for the value in the request. It is null when
    /// the document does not say it.
    /// </summary>
    public bool? NearestValue { get; set; }

    /// <summary>
    /// True when you can ask for the newest data with the value 'current'. This is for the time. It is null when the
    /// document does not say it.
    /// </summary>
    public bool? Current { get; set; }

    /// <summary>
    /// The values that you can ask for: one value, or a range with a step, such as '1990/2000/P1Y' for each year from
    /// 1990 to 2000. BruTile does not interpret the text.
    /// </summary>
    public string Value { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        Name = reader.GetAttribute("name");
        Units = reader.GetAttribute("units");
        UnitSymbol = reader.GetAttribute("unitSymbol");
        Default = reader.GetAttribute("default");
        var att = reader.GetAttribute("multipleValues");
        if (!string.IsNullOrEmpty(att)) MultipleValues = att == "1";
        att = reader.GetAttribute("nearestValue");
        if (!string.IsNullOrEmpty(att)) NearestValue = att == "1";
        att = reader.GetAttribute("current");
        if (!string.IsNullOrEmpty(att)) Current = att == "1";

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
        writer.WriteAttributeString("name", Name);
        writer.WriteAttributeString("units", Units);
        if (!string.IsNullOrEmpty(UnitSymbol))
            writer.WriteAttributeString("unitSymbol", UnitSymbol);
        if (!string.IsNullOrEmpty(Default))
            writer.WriteAttributeString("default", Default);
        if (MultipleValues.HasValue)
            writer.WriteAttributeString("multipleValues", MultipleValues.Value ? "1" : "0");
        if (NearestValue.HasValue)
            writer.WriteAttributeString("nearestValue", NearestValue.Value ? "1" : "0");
        if (Current.HasValue)
            writer.WriteAttributeString("current", Current.Value ? "1" : "0");
        writer.WriteValue(Value);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        var lst = new List<XAttribute>([new XAttribute(XName.Get("name"), Name), new XAttribute(XName.Get("units"), Units)]);

        if (!string.IsNullOrEmpty(UnitSymbol))
            lst.Add(new XAttribute(XName.Get("unitSymbol"), UnitSymbol));
        if (!string.IsNullOrEmpty(Default))
            lst.Add(new XAttribute(XName.Get("default"), Default));
        if (MultipleValues.HasValue)
            lst.Add(new XAttribute(XName.Get("multipleValues"), MultipleValues.Value ? "1" : "0"));
        if (NearestValue.HasValue)
            lst.Add(new XAttribute(XName.Get("nearestValue"), NearestValue.Value ? "1" : "0"));
        if (Current.HasValue)
            lst.Add(new XAttribute(XName.Get("current"), Current.Value ? "1" : "0"));

        return new XElement(XName.Get("Dimension", @namespace), lst.ToArray(), Value);
    }

    #endregion Overrides of XmlObject
}
