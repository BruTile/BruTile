// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile;

/// <summary>
/// The attribution of map data: the text that a data owner wants you to show on or near the map, with an optional link.
/// </summary>
/// <remarks>
/// <c>new Attribution()</c> without arguments and <c>default</c> give an attribution in which <c>Text</c> and <c>Url</c>
/// are null, not empty. This is also what a tile source has when no attribution was passed to it, so check with
/// <see cref="string.IsNullOrEmpty"/>.
/// </remarks>
/// <param name="Text">The text to show, for example '© OpenStreetMap contributors'.</param>
/// <param name="Url">The address of a web page to link the text to. It is empty when there is none.</param>
public record struct Attribution(string Text = "", string Url = "")
{ }
