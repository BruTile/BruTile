// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The errors that a WMS reports instead of a normal answer. See
/// <see cref="WmsCapabilities.ServiceExceptionReport"/>.
/// </summary>
public class ServiceExceptionReport : XmlObject
{
    /// <summary>
    /// The errors.
    /// </summary>
    public List<ServiceException> ServiceExceptions { get; }

    /// <summary>
    /// The WMS version of the report. It is '1.3.0' when the report does not say it.
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Creates a report without errors, for version 1.3.0.
    /// </summary>
    public ServiceExceptionReport()
    {
        ServiceExceptions = [];
        Version = "1.3.0";
    }

    /// <summary>
    /// Reads the root element of an error report.
    /// </summary>
    /// <remarks>
    /// The second argument is the XML namespace of the errors. In WMS 1.3.0 this is 'http://www.opengis.net/ogc'. Use an
    /// empty string for a report without a namespace.
    /// </remarks>
    public ServiceExceptionReport(XElement node, string ns) : this()
    {
        var att = node.Attribute(XName.Get("version"));
        if (att != null)
            Version = att.Value;

        foreach (var serviceException in node.Elements(XName.Get("ServiceException", ns)))
            ServiceExceptions.Add(new ServiceException(serviceException));
    }

    #region Overrides of XmlObject

    /// <summary>
    /// Not implemented.
    /// </summary>
    /// <exception cref="System.NotImplementedException">Always.</exception>
    public override void ReadXml(XmlReader reader)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Not implemented.
    /// </summary>
    /// <exception cref="System.NotImplementedException">Always.</exception>
    public override void WriteXml(XmlWriter writer)
    {
        throw new System.NotImplementedException();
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
