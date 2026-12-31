// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile.Wmts;

/// <summary>
/// The identifier of a coordinate system, split into its parts, for example the authority EPSG and the identifier 3857.
/// </summary>
public readonly struct CrsIdentifier : IEquatable<CrsIdentifier>
{
    /// <summary>
    /// Splits the text of an identifier into its parts. It understands the forms 'EPSG:3857', 'urn:ogc:def:crs:EPSG::3857' and
    /// 'urn:ogc:def:crs:EPSG:6.18.3:3857'. It does not check if the coordinate system exists.
    /// </summary>
    /// <remarks>
    /// It does not understand the form of a web address, such as 'http://www.opengis.net/def/crs/EPSG/0/3857', although it
    /// returns true for it. <see cref="Authority"/> is then 'http'.
    /// </remarks>
    /// <param name="urnOgcDefCRS">The text of the identifier.</param>
    /// <param name="crs">The parts of the identifier. Do not use it when the method returns false.</param>
    /// <returns>True if the text could be split and has an authority.</returns>
    public static bool TryParse(string urnOgcDefCRS, out CrsIdentifier crs)
    {
        var parts = urnOgcDefCRS.Split(':');
        crs = parts.Length switch
        {
            2 => new CrsIdentifier(parts[0], "", parts[1]),
            6 => new CrsIdentifier(parts[4], "", parts[5]),
            7 => new CrsIdentifier(parts[4], parts[5], parts[6]),
            _ => new CrsIdentifier(),
        };
        return !string.IsNullOrEmpty(crs.Authority);
    }

    /// <summary>
    /// Initializes this coordinate system identifier
    /// </summary>
    /// <param name="authority">The authority</param>
    /// <param name="version">The version</param>
    /// <param name="identifier">The identifier</param>
    internal CrsIdentifier(string authority, string version, string identifier)
    {
        Authority = authority;
        Version = version;
        Identifier = identifier;
    }

    /// <summary>
    /// The organization that defines the coordinate system, for example 'EPSG' or 'OGC'.
    /// </summary>
    public string Authority { get; }

    /// <summary>
    /// The code of the coordinate system within the authority, for example '3857' or 'CRS84'.
    /// </summary>
    public string Identifier { get; }

    /// <summary>
    /// The version of the definitions of the authority. It is empty when it is not given, as in most identifiers.
    /// </summary>
    public string Version { get; }

    /// <summary>
    /// Gets the identifier as text, always in the long form, for example 'urn:ogc:def:crs:EPSG::3857'.
    /// </summary>
    /// <returns>The identifier as text.</returns>
    public override string ToString()
    {
        return $"urn:ogc:def:crs:{Authority}:{Version}:{Identifier}";
    }

    /// <summary>
    /// Tells if another identifier has the same authority, version and identifier. An identifier with a version is not equal to
    /// one without, even if they mean the same coordinate system.
    /// </summary>
    /// <param name="other">The identifier to compare with.</param>
    /// <returns>True if all three are equal.</returns>
    public bool Equals(CrsIdentifier other)
    {
        if (Authority != other.Authority) return false;
        if (Version != other.Version) return false;
        if (Identifier != other.Identifier) return false;
        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is CrsIdentifier crsIdentifier && Equals(crsIdentifier);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Authority, Identifier, Version);
    }

    /// <summary>
    /// Tells if two identifiers have the same authority, version and identifier.
    /// </summary>
    /// <param name="left">The first identifier.</param>
    /// <param name="right">The second identifier.</param>
    /// <returns>True if they are equal.</returns>
    public static bool operator ==(CrsIdentifier left, CrsIdentifier right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Tells if two identifiers differ in authority, version or identifier.
    /// </summary>
    /// <param name="left">The first identifier.</param>
    /// <param name="right">The second identifier.</param>
    /// <returns>True if they are not equal.</returns>
    public static bool operator !=(CrsIdentifier left, CrsIdentifier right)
    {
        return !(left == right);
    }
}
