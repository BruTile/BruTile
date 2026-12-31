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

## Documentation

- The main reader of the documentation is an AI assistant that uses BruTile for its user. Put an explanation in the XML comment of the API first, because that ships in the NuGet package, and then in the documentation site.
- Write an XML comment once, on the interface or base member, and use `/// <inheritdoc />` on the members that implement it.
- Each NuGet package has a `README.md` in its project folder, which nuget.org shows. A test keeps its code equal to `Samples/BruTile.GettingStarted/Program.cs`, so change the sample first.
- `documentation/mkdocs/docs/llms.txt` is the index of the documentation site for AI assistants. Add a page there when you add one to the site.

## Working agreement

- Do not edit files unless the user asks for a change. A question gets an answer, not an edit.
- Git and GitHub actions need the user's explicit permission, given in chat: branches, commits, pushes, merges, and every write to GitHub such as pull requests, labels, comments, reviews, workflow runs and releases.
- "Open a pull request" includes creating a branch from the freshly fetched `main` and a normal push. It does not include merging.
- Never force push, rebase pushed commits or discard work without separate permission.
- Keep a change focused on one subject and respect `.editorconfig`.
