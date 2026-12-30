# User-Agent

BruTile does not fetch a tile over HTTP unless the request has a `User-Agent` header that you set. This page explains how to set it, and why BruTile insists on it.

## What happens without one

`HttpTileSource.GetTileAsync` throws before it sends anything:

```console
System.Exception: Set a User-Agent header that is specific to your application or to this tile service.
```

It throws when neither the `HttpClient` nor the request has a `User-Agent`. BruTile checks before the request is sent, so a header that is added later, in an `HttpMessageHandler`, does not count.

If tiles do not arrive and you see no error, check that your code, or the library between your code and BruTile, does not discard this exception.

## How to set it

Set it once on the `HttpClient` that you pass to `GetTileAsync`:

```c#
using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.2 (https://example.com/contact)");

var tile = await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
```

Or set it per tile source, with the `configureHttpRequestMessage` argument. Use this when one `HttpClient` serves several tile services, or when a service needs other headers too, like `Referer`:

```c#
var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
    "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
    name: "OSM",
    configureHttpRequestMessage: request =>
        request.Headers.TryAddWithoutValidation("User-Agent", "MyApp/1.2 (https://example.com/contact)"));
```

`KnownTileSources.Create` has the same `configureHttpRequestMessage` argument.

## What to put in it

Use a value that identifies your application, and keep it the same across requests:

- The name of your application, not of BruTile or of another library.
- A version number, if you like. It may change with each release.
- A way to reach you, like a URL or an email address, if you like.

Do not copy the User-Agent of a browser or of another application.

## Why BruTile requires it

A tile service needs to tell its users apart. When one application misuses the service, for instance by downloading tiles in bulk, the service blocks the User-Agent of that application. If many applications share one User-Agent, they are all blocked together.

That is what happened to BruTile. BruTile used to send a default User-Agent, `BruTile Tile Library`, when the application did not set one. In March 2021 OpenStreetMap started to answer requests with that value with `403 Forbidden`, and every application that relied on the default lost its map ([issue 144](https://github.com/BruTile/BruTile/issues/144)). A new default only moved the problem: in 2023 the same happened to the default that Mapsui used ([Mapsui issue 2172](https://github.com/Mapsui/Mapsui/issues/2172)).

So since version 6.0 BruTile has no default. An application that does not set a User-Agent fails on its first request, during development, instead of months later on the devices of its users.

The services ask for the same. The OpenStreetMap [Tile Usage Policy](https://operations.osmfoundation.org/policies/tiles/) requires a User-Agent that identifies the application, and says that an application must not rely on the default User-Agent of a library. Other tile services have their own terms. Read the terms of the service that you use.

## In the browser

From version 6.1.0, BruTile does not require a User-Agent when it runs in the browser (WebAssembly), where `OperatingSystem.IsBrowser()` is true.

In the browser, the browser sends the request. It sets its own User-Agent and ignores the one that your code sets. The tile service identifies a web page by its `Referer` header instead. So make sure that your page does not set a `Referrer-Policy` that removes the `Referer` from requests to the tile service.

You can still set a User-Agent in code that also runs outside the browser. It does no harm in the browser.

## For libraries that use BruTile

If you write a library that fetches tiles with BruTile:

- Do not add a User-Agent of your own as a default. It will be shared by all applications that use your library, and blocked for all of them at once. Let the application pass the `HttpClient` or the User-Agent.
- Do not discard exceptions from `GetTileAsync`. Log them, or pass them on. Otherwise a missing User-Agent shows up as a map without tiles and without an error.
