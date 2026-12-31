// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The requests that a WMS supports.
/// </summary>
/// <remarks>
/// When the document does not have a request, the property is not null, but an object with empty lists.
/// </remarks>
public class Request : XmlObject
{
    private OperationType _getCapabilitiesField;

    private OperationType _getMapField;

    private OperationType _getFeatureInfoField;

    private Dictionary<XName, OperationType> _extendedOperationField;

    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public Request()
    { }

    /// <summary>
    /// Reads the element 'Request' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">One of the requests has no 'Format' or no 'DCPType'.</exception>
    /// <exception cref="System.ArgumentException">The document has two other requests with the same name.</exception>
    public Request(XElement node, string @namespace)
    {
        foreach (var element in node.Elements())
        {
            switch (element.Name.LocalName)
            {
                case "GetCapabilities":
                    GetCapabilities = new OperationType(element, @namespace);
                    break;
                case "GetMap":
                    GetMap = new OperationType(element, @namespace);
                    break;
                case "GetFeatureInfo":
                    GetFeatureInfo = new OperationType(element, @namespace);
                    break;
                default:
                    ExtendedOperation.Add(element.Name.LocalName, new OperationType(element, @namespace));
                    break;
            }
        }

        if (GetCapabilities == null)
            throw WmsParsingException.ElementNotFound("GetCapabilities");

        if (GetMap == null)
            throw WmsParsingException.ElementNotFound("GetMap");
    }

    /// <summary>
    /// The request for the capabilities document.
    /// </summary>
    public OperationType GetCapabilities
    {
        get => _getCapabilitiesField ??= new OperationType();
        set => _getCapabilitiesField = value;
    }

    /// <summary>
    /// The request for a map image. Its <see cref="OperationType.Format"/> has the image formats.
    /// </summary>
    public OperationType GetMap
    {
        get => _getMapField ??= new OperationType();
        set => _getMapField = value;
    }

    /// <summary>
    /// The request for information about the features at a point. It is optional: the service does not support it when
    /// <see cref="OperationType.DCPType"/> is empty.
    /// </summary>
    public OperationType GetFeatureInfo
    {
        get => _getFeatureInfoField ??= new OperationType();
        set => _getFeatureInfoField = value;
    }

    /// <summary>
    /// The other requests, by the name of their element without a namespace, such as 'GetLegendGraphic'.
    /// </summary>
    public Dictionary<XName, OperationType> ExtendedOperation
    {
        get => _extendedOperationField ??= [];
        set => _extendedOperationField = value;
    }

    #region Overrides of XmlObject

    /// <summary>
    /// Reads nothing, which is a known shortcoming. The constructor with an <see cref="XElement"/> does work.
    /// </summary>
    /// <param name="reader">A reader that is at the element of this object.</param>
    public override void ReadXml(XmlReader reader)
    {

        reader.MoveToContent();
        if (reader.IsEmptyElement)
        {
            reader.Read();
            return;
        }

        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                switch (reader.LocalName)
                {
                    case "GetCapabilities":
                        _getCapabilitiesField = new OperationType();
                        _getCapabilitiesField.ReadXml(reader);
                        break;
                    case "GetMap":
                        _getMapField = new OperationType();
                        _getMapField.ReadXml(reader);
                        break;
                    case "GetFeatureInfo":
                        _getFeatureInfoField = new OperationType();
                        _getFeatureInfoField.ReadXml(reader);
                        break;

                    default:
                        var name = XName.Get(reader.LocalName, reader.NamespaceURI);
                        var operation = new OperationType();
                        operation.ReadXml(reader);
                        ExtendedOperation.Add(name, operation);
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
        WriteXmlItem("GetCapabilities", Namespace, writer, GetCapabilities);
        WriteXmlItem("GetMap", Namespace, writer, GetMap);
        WriteXmlItem("GetFeatureInfo", Namespace, writer, _getFeatureInfoField);

        if (_extendedOperationField != null)
        {
            foreach (var operationType in _extendedOperationField)
            {
                var key = operationType.Key;
                WriteXmlItem(key.LocalName, key.NamespaceName, writer, operationType.Value);
            }
        }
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
