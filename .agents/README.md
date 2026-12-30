# Agent workspace

This directory is the vendor-neutral home for the agent material of BruTile. `AGENTS.md` in the repository root is the entrypoint, because Codex and several other coding agents read it by themselves.

## Layout

- `skills/` holds focused workflows that are loaded when needed. A skill says when to load it; it is not global context.

Keep durable project knowledge in `documentation/mkdocs/docs/` and link to it from here.

## Ownership

Update the file here when a convention or a workflow changes. `CLAUDE.md`, `GEMINI.md` and `.github/copilot-instructions.md` are small pointers to `AGENTS.md`; do not put rules in them.

Each skill has a pointer stub at `.claude/skills/<name>/SKILL.md`, because Claude Code only looks for skills in `.claude/skills/`. A stub carries the `name` and `description` of the skill and a line that refers to the file here, and nothing else. Adding, renaming or re-describing a skill means updating its stub in the same change.
