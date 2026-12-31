// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The area of a layer in one coordinate system.
/// </summary>
/// <remarks>
/// The values are in the units and the axis order of the document. In WMS 1.3.0 some coordinate systems have another
/// axis order: for 'EPSG:4326' x is the latitude and y is the longitude. BruTile does not swap them.
/// </remarks>
public class BoundingBox : XmlObject
{
    /// <summary>
    /// Reads the element 'BoundingBox' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The coordinate system or one of the four limits is missing.</exception>
    /// <exception cref="System.FormatException">A number can not be read.</exception>
    public BoundingBox(XElement node)
    {
        var att =
            node.Attribute(XName.Get("CRS")) ??
            node.Attribute(XName.Get("crs")) ??
            node.Attribute(XName.Get("SRS")) ??
            node.Attribute(XName.Get("srs"));

        if (att != null)
            CRS = att.Value;
        else
            throw WmsParsingException.AttributeNotFound("CRS/SRS");

        att = node.Attribute(XName.Get("minx"));
        if (att == null) throw WmsParsingException.AttributeNotFound("minx");
        MinX = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);
        att = node.Attribute(XName.Get("maxx"));
        if (att == null) throw WmsParsingException.AttributeNotFound("maxx");
        MaxX = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);
        att = node.Attribute(XName.Get("miny"));
        if (att == null) throw WmsParsingException.AttributeNotFound("miny");
        MinY = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);
        att = node.Attribute(XName.Get("maxy"));
        if (att == null) throw WmsParsingException.AttributeNotFound("maxy");
        MaxY = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);

        att = node.Attribute(XName.Get("resx"));
        if (att != null) ResX = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);
        att = node.Attribute(XName.Get("resy"));
        if (att != null) ResY = double.Parse(att.Value, NumberFormatInfo.InvariantInfo);
    }

    /// <inheritdoc />
    public override XElement ToXElement(string ns)
    {
        var attributes = new List<object>
                             {
                                 new XAttribute("CRS", CRS),
                                 new XAttribute("minx", MinX.ToString(NumberFormatInfo.InvariantInfo)),
                                 new XAttribute("maxx", MaxX.ToString(NumberFormatInfo.InvariantInfo)),
                                 new XAttribute("miny", MinY.ToString(NumberFormatInfo.InvariantInfo)),
                                 new XAttribute("maxy", MaxY.ToString(NumberFormatInfo.InvariantInfo))
                             };
        if (ResX.HasValue)
            attributes.Add(new XAttribute("resx", ResX.Value.ToString(NumberFormatInfo.InvariantInfo)));
        if (ResY.HasValue)
            attributes.Add(new XAttribute("resy", ResY.Value.ToString(NumberFormatInfo.InvariantInfo)));
        return new XElement(XName.Get("BoundingBox", ns), [.. attributes]);
    }

    /// <summary>
    /// The coordinate system, such as 'EPSG:3857'. For versions before 1.3.0 this is the value of the attribute 'SRS'.
    /// </summary>
    public string CRS { get; set; }

    /// <summary>
    /// The lowest value on the first axis.
    /// </summary>
    public double MinX { get; set; }

    /// <summary>
    /// The lowest value on the second axis.
    /// </summary>
    public double MinY { get; set; }

    /// <summary>
    /// The highest value on the first axis.
    /// </summary>
    public double MaxX { get; set; }

    /// <summary>
    /// The highest value on the second axis.
    /// </summary>
    public double MaxY { get; set; }

    /// <summary>
    /// The resolution of the data on the first axis, in units of the coordinate system per pixel, or null when the
    /// document does not say it.
    /// </summary>
    public double? ResX { get; set; }

    /// <summary>
    /// The resolution of the data on the second axis, in units of the coordinate system per pixel, or null when the
    /// document does not say it.
    /// </summary>
    public double? ResY { get; set; }

    #region Overrides of XmlObject

    /// <inheritdoc />
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        CRS = reader.GetAttribute("CRS");
        if (double.TryParse(reader.GetAttribute("minx"), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var minX))
            MinX = minX;
        if (double.TryParse(reader.GetAttribute("maxx"), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var maxX))
            MaxX = maxX;
        if (double.TryParse(reader.GetAttribute("miny"), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var minY))
            MinY = minY;
        if (double.TryParse(reader.GetAttribute("maxy"), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var maxY))
            MaxY = maxY;

        var res = reader.GetAttribute("resx");
        if (res != null && double.TryParse(res, NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var resX))
            ResX = resX;
        res = reader.GetAttribute("resy");
        if (res != null && double.TryParse(res, NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var resY))
            ResY = resY;
        var isEmptyElement = reader.IsEmptyElement;
        reader.ReadStartElement();
        if (!isEmptyElement)
        {
            reader.ReadEndElement();
        }
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        writer.WriteAttributeString("CRS", CRS);
        writer.WriteAttributeString("minx", MinX.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteAttributeString("maxx", MaxX.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteAttributeString("miny", MinY.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteAttributeString("maxy", MaxY.ToString(NumberFormatInfo.InvariantInfo));
        if (ResX.HasValue)
            writer.WriteAttributeString("resx", ResX.Value.ToString(NumberFormatInfo.InvariantInfo));
        if (ResY.HasValue)
            writer.WriteAttributeString("resy", ResY.Value.ToString(NumberFormatInfo.InvariantInfo));
    }

    #endregion Overrides of XmlObject
}
