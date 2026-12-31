// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile.Web;

/// <summary>
/// Creates the URL of a tile. Implement it when the URL of your tile service can not be written as a text with tags such as
/// {z}, {x} and {y}, and pass it to <see cref="HttpTileSource"/>. For a URL with tags use
/// <see cref="BasicUrlBuilder"/>.
/// </summary>
public interface IUrlBuilder
{
    /// <summary>
    /// Creates the URL from which to get a tile. It does not send a request.
    /// </summary>
    /// <param name="info">The tile.</param>
    /// <returns>The URL of the tile.</returns>
    Uri GetUrl(TileInfo info);
}

/// <summary>
/// The old name of <see cref="IUrlBuilder"/>. Use that instead.
/// </summary>
[Obsolete("Use IUrlBuilder instead.")]
public interface IRequest : IUrlBuilder
{ }
