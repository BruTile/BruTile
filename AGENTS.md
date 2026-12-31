# BruTile agent guide

`AGENTS.md` is the repository's vendor-neutral agent entrypoint, and the material under `.agents/` belongs to it. `CLAUDE.md`, `GEMINI.md` and `.github/copilot-instructions.md` only point here, so every tool follows the same guidance. Codex reads this file by itself. Do not put project rules in the pointer files. See `.agents/README.md` for the layout.

## Start here

1. The documentation is in `documentation/mkdocs/docs/`. Treat it as the source of truth and link to it instead of repeating it here.
2. Before opening a pull request, read `.agents/skills/create-pull-request/SKILL.md`. It owns the `PR type:` label, the title rule and the tool to use.
3. Before anything that has to do with a release, read `.agents/skills/create-release/SKILL.md`.

## Pull requests

**Every pull request gets exactly one `PR type:` label, when it is created.** The release notes are built from these labels, and a missing one is only noticed at the next release.

`.agents/skills/create-pull-request/SKILL.md` has the labels, the title rule and the command. Read it before opening a pull request.

## Releases

`.agents/skills/create-release/SKILL.md` prepares and starts a release. The maintainer approves it; an agent never does.

## Validation

- Build with `dotnet build BruTile.sln`. Warnings are errors.
- Run the tests in `Tests/` that cover the change, and say which you ran.
- For a change in the documentation run `mkdocs build --strict -f documentation/mkdocs/mkdocs.yml`.
- Say what you did not validate. BruTile supplies no API keys, so a tile source that needs a key is normally not tested with a real one.

## Keeping related things in sync

A change in one place often needs a change in another: the code, its XML comment, the documentation site, a package readme. **Prefer a check that the build runs over a rule that someone has to remember.** When two things have to stay equal, try these in order:

1. **Derive one from the other**, so that there is nothing to keep equal. The documentation site includes its code from the samples when it is built.
2. **Add a check that fails when they differ**: a test, a compiler warning that is an error, or a step in a workflow.
3. **Add a row to the table below**, only when neither of the first two is possible.

When you find something that was forgotten, do not only fix it. Say which of the three would have prevented it, and propose that.

### What the build already checks

| Check | What it guards |
|---|---|
| Warnings are errors | Compiler and analyzer warnings, and warnings of packing the NuGet packages |
| Package validation, set in `Directory.Build.targets` | The public API of the three NuGet packages: a breaking change since the last stable release fails the build. [What to do then](documentation/mkdocs/docs/releasing.md#when-package-validation-fails). |
| Compiler warning CS1591 | Every public type and member of `BruTile`, `BruTile.MbTiles` and `BruTile.Osmdroid` has an XML comment, except generated code. The section "Missing XML comments" at the end of `.editorconfig` leaves out `Wmts/Generated`. `Tms/TileMap.cs` is generated too, and passes because it has empty `<remarks/>` comments. A new file is checked by itself. |
| `dotnet format --verify-no-changes` in the Build workflow | The code style of `.editorconfig` |
| `mkdocs build --strict` | Links between documentation pages, and the code sections that a page includes from a sample |
| `PackageReadmeTests` | The code in the readme of `BruTile` and `BruTile.MbTiles` is in `Samples/BruTile.GettingStarted/Program.cs` |
| `Scripts/CheckRelease.ps1` in the Release workflow | Every merged pull request has exactly one `PR type:` label |

### What is not checked yet

Look only at the rows that match what you change.

| When you change | Also look at |
|---|---|
| A public type or member: added, changed or removed | Its XML comment. The documentation page that covers it. The readme of its package, when the readme shows it. A breaking change needs a warning on top of the release notes. |
| `KnownTileSource` or `KnownTileSources` | `documentation/mkdocs/docs/predefined-tile-sources.md`. `KnownTileSources.RequiresApiKey`. The list of samples in `Samples/BruTile.Demo`. |
| `Samples/BruTile.GettingStarted/Program.cs` | The names of the sections that `getting-started.md` includes, and the readmes of the packages, which copy its code. The checks above fail when these differ. |
| `Samples/BruTile.Samples.Concepts` | The output that `tile-schemas.md`, `wmts.md`, `tms.md`, `wms.md`, `caches.md` and `mbtiles.md` show. The code on these pages is included, the output is not. |
| A documentation page: added, renamed or removed | `nav` in `documentation/mkdocs/mkdocs.yml`. `documentation/mkdocs/docs/llms.txt`, the index of the site for AI assistants. Links to the page in `README.md` and in the readmes of the packages. |
| A package reference or a target framework | "Supported .NET versions" in `README.md` and in the documentation. "Good to know" in the readme of the package. A change that users notice needs a warning on top of the release notes. |
| A new project that is published as a NuGet package | A `README.md` in its project folder with `PackageReadmeFile` set, a description and tags. The tables in `README.md`. A test case in `PackageReadmeTests`, when its readme has code from a sample. |
| A workflow or the release process | `documentation/mkdocs/docs/releasing.md` and `.agents/skills/create-release/SKILL.md`. |
| A skill under `.agents/skills/` | Its pointer stub under `.claude/skills/`, which repeats the name and the description. |

## Documentation

- The main reader of the documentation is an AI assistant that uses BruTile for its user. Put an explanation in the XML comment of the API first, because that ships in the NuGet package, and then in the documentation site.
- Write an XML comment once, on the interface or base member, and use `/// <inheritdoc />` on the members that implement it.

## Working agreement

- Do not edit files unless the user asks for a change. A question gets an answer, not an edit.
- Git and GitHub actions need the user's explicit permission, given in chat: branches, commits, pushes, merges, and every write to GitHub such as pull requests, labels, comments, reviews, workflow runs and releases.
- "Open a pull request" includes creating a branch from the freshly fetched `main` and a normal push. It does not include merging.
- Never force push, rebase pushed commits or discard work without separate permission.
- Keep a change focused on one subject and respect `.editorconfig`.
