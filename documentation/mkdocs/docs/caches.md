# Caches

A cache keeps tiles, so that your application does not request the same tile again. By default BruTile does not cache: each call of `HttpTileSource.GetTileAsync` sends a request.

## Which one to use

| You want to | Use |
| ----------- | --- |
| Keep the tiles of a web service on disk | `FileCache`, passed to the tile source |
| Read a folder with tiles, without a network | `FileTileSource` |
| Keep tiles in memory | `MemoryCache<T>`, which you call yourself |
| Store tiles somewhere else, like a database | Your own `IPersistentCache<byte[]>`, passed to the tile source |
| Not cache | Nothing. `HttpTileSource` then has a `NullCache`, which stores nothing |

`FileCache`, `MemoryCache<T>` and `NullCache` are in the namespace `BruTile.Cache`, and `FileTileSource` is in `BruTile.FileSystem`.

Do not call `Remove` on the default `NullCache`. It throws a `NotImplementedException`.

## Keep tiles on disk

Pass a `FileCache` to the `persistentCache` argument:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/CacheSample.cs:file-cache"
```

`KnownTileSources.Create` has the same argument:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/CacheSample.cs:known-tile-source"
```

For a tile source that BruTile creates from a capabilities document, such as WMTS, set the property `HttpTileSource.PersistentCache` afterwards.

`GetTileAsync` then works like this:

1. It looks in the cache. When the tile is there, it returns that and sends no request.
2. Otherwise it requests the tile from the service.
3. It adds the tile to the cache and returns it. When the request fails it throws, and nothing is stored.

### Use one folder per tile source

A cache knows a tile only by its column, row and zoom level. It does not know which service or style the tile came from. Two different maps in one folder give a mix of both, so give each its own folder.

### What FileCache does and does not do

- **Files:** a tile is stored as `{directory}/{level}/{column}/{row}.{format}`. `GetFileName` gives the path. The folder is created when it does not exist.
- **Expiry:** without the `cacheExpireTime` argument tiles never expire. With it, a tile that was stored longer ago is not returned anymore. `HttpTileSource` then requests it again and replaces the file.
- **HTTP headers:** the expiry time of the service, such as in `Cache-Control`, is not used. Read in the terms of the service how long you may or must keep tiles.
- **Size:** there is no limit, and expired files are not deleted. The folder only grows. If that is a problem, delete the files yourself, because `Remove` does not delete a tile that has expired.
- **Existing tiles:** `Add` does not replace a tile that is in the cache and has not expired. Call `Remove` first.
- **Threads:** you can use one `FileCache` from several threads. The lock belongs to the object, so it does not protect against a second `FileCache` or another process that uses the same folder.
- **Same tile twice at the same time:** when two calls ask for a tile that is not in the cache yet, both can send a request.

## Read a folder with tiles

`FileTileSource` is a tile source that reads the files that a `FileCache` wrote, or any folder with the same layout. It never uses the network:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/CacheSample.cs:file-tile-source"
```

- The schema must be the one that the files were stored with, with the same [row direction](tile-schemas.md#the-direction-of-the-rows).
- The folder is created when it does not exist. So a wrong path gives no error, only a tile source without tiles.
- It also has a `cacheExpireTime` argument. Leave it out, unless you want old tiles to disappear.

For a lot of tiles in one file, see [MBTiles](mbtiles.md).

## Keep tiles in memory

`MemoryCache<T>` is separate from the tile source. It is not an `IPersistentCache<T>`, so you can not pass it to `HttpTileSource`. You look in it before you ask the tile source, and add the tile afterwards:

```c#
--8<-- "Samples/BruTile.Samples.Concepts/CacheSample.cs:memory-cache"
```

`T` can be any type. A map that draws tiles can store decoded images, instead of the `byte[]` of the file.

- **Size:** when there are more than `maxTiles`, the least recently used tiles are removed until `minTiles` are left. The limits count tiles, not bytes. The defaults are `minTiles` 50 and `maxTiles` 100.
- **Tiles to keep:** pass `keepTileInMemory` to protect tiles, for example those in view. When many tiles are protected, the cache can stay larger than `minTiles`, or even `maxTiles`.
- **Dispose:** a tile is disposed, when it is an `IDisposable`, if you call `Remove` or if the size limit removes it. So do not use a tile anymore after that. `Clear`, `Dispose` and an `Add` that replaces a tile do not dispose the tiles. Dispose them yourself.
- **Expiry:** tiles do not expire.
- **Threads:** you can call `Add`, `Find`, `Remove` and `Clear` from several threads.

## Write your own cache

Implement `IPersistentCache<byte[]>`. It has three methods, which come from `ITileCache<T>`:

- `Find` returns the tile, or null when the cache does not have it.
- `Add` stores a tile. It should not throw when the tile is already there.
- `Remove` removes a tile. It should not throw when the tile is not there.

`HttpTileSource` calls `Find` and `Add`, and never `Remove`. It does not catch exceptions of the cache. When `Add` throws, for example because the disk is full, `GetTileAsync` throws too. It has no lock around these calls, so make your cache safe for several threads when you fetch several tiles at the same time.

The code on this page is taken from the sample [BruTile.Samples.Concepts](https://github.com/BruTile/BruTile/blob/main/Samples/BruTile.Samples.Concepts/CacheSample.cs) when the documentation is built.
