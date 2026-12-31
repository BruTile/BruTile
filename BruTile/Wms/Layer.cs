// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// A layer of a WMS. It can have child layers, so the layers of a service are a tree.
/// </summary>
/// <remarks>
/// A layer with a <see cref="Name"/> can be requested. A layer without a name only groups its children.
/// <para>
/// In WMS a child layer inherits properties from its parent, such as the coordinate systems and the styles. BruTile
/// only copies <see cref="CRS"/>, and only from the direct parent. For other properties look at the parent layers
/// too.
/// </para>
/// </remarks>
public class Layer : XmlObject
{
    private KeywordList _keywordListField;

    private List<Layer> _childLayers;

    /// <summary>
    /// The name to use in requests, or an empty string when the document has none. Such a layer can not be requested
    /// itself.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The title to show to people. It is an empty string when the document has none.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// A longer description to show to people. It is an empty string when the document has none.
    /// </summary>
    public string Abstract { get; set; }

    /// <summary>
    /// The largest scale for which the layer is meant, or null when there is no limit. A value of 50000 means a scale of
    /// 1:50000.
    /// </summary>
    /// <remarks>
    /// The WMS standard calculates the scale with pixels of 0.28 millimeter. The older element 'ScaleHint' of WMS 1.1.1
    /// is not read.
    /// </remarks>
    public double? MinScaleDenominator { get; set; }

    /// <summary>
    /// The smallest scale for which the layer is meant, or null when there is no limit. A value of 50000 means a scale of
    /// 1:50000.
    /// </summary>
    /// <remarks>
    /// See <see cref="MinScaleDenominator"/>.
    /// </remarks>
    public double? MaxScaleDenominator { get; set; }

    private int _cascaded;

    /// <summary>
    /// How many times the layer was passed on from one WMS to another. It is 0 when the layer comes from this service
    /// itself, or when the document does not say it.
    /// </summary>
    /// <exception cref="WmsPropertyException">The value is less than 0.</exception>
    public int Cascaded
    {
        get => _cascaded;
        set
        {
            if (value < 0)
                throw WmsPropertyException.NonNegativeInteger("Cascaded", value);
            _cascaded = value;
        }
    }

    private int _fixedWidth;

    /// <summary>
    /// The only width in pixels in which the service gives maps of this layer. It is 0 when you can choose the width.
    /// </summary>
    /// <exception cref="WmsPropertyException">The value is less than 0.</exception>
    public int FixedWidth
    {
        get => _fixedWidth;
        set
        {
            if (value < 0)
                throw WmsPropertyException.NonNegativeInteger("FixedWidth", value);
            _fixedWidth = value;
        }
    }

    private int _fixedHeight;

    /// <summary>
    /// The only height in pixels in which the service gives maps of this layer. It is 0 when you can choose the height.
    /// </summary>
    /// <exception cref="WmsPropertyException">The value is less than 0.</exception>
    public int FixedHeight
    {
        get => _fixedHeight;
        set
        {
            if (value < 0)
                throw WmsPropertyException.NonNegativeInteger("FixedHeight", value);
            _fixedHeight = value;
        }
    }

    /// <summary>
    /// Creates a layer without a name and title.
    /// </summary>
    public Layer()
    {
        Queryable = false;
        Opaque = false;
        NoSubsets = false;
        BoundingBox = [];
    }

    /// <summary>
    /// Reads a layer and its child layers from the element 'Layer' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">A required element or attribute is missing in a part of the layer, such as
    /// the name of a style.</exception>
    /// <exception cref="WmsPropertyException">A number has a value that is not allowed.</exception>
    /// <exception cref="System.FormatException">A number can not be read.</exception>
    public Layer(XElement node, string ns)
    {
        var att = node.Attribute(XName.Get("queryable"));
        Queryable = att != null && att.Value == "1";

        att = node.Attribute(XName.Get("cascaded"));
        Cascaded = att != null ? int.Parse(att.Value, NumberFormatInfo.InvariantInfo) : 0;

        att = node.Attribute(XName.Get("opaque"));
        Opaque = att != null && att.Value == "1";

        att = node.Attribute(XName.Get("noSubsets"));
        NoSubsets = att != null && att.Value == "1";

        att = node.Attribute(XName.Get("fixedWidth"));
        FixedWidth = att != null ? int.Parse(att.Value, NumberFormatInfo.InvariantInfo) : 0;

        att = node.Attribute(XName.Get("fixedHeight"));
        FixedHeight = att != null ? int.Parse(att.Value, NumberFormatInfo.InvariantInfo) : 0;

        var element = node.Element(XName.Get("Name", ns));
        Name = element != null ? element.Value : string.Empty;

        element = node.Element(XName.Get("Title", ns));
        Title = element != null ? element.Value : string.Empty;

        element = node.Element(XName.Get("Abstract", ns));
        Abstract = element != null ? element.Value : string.Empty;

        element = node.Element(XName.Get("KeywordList", ns));
        if (element != null) _keywordListField = new KeywordList(element, ns);

        foreach (var el in node.Elements(XName.Get("CRS", ns)))
            CRS.Add(el.Value);

        foreach (var el in node.Elements(XName.Get("SRS", ns)))
            SRS.Add(el.Value);

        element = node.Element(XName.Get("EX_GeographicBoundingBox", ns));
        if (element != null) ExGeographicBoundingBox = new ExGeographicBoundingBox(element, ns);

        BoundingBox = [];
        foreach (var el in node.Elements(XName.Get("BoundingBox", ns)))
            BoundingBox.Add(new BoundingBox(el));

        Dimension = [];
        foreach (var el in node.Elements(XName.Get("Dimension", ns)))
            Dimension.Add(new Dimension(el));

        element = node.Element(XName.Get("Attribution", ns));
        if (element != null) Attribution = new Attribution(element, ns);

        AuthorityURL = [];
        foreach (var el in node.Elements(XName.Get("AuthorityURL", ns)))
            AuthorityURL.Add(new AuthorityURL(el, ns));

        Identifier = [];
        foreach (var el in node.Elements(XName.Get("Identifier", ns)))
            Identifier.Add(new Identifier(el));

        MetadataURL = [];
        foreach (var el in node.Elements(XName.Get("MetadataURL", ns)))
            MetadataURL.Add(new MetadataURL(el, ns));

        DataURL = [];
        foreach (var el in node.Elements(XName.Get("DataURL", ns)))
            DataURL.Add(new DataURL(el, ns));

        FeatureListURL = [];
        foreach (var el in node.Elements(XName.Get("FeatureListURL", ns)))
            FeatureListURL.Add(new FeatureListURL(el, ns));

        Style = [];
        foreach (var el in node.Elements(XName.Get("Style", ns)))
            Style.Add(new Style(el, ns));

        element = node.Element(XName.Get("MinScaleDenominator", ns));
        if (element != null)
            MinScaleDenominator = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);

        element = node.Element(XName.Get("MaxScaleDenominator", ns));
        if (element != null)
            MaxScaleDenominator = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);

        foreach (var layerNode in node.Elements(XName.Get("Layer", ns)))
        {
            var layer = new Layer(layerNode, ns);
            layer.CRS.AddRange(CRS); // The child CRSes are inherited from the parent. Section 7.2.4.6.7  of WMS spec 1.3.0
            layer.CRS = layer.CRS.Distinct().ToList(); // Lets do a distinct because I am not very sure a child could repeat the parent nodes
            ChildLayers.Add(layer);
        }
    }

    /// <summary>
    /// The keywords of the layer, for searching. Never null.
    /// </summary>
    public KeywordList KeywordList
    {
        get => _keywordListField ??= new KeywordList();
        set => _keywordListField = value;
    }

    /// <summary>
    /// The coordinate systems in which you can request the layer, such as 'EPSG:3857'. This is for WMS 1.3.0. For older
    /// versions it is empty, see <see cref="SRS"/>.
    /// </summary>
    /// <remarks>
    /// The coordinate systems of the direct parent layer are added. Those of the layers above the parent are not, so for
    /// a layer deeper in the tree the list can be incomplete.
    /// </remarks>
    public List<string> CRS { get; set; } = [];

    /// <summary>
    /// The coordinate systems in which you can request the layer, for WMS versions before 1.3.0. For 1.3.0 it is empty,
    /// see <see cref="CRS"/>.
    /// </summary>
    /// <remarks>
    /// The coordinate systems of the parent layers are not added. Look there too.
    /// </remarks>
    public List<string> SRS { get; set; } = [];

    /// <summary>
    /// The area of the layer in degrees of longitude and latitude, or null when the document has none for this layer.
    /// </summary>
    /// <remarks>
    /// WMS versions before 1.3.0 have the element 'LatLonBoundingBox' instead, which is not read. So for those versions
    /// this is null.
    /// </remarks>
    public ExGeographicBoundingBox ExGeographicBoundingBox { get; set; }

    /// <summary>
    /// The area of the layer in different coordinate systems. Not every coordinate system in <see cref="CRS"/> has one.
    /// </summary>
    public List<BoundingBox> BoundingBox { get; }

    /// <summary>
    /// The extra dimensions of the layer for which you can choose a value, such as the time or the elevation.
    /// </summary>
    public List<Dimension> Dimension { get; }

    /// <summary>
    /// Who provides the layer, or null when the document does not say it for this layer.
    /// </summary>
    public Attribution Attribution { get; set; }

    /// <summary>
    /// The organizations that gave the layer an <see cref="Identifier"/>.
    /// </summary>
    public List<AuthorityURL> AuthorityURL { get; }

    /// <summary>
    /// The identifiers that organizations gave to the data of the layer.
    /// </summary>
    public List<Identifier> Identifier { get; }

    /// <summary>
    /// Links to metadata about the data of the layer.
    /// </summary>
    public List<MetadataURL> MetadataURL { get; }

    /// <summary>
    /// Links to the data that the layer shows.
    /// </summary>
    public List<DataURL> DataURL { get; }

    /// <summary>
    /// Links to lists of the features in the layer.
    /// </summary>
    public List<FeatureListURL> FeatureListURL { get; }

    /// <summary>
    /// The styles in which you can request the layer.
    /// </summary>
    /// <remarks>
    /// The styles of the parent layers can also be used, but are not in this list.
    /// </remarks>
    public List<Style> Style { get; }

    /// <summary>
    /// The layers below this one. The list is empty when there are none.
    /// </summary>
    public List<Layer> ChildLayers
    {
        get => _childLayers ??= [];
        set => _childLayers = value;
    }

    /// <summary>
    /// True when you can ask for the features at a point with a GetFeatureInfo request.
    /// </summary>
    /// <remarks>
    /// It is only true for the value '1' in the document. The value 'true' is not recognized. This also applies to
    /// <see cref="Opaque"/> and <see cref="NoSubsets"/>.
    /// </remarks>
    public bool Queryable { get; set; }

    /// <summary>
    /// True when the map of the layer has no or almost no transparent parts, so that it hides the layers below it.
    /// </summary>
    public bool Opaque { get; set; }

    /// <summary>
    /// True when the service only gives a map of the complete area of the layer, and not of a part of it.
    /// </summary>
    public bool NoSubsets { get; set; }

    #region Overrides of XmlObject

    /// <summary>
    /// Not implemented.
    /// </summary>
    /// <exception cref="System.NotImplementedException">Always.</exception>
    public override void ReadXml(XmlReader reader)
    {
        throw new System.NotImplementedException();
    }

    /// <inheritdoc />
    public override void WriteXml(XmlWriter writer)
    {
        if (Queryable) writer.WriteAttributeString("queryable", "1");
        if (Cascaded > 0) writer.WriteAttributeString("cascaded", Cascaded.ToString(NumberFormatInfo.InvariantInfo));
        if (Opaque) writer.WriteAttributeString("opaque", "1");
        if (NoSubsets) writer.WriteAttributeString("noSubsets", "1");
        if (FixedWidth > 0) writer.WriteAttributeString("fixedWidth", FixedWidth.ToString(NumberFormatInfo.InvariantInfo));
        if (FixedHeight > 0) writer.WriteAttributeString("fixedHeight", FixedHeight.ToString(NumberFormatInfo.InvariantInfo));

        if (!string.IsNullOrEmpty(Name))
            writer.WriteElementString("Name", Namespace, Name);
        writer.WriteElementString("Title", Namespace, Title);
        if (!string.IsNullOrEmpty(Abstract))
            writer.WriteElementString("Abstract", Namespace, Abstract);
        WriteXmlItem("KeywordList", Namespace, writer, _keywordListField);
        WriteXmlList("CRS", Namespace, writer, CRS);
        WriteXmlList("SRS", Namespace, writer, SRS);
        WriteXmlItem("EX_GeographicBoundingBox", Namespace, writer, ExGeographicBoundingBox);
        WriteXmlList("BoundingBox", Namespace, writer, BoundingBox);
        WriteXmlList("Dimension", Namespace, writer, Dimension);
        WriteXmlItem("Attribution", Namespace, writer, Attribution);
        WriteXmlList("AuthorityURL", Namespace, writer, AuthorityURL);
        WriteXmlList("Identifier", Namespace, writer, Identifier);
        WriteXmlList("MetadataURL", Namespace, writer, MetadataURL);
        WriteXmlList("DataURL", Namespace, writer, DataURL);
        WriteXmlList("FeatureListURL", Namespace, writer, DataURL);
        WriteXmlList("Style", Namespace, writer, Style);
        if (MinScaleDenominator.HasValue)
            writer.WriteElementString("MinScaleDenominator", Namespace, MinScaleDenominator.Value.ToString(NumberFormatInfo.InvariantInfo));
        if (MaxScaleDenominator.HasValue)
            writer.WriteElementString("MaxScaleDenominator", Namespace, MaxScaleDenominator.Value.ToString(NumberFormatInfo.InvariantInfo));
        WriteXmlList("Layer", Namespace, writer, ChildLayers);
    }

    /// <summary>
    /// Creates an element 'Layer' without any content.
    /// </summary>
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("Layer", @namespace));
    }

    #endregion Overrides of XmlObject
}
