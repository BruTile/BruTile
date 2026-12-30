---
name: create-pull-request
description: Create a BruTile GitHub pull request with the gh CLI, with the PR type label that the release notes need. Load when the user asks to open or create a pull request.
---

# Create a pull request

Use the `gh` CLI for GitHub operations.

## Preconditions

The user must ask for the pull request. Which Git actions that request includes is set by *Working agreement* in `AGENTS.md`.

1. Run `gh auth status` and stop with a clear explanation when it fails.
2. Find the current branch. On `main`, or on a branch whose pull request is already merged, create a new branch from the freshly fetched `origin/main`.
3. Check whether the branch already has a pull request: `gh pr view --json number,url,state,title`. When it has one, open, merged or closed, stop and report before pushing.
4. Push the branch with a normal push. When the push is rejected, stop and report.

## Label

**Every pull request gets exactly one `PR type:` label, when it is created.** The release workflow builds the release notes from these labels and stops when a merged pull request has none, or more than one. A missing label is only noticed at the next release, which can be months later.

| Label | Use for |
|---|---|
| `PR type: 🐛 Fix` | Bug fixes |
| `PR type: 🚀 Feature` | New or changed functionality that users see |
| `PR type: ♻️ Refactor` | Internal restructuring without a change in behavior |
| `PR type: 📦 Update` | Dependency or SDK updates |
| `PR type:⚡Performance` | Measurable performance improvements |
| `PR type: 🛠️ Chore` | Internal maintenance |
| `PR type: ⚙️ Infrastructure` | CI and release infrastructure |
| `PR type: 🧪 Sample` | Changes to the samples only |
| `PR type: ✅ Tests` | Test-only changes |
| `PR type: 📝 Documentation` | Documentation changes |

The names are literal, emoji and spacing included: `PR type:⚡Performance` has no spaces around the emoji. `.github/release.yml` maps the labels to the sections of the release notes.

When a change fits two labels, pick the one that says most to a user who reads the release notes: a fix that also updates the documentation is a Fix.

## Title and body

- **Title:** an imperative sentence that says what changes, without a prefix such as `fix:`. The title becomes the line in the release notes, so write it for the user of BruTile.
- **Body:** what changed, why, what was validated and what was not, and `Fixes #NNN` for an issue it closes.

## Create

```powershell
gh pr create --repo BruTile/BruTile --base main --head <branch> --title "<title>" --body-file <file> --label "PR type: 🐛 Fix"
```

Add `--draft` only when the user asks for a draft.

Afterwards run `gh pr view --json number,url,title,state,labels`, check that the label is there, and report the URL.
