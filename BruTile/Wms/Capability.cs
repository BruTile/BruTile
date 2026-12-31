// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// What a WMS can do: the requests that it supports and its layers.
/// </summary>
public class Capability : XmlObject
{
    private Request _requestField;

    private List<string> _exceptionField;

    private Dictionary<XName, XNode> _extendedCapabilitiesField;

    private Layer _layerField;

    /// <summary>
    /// Creates an object without requests and layers.
    /// </summary>
    public Capability()
    { }

    /// <summary>
    /// Reads the element 'Capability' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">The document has no 'Request' or no 'Exception', or something is missing in
    /// one of the requests or layers.</exception>
    /// <exception cref="System.ArgumentException">The document has two extra elements with the same name.</exception>
    public Capability(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("Request", @namespace))
            ?? throw WmsParsingException.ElementNotFound("Request");
        Request = new Request(element, @namespace);

        foreach (var el in node.Elements())
        {
            if (el.Name.LocalName == "Request" || el.Name.LocalName == "Layer")
                continue;

            if (el.Name.LocalName == "Exception")
            {
                Exception.Add(el.Value);
                continue;
            }

            ExtendedCapabilities.Add(el.Name, el);
        }

        if (Exception.Count == 0)
            throw WmsParsingException.ElementNotFound("Exception");

        var baseNodeCreated = false;
        foreach (var layerNode in node.Elements(XName.Get("Layer", @namespace)))
        {
            var layer = new Layer(layerNode, @namespace);
            if (_layerField == null)
            {
                _layerField = layer;
            }

            else if (_layerField != null && !baseNodeCreated)
            {
                var tmpLayer = new Layer { Title = "Root Layer" };
                tmpLayer.ChildLayers.Add(Layer);
                tmpLayer.ChildLayers.Add(layer);
                Layer = tmpLayer;
                baseNodeCreated = true;
            }
            else
            {
                _layerField.ChildLayers.Add(layer);
            }
        }
    }

    /// <summary>
    /// The requests that the service supports, with their addresses and formats. Never null.
    /// </summary>
    public Request Request
    {
        get => _requestField ??= new Request();
        set => _requestField = value;
    }

    /// <summary>
    /// The ways in which the service can report an error, such as 'XML', 'INIMAGE' and 'BLANK'.
    /// </summary>
    /// <remarks>
    /// After reading a document the list has one text, in which all formats are joined, such as 'XMLINIMAGEBLANK'. This
    /// is a known shortcoming. To know if a format is supported, search for its name in that text.
    /// </remarks>
    [System.Xml.Serialization.XmlArrayAttribute(Order = 1)]
    [System.Xml.Serialization.XmlArrayItemAttribute("Format", IsNullable = false)]
    public List<string> Exception
    {
        get => _exceptionField ??= [];
        set => _exceptionField = value;
    }

    /// <summary>
    /// All child elements of 'Capability' other than 'Request', 'Exception' and 'Layer', by their name. The values are of
    /// the type <see cref="XElement"/>.
    /// </summary>
    /// <remarks>
    /// A WMS-C service has its tile sets in the element 'VendorSpecificCapabilities'.
    /// </remarks>
    public Dictionary<XName, XNode> ExtendedCapabilities
    {
        get => _extendedCapabilitiesField ??= [];
        set => _extendedCapabilitiesField = value;
    }

    /// <summary>
    /// The root of the tree of layers. The other layers are in its <see cref="Wms.Layer.ChildLayers"/>.
    /// </summary>
    /// <remarks>
    /// When the document has more than one layer at the top, this is an extra layer with the title 'Root Layer', and the
    /// layers of the document are its children. When the document has no layers, this is an empty layer.
    /// <para>
    /// The property is never null, but in these two cases most of the lists of this layer are null, such as
    /// <see cref="Wms.Layer.Style"/>, and so is its <see cref="Wms.Layer.Name"/>. Check for that when you walk the tree.
    /// Only <see cref="Wms.Layer.ChildLayers"/>, <see cref="Wms.Layer.CRS"/>, <see cref="Wms.Layer.SRS"/> and
    /// <see cref="Wms.Layer.BoundingBox"/> are always there. This is a known shortcoming.
    /// </para>
    /// </remarks>
    public Layer Layer
    {
        get => _layerField ??= new Layer();
        set => _layerField = value;
    }

    #region Overrides of XmlObject

    /// <summary>
    /// Reads the element from XML.
    /// </summary>
    /// <remarks>
    /// This does not work for a normal document, which is a known shortcoming.
    /// </remarks>
    /// <param name="reader">A reader that is at the element of this object.</param>
    /// <exception cref="XmlException">The element has an 'Exception' with a 'Format', as each WMS has.</exception>
    public override void ReadXml(XmlReader reader)
    {
        if (CheckEmptyNode(reader, "Capability"))
            throw WmsParsingException.ElementNotFound("Capability");

        var baseLayerCreated = false;

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "Request":
                        _requestField = new Request();
                        _requestField.ReadXml(reader.ReadSubtree());
                        break;

                    case "Exception":
                        _exceptionField ??= [];
                        var subReader = reader.ReadSubtree();
                        while (!subReader.EOF)
                        {
                            reader.ReadStartElement("Format");
                            var format = reader.ReadContentAsString();
                            reader.ReadEndElement();
                            _exceptionField.Add(format);
                        }
                        break;
                    case "Layer":
                        if (_layerField == null)
                        {
                            _layerField = new Layer();
                            _layerField.ReadXml(reader);
                        }
                        else
                        {
                            if (!baseLayerCreated)
                            {
                                var tmp = _layerField;
                                _layerField = new Layer();
                                _layerField.Name = _layerField.Title = "Created base layer";
                                _layerField.ChildLayers.Add(tmp);
                                baseLayerCreated = true;
                            }
                            var layer = new Layer();
                            layer.ReadXml(reader);
                            _layerField.ChildLayers.Add(layer);
                        }
                        break;

                    default:
                        ExtendedCapabilities.Add(XName.Get(reader.LocalName, reader.NamespaceURI), XNode.ReadFrom(reader));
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
        WriteXmlItem("Request", Namespace, writer, Request);
        writer.WriteStartElement("Exception", Namespace);
        if (_exceptionField != null)
        {
            foreach (var ex in Exception)
                writer.WriteElementString("Format", Namespace, ex);
        }
        writer.WriteEndElement();

        if (_extendedCapabilitiesField != null)
        {
            foreach (var xElement in _extendedCapabilitiesField)
                xElement.Value.WriteTo(writer);
        }

        WriteXmlItem("Layer", Namespace, writer, _layerField);
    }

    /// <summary>
    /// Not implemented.
    /// </summary>
    /// <exception cref="System.NotImplementedException">Always.</exception>
    public override XElement ToXElement(string @namespace)
    {
        throw new System.NotImplementedException();
    }

    #endregion Overrides of XmlObject
}
