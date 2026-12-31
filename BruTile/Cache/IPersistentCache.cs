// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Cache;

/// <summary>
/// A cache that keeps its tiles when the application stops, for example on disk. Pass one to
/// <see cref="BruTile.Web.HttpTileSource"/> to request each tile only once. BruTile has <see cref="FileCache"/>. Implement
/// this interface to store tiles in another place, such as a database.
/// </summary>
/// <remarks>
/// It has no members of its own. It is there so that a method can ask for a cache of this kind, and not get a
/// <see cref="MemoryCache{T}"/>.
/// </remarks>
/// <typeparam name="T">The type of a stored tile. The tile sources of BruTile use a byte array.</typeparam>
public interface IPersistentCache<T> : ITileCache<T>
{ }
