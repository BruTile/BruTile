// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Xml;

namespace BruTile.Wms;

/// <summary>
/// The versions of the WMS standard. A newer version has a higher value, so you can compare them with &lt; and &gt;.
/// </summary>
public enum WmsVersionEnum
{
    /// <summary>
    /// WMS 1.0.0.
    /// </summary>
    Version_1_0_0 = 0x010000,
    /// <summary>
    /// WMS 1.0.7.
    /// </summary>
    Version_1_0_7 = 0x010007,
    /// <summary>
    /// WMS 1.1.0.
    /// </summary>
    Version_1_1_0 = 0x010100,
    /// <summary>
    /// WMS 1.1.1.
    /// </summary>
    Version_1_1_1 = 0x010101,
    /// <summary>
    /// WMS 1.3.0.
    /// </summary>
    Version_1_3_0 = 0x010300
}

/// <summary>
/// The version of a WMS document.
/// </summary>
public class WmsVersion
{
    /// <summary>
    /// The name of the element that <see cref="WmsCapabilities.ToXElement"/> uses as root. Do not use it.
    /// </summary>
    /// <remarks>
    /// It is 'WMS_Capability' or 'WMT_MS_Capability', while the root elements of WMS documents are 'WMS_Capabilities' and
    /// 'WMT_MS_Capabilities'. It is null when this object was created from a text. This is a known shortcoming.
    /// </remarks>
    public readonly string WmsCapabilityNodeTag;

    /// <summary>
    /// The version as text, such as '1.3.0'. To know if a document is version 1.1.1, use this and not
    /// <see cref="Version"/>.
    /// </summary>
    public readonly string VersionString;
    /// <summary>
    /// The version as a value that you can compare.
    /// </summary>
    /// <remarks>
    /// For the text '1.1.1' this is <see cref="WmsVersionEnum.Version_1_1_0"/> and not
    /// <see cref="WmsVersionEnum.Version_1_1_1"/>. So this is also the value after reading a 1.1.1 capabilities document.
    /// This is a known shortcoming. Use <see cref="VersionString"/> to recognize 1.1.1.
    /// </remarks>
    public readonly WmsVersionEnum Version;

    /// <summary>
    /// Creates a version from its text.
    /// </summary>
    /// <param name="version">'1.0.0', '1.0.7', '1.1.0', '1.1.1' or '1.3.0'. Any other text gives 1.3.0, without an
    /// error.</param>
    public WmsVersion(string version)
    {
        VersionString = version;
        switch (version)
        {
            case "1.0.0":
                Version = WmsVersionEnum.Version_1_0_0;
                break;
            case "1.0.7":
                Version = WmsVersionEnum.Version_1_0_7;
                break;
            case "1.1.0":
                Version = WmsVersionEnum.Version_1_1_0;
                break;
            case "1.1.1":
                Version = WmsVersionEnum.Version_1_1_0;
                break;
            default:
                //case "1.3.0":
                Version = WmsVersionEnum.Version_1_3_0;
                VersionString = "1.3.0";
                break;
        }
    }

    /// <summary>
    /// Creates a version from its value.
    /// </summary>
    /// <param name="version">The version.</param>
    public WmsVersion(WmsVersionEnum version)
    {
        Version = version;
        VersionString = version switch
        {
            WmsVersionEnum.Version_1_0_0 => "1.0.0",
            WmsVersionEnum.Version_1_0_7 => "1.0.7",
            WmsVersionEnum.Version_1_1_0 => "1.1.0",
            WmsVersionEnum.Version_1_1_1 => "1.1.1",
            _ => "1.3.0",//case WmsVersionEnum.Version_1_3_0:
        };
        WmsCapabilityNodeTag = version < WmsVersionEnum.Version_1_3_0
                                   ? "WMT_MS_Capability"
                                   : "WMS_Capability";
    }

    /// <summary>
    /// The namespace that BruTile uses when it writes a document: an empty string before 1.3.0, and
    /// <see cref="WmsNamespaces.Wms"/> for 1.3.0.
    /// </summary>
    /// <remarks>
    /// This is not the namespace of WMS 1.3.0 documents. That is <see cref="XmlObject.WmsNamespaceUri"/>.
    /// </remarks>
    public string Namespace => Version < WmsVersionEnum.Version_1_3_0 ? string.Empty : WmsNamespaces.Wms;

    /// <summary>
    /// Writes the document type of a capabilities document. It writes nothing for 1.3.0, which has none.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    public void WriteCapabilitiesDocType(XmlWriter writer)
    {
        if (Version >= WmsVersionEnum.Version_1_3_0)
            return;

        writer.WriteDocType("WMT_MS_Capability", null, System(Version, "capabilities"), null);
    }

    /// <summary>
    /// Writes the document type of an error report. It only writes something for 1.1.0 and 1.1.1.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    public void WriteServiceExceptionReportDocType(XmlWriter writer)
    {
        if (Version > WmsVersionEnum.Version_1_0_7 && Version < WmsVersionEnum.Version_1_3_0)
        {
            writer.WriteDocType("ServiceExceptionReport", null, System(Version, "exception"), null);
        }
    }

    /// <summary>
    /// Gives the address of the DTD of a document of this version.
    /// </summary>
    /// <remarks>
    /// Only the address for 1.1.1 is right, which is a known shortcoming. See <see cref="WmsNamespaces.WmsSchemaUrl"/>.
    /// </remarks>
    /// <param name="name">The name of the document, such as 'capabilities' or 'exception'.</param>
    /// <returns>The address.</returns>
    public string SchemaUri(string name)
    {
        return System(Version, name);
    }

    internal static string System(WmsVersionEnum version, string name)
    {
        const string urlFormat = "http://schemas.opengis.net/wms/{0}.{1}.{2}/{3}_{0}_{1}_{2}.dtd";
        var versionBytes = BitConverter.GetBytes((int)version);

        if (!BitConverter.IsLittleEndian) Array.Reverse(versionBytes);
        return string.Format(urlFormat, versionBytes[0], versionBytes[1], versionBytes[2], name);
    }

    internal void WriteStartRootElement(XmlWriter writer, string updateSequence)
    {
        writer.WriteAttributeString("version", VersionString);
        if (updateSequence != null)
            writer.WriteAttributeString("updateSequence", updateSequence);

        if (Version >= WmsVersionEnum.Version_1_3_0)
        {
            writer.WriteAttributeString("xmlns", "xlink", string.Empty, WmsNamespaces.Xlink);
            writer.WriteAttributeString("xmlns", "xsi", string.Empty, WmsNamespaces.Xsi);
            writer.WriteAttributeString("xsi", "schemaLocation", string.Empty, $"{WmsNamespaces.Wms}");
            writer.WriteStartElement("WMS_Capabilities", WmsNamespaces.Wms, WmsNamespaces.WmsSchemaUrl(Version, "capabilities"));
        }
        else
        {
            writer.WriteStartElement("WMT_MS_Capabilities");
        }
    }
}
