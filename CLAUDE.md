# BruTile agent instructions

This is a compatibility entrypoint for Claude Code.

@AGENTS.md

Claude Code only finds skills in `.claude/skills/`, so that folder holds one pointer stub per skill: the name and the description, and a line that refers to the real `SKILL.md` under `.agents/skills/`. Never put instructions in a stub. When a skill is loaded, read its `SKILL.md` under `.agents/skills/` and follow that.
