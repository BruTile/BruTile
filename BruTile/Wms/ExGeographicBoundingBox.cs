// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The area of a layer in degrees of longitude and latitude.
/// </summary>
/// <remarks>
/// A longitude is from -180 to 180 and a latitude is from -90 to 90.
/// </remarks>
public class ExGeographicBoundingBox : XmlObject
{
    /// <summary>
    /// Creates an empty object, to fill in yourself.
    /// </summary>
    public ExGeographicBoundingBox()
    { }

    /// <summary>
    /// Reads the element 'EX_GeographicBoundingBox' of a capabilities document.
    /// </summary>
    /// <exception cref="WmsParsingException">One of the four sides is missing.</exception>
    /// <exception cref="System.FormatException">A number can not be read.</exception>
    public ExGeographicBoundingBox(XElement node, string @namespace)
    {
        var element = node.Element(XName.Get("westBoundLongitude", @namespace))
            ?? throw WmsParsingException.ElementNotFound("westBoundLongitude");
        WestBoundLongitude = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);

        element = node.Element(XName.Get("eastBoundLongitude", @namespace));
        if (element == null)
            throw WmsParsingException.ElementNotFound("eastBoundLongitude");
        EastBoundLongitude = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);

        element = node.Element(XName.Get("northBoundLatitude", @namespace));
        if (element == null)
            throw WmsParsingException.ElementNotFound("northBoundLatitude");
        NorthBoundLatitude = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);

        element = node.Element(XName.Get("southBoundLatitude", @namespace));
        if (element == null)
            throw WmsParsingException.ElementNotFound("southBoundLatitude");
        SouthBoundLatitude = double.Parse(element.Value, NumberFormatInfo.InvariantInfo);
    }

    /// <summary>
    /// The longitude of the west side, in degrees.
    /// </summary>
    public double WestBoundLongitude { get; set; }

    /// <summary>
    /// The longitude of the east side, in degrees.
    /// </summary>
    public double EastBoundLongitude { get; set; }

    /// <summary>
    /// The latitude of the south side, in degrees.
    /// </summary>
    public double SouthBoundLatitude { get; set; }

    /// <summary>
    /// The latitude of the north side, in degrees.
    /// </summary>
    public double NorthBoundLatitude { get; set; }

    #region Overrides of XmlObject

    /// <summary>
    /// Sets the properties from XML.
    /// </summary>
    /// <remarks>
    /// This gives a wrong result: the longitude of the east side is put in <see cref="WestBoundLongitude"/>. The
    /// constructor does not have this problem.
    /// </remarks>
    /// <param name="reader">A reader that is at the element of this object.</param>
    public override void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();
        if (reader.IsEmptyElement)
        {
            reader.Read();
            return;
        }

        reader.Read();
        while (!reader.EOF)
        {
            if (reader.IsStartElement())
            {
                string tmpString;
                switch (reader.LocalName)
                {
                    case "westBoundLongitude":
                        tmpString = reader.ReadElementContentAsString();
                        WestBoundLongitude = double.Parse(tmpString, NumberFormatInfo.InvariantInfo);
                        break;
                    case "eastBoundLongitude":
                        tmpString = reader.ReadElementContentAsString();
                        WestBoundLongitude = double.Parse(tmpString, NumberFormatInfo.InvariantInfo);
                        break;
                    case "northBoundLatitude":
                        tmpString = reader.ReadElementContentAsString();
                        NorthBoundLatitude = double.Parse(tmpString, NumberFormatInfo.InvariantInfo);
                        break;
                    case "southBoundLatitude":
                        tmpString = reader.ReadElementContentAsString();
                        SouthBoundLatitude = double.Parse(tmpString, NumberFormatInfo.InvariantInfo);
                        break;
                    default:
                        reader.Skip();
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
        writer.WriteElementString("westBoundLongitude", Namespace,
                                  WestBoundLongitude.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteElementString("eastBoundLongitude", Namespace,
                                  EastBoundLongitude.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteElementString("northBoundLatitude", Namespace,
                                  NorthBoundLatitude.ToString(NumberFormatInfo.InvariantInfo));
        writer.WriteElementString("southBoundLatitude", Namespace,
                                  SouthBoundLatitude.ToString(NumberFormatInfo.InvariantInfo));
    }

    /// <inheritdoc />
    public override XElement ToXElement(string @namespace)
    {
        return new XElement(XName.Get("EX_GeographicBoundingBox", @namespace),
            new XElement(XName.Get("westBoundLongitude", @namespace), WestBoundLongitude),
            new XElement(XName.Get("eastBoundLongitude", @namespace), EastBoundLongitude),
            new XElement(XName.Get("northBoundLatitude", @namespace), NorthBoundLatitude),
            new XElement(XName.Get("southBoundLatitude", @namespace), SouthBoundLatitude)
            );
    }

    #endregion Overrides of XmlObject
}
