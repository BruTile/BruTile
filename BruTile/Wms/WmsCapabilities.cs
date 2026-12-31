// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The capabilities document of a WMS, the XML document in which the service describes itself: its layers, the
/// coordinate systems and image formats that it supports, and the addresses for its requests.
/// </summary>
/// <remarks>
/// Do not use <c>new WmsCapabilities(address)</c>: it downloads nothing. Use
/// <see cref="CreateAsync(string, ICredentials)"/>, or the constructor with a <see cref="Stream"/> or an
/// <see cref="XDocument"/> when you already have the document:
/// <code>
/// var capabilities = await WmsCapabilities.CreateAsync("https://example.com/wms");
/// var rootLayer = capabilities.Capability.Layer;
/// var getMap = capabilities.Capability.Request.GetMap;
/// var getMapUrl = getMap.DCPType[0].Http.Get.OnlineResource.Href;
/// </code>
/// <para>
/// The last line throws an exception when the document has no GetMap request, or no HTTP address for it.
/// </para>
/// <para>
/// BruTile reads the elements of WMS 1.3.0. Of the elements that only older versions have, only SRS is read.
/// LatLonBoundingBox, ScaleHint and Extent are not.
/// </para>
/// <para>
/// This class only describes the service. To request tiles from a WMS, use <see cref="BruTile.Wmsc.WmscUrlBuilder"/>.
/// For a WMS-C service, <see cref="BruTile.Wmsc.WmscCapabilitiesParser"/> creates the tile sources.
/// </para>
/// </remarks>
public class WmsCapabilities
{
    private Service _serviceField;
    private Capability _capabilityField;
    /// <summary>
    /// A text or number that the service changes when its capabilities change, or null when the document has none.
    /// </summary>
    public string UpdateSequence { get; set; }
    /// <summary>
    /// The errors that the service gave instead of its capabilities, or null when there was no error report.
    /// </summary>
    /// <remarks>
    /// When this is not null, <see cref="Service"/> and <see cref="Capability"/> are empty. Only a report without an XML
    /// namespace is recognized. The namespace that WMS 1.3.0 uses for reports, 'http://www.opengis.net/ogc', gives a
    /// <see cref="WmsParsingException"/>. This is a known shortcoming. Catch that exception for such a report. The
    /// message of the service is then lost, unless you download the document yourself and read it with
    /// <see cref="BruTile.Wms.ServiceExceptionReport"/>.
    /// </remarks>
    public ServiceExceptionReport ServiceExceptionReport { get; }
    /// <summary>
    /// The WMS version of the document. This is the version that the service chose, which can differ from the version in
    /// the request.
    /// </summary>
    /// <remarks>
    /// For a 1.1.1 document <c>Version.Version</c> is <see cref="WmsVersionEnum.Version_1_1_0"/>, which is a known
    /// shortcoming. Use <c>Version.VersionString</c>. For an error report it is always 1.3.0. The version of the report
    /// is in <see cref="ServiceExceptionReport"/>.
    /// </remarks>
    public WmsVersion Version { get; set; }

    /// <summary>
    /// Creates an empty object for WMS 1.3.0.
    /// </summary>
    public WmsCapabilities()
        : this(WmsVersionEnum.Version_1_3_0)
    { }

    /// <summary>
    /// Downloads and reads the capabilities document of a WMS.
    /// </summary>
    /// <remarks>
    /// Use <see cref="CreateAsync(string, ICredentials)"/> instead. This constructor blocks the thread until the download
    /// is ready, and an error in the download is inside an <see cref="AggregateException"/>. For a wrong address it
    /// throws the same exceptions as <c>CreateAsync</c>.
    /// <para>
    /// It is only used when you also pass <paramref name="credentials"/>, which can be null. With only an address, C#
    /// chooses <see cref="WmsCapabilities(string)"/>, which downloads nothing.
    /// </para>
    /// </remarks>
    /// <param name="url">The address of the service, or of its capabilities document.</param>
    /// <param name="credentials">The credentials for a service that asks for them, or null. They are ignored on a
    /// platform that does not support them, such as Blazor.</param>
    [Obsolete("Use WmsCapabilities.CreateAsync")]
    public WmsCapabilities(string url, ICredentials? credentials = null)
        : this(new Uri(url), credentials)
    { }

    /// <summary>
    /// Downloads and reads the capabilities document of a WMS.
    /// </summary>
    /// <remarks>
    /// <paramref name="url"/> can be the address of the service itself. When SERVICE, VERSION or REQUEST is missing in
    /// the query, BruTile adds 'SERVICE=WMS', 'VERSION=1.3.0' and 'REQUEST=GetCapabilities'. To ask for another version,
    /// put it in the address, for example 'VERSION=1.1.1'. Other parameters are kept. When BruTile adds something, user
    /// information and a fragment ('#') in the address are dropped.
    /// <para>
    /// The service has 30 seconds to start its answer. Reading the rest of the document has no time limit. The request
    /// has no User-Agent header. When you need other headers, download the document yourself and use
    /// <see cref="WmsCapabilities(Stream)"/>.
    /// </para>
    /// <para>
    /// When the service answers with an error report without an XML namespace, there is no exception and
    /// <see cref="ServiceExceptionReport"/> has the errors. So check that property first.
    /// </para>
    /// <para>
    /// A value in the document that is not right can also give a <see cref="FormatException"/>, an
    /// <see cref="OverflowException"/>, a <see cref="WmsPropertyException"/>, an <see cref="ArgumentException"/> or a
    /// plain <see cref="System.Exception"/>. To be safe catch <see cref="System.Exception"/>.
    /// </para>
    /// </remarks>
    /// <param name="url">The address of the service, or of its capabilities document. It must be a complete address, with
    /// 'http' or 'https'.</param>
    /// <param name="credentials">The credentials for a service that asks for them, or null. They are ignored on a
    /// platform that does not support them, such as Blazor.</param>
    /// <returns>The capabilities of the service.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="url"/> is null.</exception>
    /// <exception cref="UriFormatException"><paramref name="url"/> is not a complete address.</exception>
    /// <exception cref="ArgumentException">The query has another service or request than 'WMS' and 'GetCapabilities', or
    /// a version that BruTile does not know. Or the address has no host.</exception>
    /// <exception cref="IndexOutOfRangeException">SERVICE, VERSION or REQUEST has no '=' in the query, as in '?service'.
    /// This is a known shortcoming.</exception>
    /// <exception cref="HttpRequestException">The download fails, or the service answers with an HTTP error.</exception>
    /// <exception cref="System.Threading.Tasks.TaskCanceledException">The service did not start its answer within 30
    /// seconds.</exception>
    /// <exception cref="XmlException">The answer is not XML.</exception>
    /// <exception cref="WmsParsingException">The answer is not a WMS capabilities document, or a required element or
    /// attribute is missing.</exception>
    public static async Task<WmsCapabilities> CreateAsync(string url, ICredentials? credentials = null)
    {
        return await CreateAsync(new Uri(url), credentials);
    }

    /// <summary>
    /// Downloads and reads the capabilities document of a WMS.
    /// </summary>
    /// <remarks>
    /// <paramref name="uri"/> can be the address of the service itself. When SERVICE, VERSION or REQUEST is missing in
    /// the query, BruTile adds 'SERVICE=WMS', 'VERSION=1.3.0' and 'REQUEST=GetCapabilities'. To ask for another version,
    /// put it in the address, for example 'VERSION=1.1.1'. Other parameters are kept. When BruTile adds something, user
    /// information and a fragment ('#') in the address are dropped.
    /// <para>
    /// The service has 30 seconds to start its answer. Reading the rest of the document has no time limit. The request
    /// has no User-Agent header. When you need other headers, download the document yourself and use
    /// <see cref="WmsCapabilities(Stream)"/>.
    /// </para>
    /// <para>
    /// When the service answers with an error report without an XML namespace, there is no exception and
    /// <see cref="ServiceExceptionReport"/> has the errors. So check that property first.
    /// </para>
    /// <para>
    /// A value in the document that is not right can also give a <see cref="FormatException"/>, an
    /// <see cref="OverflowException"/>, a <see cref="WmsPropertyException"/>, an <see cref="ArgumentException"/> or a
    /// plain <see cref="System.Exception"/>. To be safe catch <see cref="System.Exception"/>.
    /// </para>
    /// </remarks>
    /// <param name="uri">The address of the service, or of its capabilities document.</param>
    /// <param name="credentials">The credentials for a service that asks for them, or null. They are ignored on a
    /// platform that does not support them, such as Blazor.</param>
    /// <returns>The capabilities of the service.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is null.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="uri"/> is a relative address.</exception>
    /// <exception cref="ArgumentException">The query has another service or request than 'WMS' and 'GetCapabilities', or
    /// a version that BruTile does not know. Or the address has no host.</exception>
    /// <exception cref="IndexOutOfRangeException">SERVICE, VERSION or REQUEST has no '=' in the query, as in '?service'.
    /// This is a known shortcoming.</exception>
    /// <exception cref="HttpRequestException">The download fails, or the service answers with an HTTP error.</exception>
    /// <exception cref="System.Threading.Tasks.TaskCanceledException">The service did not start its answer within 30
    /// seconds.</exception>
    /// <exception cref="XmlException">The answer is not XML.</exception>
    /// <exception cref="WmsParsingException">The answer is not a WMS capabilities document, or a required element or
    /// attribute is missing.</exception>
    public static async Task<WmsCapabilities> CreateAsync(Uri uri, ICredentials? credentials = null)
    {
        var document = await ToXDocumentAsync(CompleteGetCapabilitiesRequest(uri), credentials);
        return new WmsCapabilities(document);
    }

    /// <summary>
    /// Downloads and reads the capabilities document of a WMS.
    /// </summary>
    /// <remarks>
    /// Use <see cref="CreateAsync(Uri, ICredentials)"/> instead. This constructor blocks the thread until the download is
    /// ready, and an error in the download is inside an <see cref="AggregateException"/>. For a wrong address it throws
    /// the same exceptions as <c>CreateAsync</c>.
    /// </remarks>
    /// <param name="uri">The address of the service, or of its capabilities document.</param>
    /// <param name="credentials">The credentials for a service that asks for them, or null. They are ignored on a
    /// platform that does not support them, such as Blazor.</param>
    [Obsolete("Use WmsCapabilities.CreateAsync")]
    public WmsCapabilities(Uri uri, ICredentials? credentials = null)
        : this(ToXDocumentAsync(CompleteGetCapabilitiesRequest(uri), credentials).Result)
    { }

    /// <summary>
    /// Creates an empty object for a WMS version. It downloads nothing.
    /// </summary>
    /// <remarks>
    /// C# also chooses this constructor for an address, as in <c>new WmsCapabilities("https://example.com/wms")</c>. You
    /// then get an empty object without an error. Use <see cref="CreateAsync(string, ICredentials)"/> for an address.
    /// </remarks>
    /// <param name="version">The version, such as '1.1.1'. A text that <see cref="WmsVersion(string)"/> does not know
    /// gives 1.3.0.</param>
    public WmsCapabilities(string version)
    {
        Version = new WmsVersion(version);
    }

    /// <summary>
    /// Creates an empty object for a WMS version.
    /// </summary>
    /// <param name="version">The version.</param>
    public WmsCapabilities(WmsVersionEnum version)
    {
        Version = new WmsVersion(version);
    }

    /// <summary>
    /// Reads a capabilities document from a stream, for example a file or a document that you downloaded yourself.
    /// </summary>
    /// <remarks>
    /// When the document is an error report without an XML namespace, there is no exception and
    /// <see cref="ServiceExceptionReport"/> has the errors.
    /// <para>
    /// A value in the document that is not right can also give a <see cref="FormatException"/>, an
    /// <see cref="OverflowException"/>, a <see cref="WmsPropertyException"/>, an <see cref="ArgumentException"/> or a
    /// plain <see cref="System.Exception"/>. To be safe catch <see cref="System.Exception"/>.
    /// </para>
    /// </remarks>
    /// <param name="stream">The stream with the XML. It is not closed.</param>
    /// <exception cref="XmlException">The content is not XML.</exception>
    /// <exception cref="WmsParsingException">The document is not a WMS capabilities document, or a required element or
    /// attribute is missing.</exception>
    public WmsCapabilities(Stream stream)
        : this(XDocument.Load(stream))
    { }

    /// <summary>
    /// Reads a capabilities document.
    /// </summary>
    /// <remarks>
    /// When the document is an error report without an XML namespace, there is no exception and
    /// <see cref="ServiceExceptionReport"/> has the errors.
    /// <para>
    /// This also changes <see cref="XmlObject.Namespace"/>.
    /// </para>
    /// <para>
    /// A value in the document that is not right can also give a <see cref="FormatException"/>, an
    /// <see cref="OverflowException"/>, a <see cref="WmsPropertyException"/>, an <see cref="ArgumentException"/> or a
    /// plain <see cref="System.Exception"/>. To be safe catch <see cref="System.Exception"/>.
    /// </para>
    /// </remarks>
    /// <param name="doc">The capabilities document.</param>
    /// <exception cref="WmsParsingException">The document is not a WMS capabilities document, or a required element or
    /// attribute is missing.</exception>
    public WmsCapabilities(XDocument doc)
        : this()
    {
        if (doc.Root != null && doc.Root.Name == "ServiceExceptionReport")
        {
            ServiceExceptionReport = new ServiceExceptionReport(doc.Root, string.Empty);
            return;
        }

        var node = doc.Element(XName.Get("WMT_MS_Capabilities")) ?? doc.Element(XName.Get("WMS_Capabilities"));
        if (node == null)
        {
            // Try load root node with xmlns="http://www.opengis.net/wms"
            node = doc.Element(XName.Get("WMS_Capabilities", "http://www.opengis.net/wms"));
            if (node == null)
            {
                throw WmsParsingException.ElementNotFound("WMS_Capabilities or WMT_MS_Capabilities");
            }
        }

        var att = node.Attribute(XName.Get("version")) ?? throw WmsParsingException.AttributeNotFound("version");
        Version = new WmsVersion(att.Value);

        var @namespace = Version.Version == WmsVersionEnum.Version_1_3_0
            ? "http://www.opengis.net/wms"
            : string.Empty;
        XmlObject.Namespace = @namespace;

        UpdateSequence = node.Attribute("updateSequence")?.Value;

        var element = node.Element(XName.Get("Service", @namespace));
        if (element == null)
        {
            XmlObject.Namespace = @namespace = string.Empty;
            element = node.Element(XName.Get("Service", @namespace));
        }

        if (element == null)
            throw WmsParsingException.ElementNotFound("Service");

        Service = new Service(element, @namespace);

        element = node.Element(XName.Get("Capability", @namespace));

        if (element == null)
            throw WmsParsingException.ElementNotFound("Capability");

        Capability = new Capability(element, @namespace);
    }

    /// <summary>
    /// Information about the service as a whole, such as its title and the largest image that it gives. Never null.
    /// </summary>
    public Service Service
    {
        get => _serviceField ??= new Service();
        set => _serviceField = value;
    }

    /// <summary>
    /// What the service can do: its requests and its layers. Never null.
    /// </summary>
    public Capability Capability
    {
        get => _capabilityField ??= new Capability();
        set => _capabilityField = value;
    }

    #region Overrides of XmlObject

    /// <summary>
    /// Reads a capabilities document from a stream.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an <see cref="XmlException"/> for every document. Use
    /// <see cref="WmsCapabilities(Stream)"/> instead.
    /// </remarks>
    /// <param name="stream">The stream with the XML.</param>
    /// <returns>The capabilities, or null when the root element is empty.</returns>
    public static WmsCapabilities Parse(Stream stream)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore };

        using var reader = XmlReader.Create(stream, settings);
        reader.MoveToContent();

        var version = reader.GetAttribute("version");
        var wms = new WmsCapabilities(version)
        {
            UpdateSequence = reader.GetAttribute("updateSequence")
        };

        if (reader.IsEmptyElement)
        {
            reader.Read();
            return null;
        }

        reader.ReadStartElement(wms.Version.Version >= WmsVersionEnum.Version_1_3_0
            ? "WMS_Capabilities"
            : "WMT_MS_Capabilities");

        reader.MoveToContent();
        wms.Service.ReadXml(reader.ReadSubtree());
        reader.ReadEndElement();

        reader.MoveToContent();
        wms.Capability.ReadXml(reader.ReadSubtree());
        reader.ReadEndElement();

        reader.ReadEndElement();
        return wms;
    }

    /// <summary>
    /// Gives the capabilities as the text of an XML document.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an exception for every document.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Always.</exception>
    public string ToXml()
    {
        var sb = new StringBuilder();
        using (var s = new StringWriter(sb))
        {
            Save(s);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Writes the capabilities as an XML document to a stream, and closes the stream.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an exception for every document.
    /// </remarks>
    /// <param name="stream">The stream to write to.</param>
    /// <exception cref="InvalidOperationException">Always.</exception>
    public void Save(Stream stream)
    {
        using var sw = new StreamWriter(stream);
        Save(sw);
    }

    /// <summary>
    /// Writes the capabilities as an XML document.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an exception for every document.
    /// </remarks>
    /// <param name="streamWriter">The writer to write to.</param>
    /// <exception cref="InvalidOperationException">Always.</exception>
    public void Save(TextWriter streamWriter)
    {
        using var xmlWriter = XmlWriter.Create(streamWriter);
        xmlWriter.WriteStartDocument();

        Version.WriteCapabilitiesDocType(xmlWriter);
        Version.WriteStartRootElement(xmlWriter, UpdateSequence);

        XmlObject.WriteXmlItem("Service", Version.Namespace, xmlWriter, Service);
        XmlObject.WriteXmlItem("Capability", Version.Namespace, xmlWriter, Capability);

        xmlWriter.WriteEndElement();

        xmlWriter.WriteEndDocument();
    }

    /// <summary>
    /// Creates the root element of the capabilities document.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an exception for every document.
    /// </remarks>
    /// <param name="namespace">The XML namespace of the elements.</param>
    /// <returns>The root element.</returns>
    public XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get(Version.WmsCapabilityNodeTag, @namespace),
            Service.ToXElement(@namespace), Capability.ToXElement(@namespace));
    }

    /// <summary>
    /// Creates the capabilities document.
    /// </summary>
    /// <remarks>
    /// This does not work at the moment. It throws an exception for every document.
    /// </remarks>
    /// <returns>The document.</returns>
    public XDocument ToXDocument()
    {
        var declaration = new XDeclaration("1.0", "UTF-8", "no");
        if (Version.Version < WmsVersionEnum.Version_1_3_0)
        {
            return new XDocument(declaration,
                new XDocumentType("WMS_MT_Capabilities", string.Empty,
                    WmsVersion.System(Version.Version, "capabilities"), string.Empty),
                ToXElement(string.Empty)
            );
        }

        return new XDocument(declaration, ToXElement(WmsNamespaces.Wms));
    }

    #endregion Overrides of XmlObject

    private static async Task<XDocument> ToXDocumentAsync(Uri uri, ICredentials? credentials)
    {
        await using var stream = await GetRemoteXmlStreamAsync(uri, credentials);
        using var sr = new StreamReader(stream);
        var ret = XDocument.Load(sr);
        return ret;

    }

    private static async Task<Stream> GetRemoteXmlStreamAsync(Uri uri, ICredentials? credentials)
    {
        using var httpClientHandler = new HttpClientHandler();
        try
        {
            // Blazor does not support this,
            if (credentials != null)
                httpClientHandler.Credentials = credentials;
        }
        catch (PlatformNotSupportedException)
        {
        }

        using var httpClient = new HttpClient(httpClientHandler)
        {
            Timeout = TimeSpan.FromMilliseconds(30000)
        };
        return await httpClient.GetStreamAsync(uri).ConfigureAwait(false);
    }

    #region validation and completion of request url

    internal static Uri CompleteGetCapabilitiesRequest(Uri serverUrl)
    {
        ArgumentNullException.ThrowIfNull(serverUrl);

        if (string.IsNullOrWhiteSpace(serverUrl.Scheme))
            throw new ArgumentException("The url provides no schema");

        if (string.IsNullOrWhiteSpace(serverUrl.Authority))
            throw new ArgumentException("The url provides no hostname or ip-address");

        // Check which parameters are supplied and if the parameters are correct
        var parameters = new HashSet<string>();
        if (!ValidateGetCapabilitiesRequest(serverUrl.Query, parameters))
        {
            // There are parameters missing, we need to add them!
            var qry = new StringBuilder(serverUrl.Query);

            // Determine the insert position
            var pos = serverUrl.Query.IndexOf("?", StringComparison.OrdinalIgnoreCase) + 1;

            // Add missing quotation mark
            if (pos == 0)
            {
                qry.Append('?');
                pos = qry.Length;
            }

            // Ensure REQUEST=GetCapabilities&
            if (!parameters.Contains("REQUEST"))
                qry.Insert(pos, "REQUEST=GetCapabilities&");

            // Ensure VERSION=x.x.x&
            // According to http://cite.opengeospatial.org/pub/cite/files/edu/wms/text/operations.html#id6
            // this value is mandatory, too. If not specified, we take the most recent.
            if (!parameters.Contains("VERSION"))
                qry.Insert(pos, "VERSION=1.3.0&");

            // Ensure SERVICE=WMS
            if (!parameters.Contains("SERVICE"))
                qry.Insert(pos, "SERVICE=WMS&");

            // Write modified server URL
            var serverUrlBuilder = new UriBuilder(serverUrl.Scheme, serverUrl.Host, serverUrl.Port, serverUrl.AbsolutePath)
            {
                Query = qry.ToString()[1..]
            };
            serverUrl = serverUrlBuilder.Uri;
        }

        return serverUrl;
    }

    /// <summary>
    /// Method to check a GetCapabilities request URL for completeness and validity
    /// </summary>
    /// <param name="query">The query part of the request URL</param>
    /// <param name="parameters">
    /// An optional set that stores the supplied parameters. 
    /// All encountered parameters are added to the set.
    /// This set can be used to later supply missing values
    /// </param>
    /// <returns><value>true</value>If the request string contains all mandatory parameters</returns>
    /// <exception cref="ArgumentException">Thrown if supplied</exception>
    internal static bool ValidateGetCapabilitiesRequest(string query, HashSet<string>? parameters = null)
    {
        var flag = 0;

        var positionOfQuestionMark = query.IndexOf('?');
        if (positionOfQuestionMark > -1)
        {
            foreach (var parameter in query[(positionOfQuestionMark + 1)..].Split('&'))
            {
                var kvp = parameter.ToUpperInvariant().Split('=');
                parameters?.Add(kvp[0]);
                switch (kvp[0])
                {
                    case "SERVICE":
                        if (kvp[1] != "WMS")
                            throw new ArgumentException(
                                $"Wrong service name ('{parameter[(kvp[0].Length + 1)..]}')",
                                nameof(query));
                        flag |= 1;
                        break;
                    case "VERSION":
                        switch (kvp[1])
                        {
                            case "1.0.0":
                            case "1.0.7":
                            case "1.1.0":
                            case "1.1.1":
                            case "1.3":
                            case "1.3.0":
                                flag |= 2;
                                continue;
                        }

                        throw new ArgumentException(
                            $"Invalid version for WMS ('{parameter[(kvp[0].Length + 1)..]}')",
                            nameof(query));
                    case "REQUEST":
                        if (kvp[1] != "GETCAPABILITIES")
                            throw new ArgumentException(
                                $"Wrong operation name for GetCapabilities ('{parameter[(kvp[0].Length + 1)..]}')",
                                nameof(query));
                        flag |= 4;
                        break;
                }
            }
        }

        return flag == 7;
    }
    #endregion
}
