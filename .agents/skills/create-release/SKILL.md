---
name: create-release
description: Prepare and start a BruTile release - propose the version, check the pull request labels and release notes, start the Release workflow, and report the result. Load when the maintainer asks to make, prepare or publish a release.
---

# Create a release

The Release workflow does the release; `documentation/mkdocs/docs/releasing.md` describes it. This skill prepares it and starts it. Use the `gh` CLI for GitHub operations.

**Never approve the release.** The approval on the run page is the maintainer's decision, also when the `gh` login in use could give it. Do not create the tag, push packages or create the GitHub release in another way either. A version on nuget.org cannot be removed.

## Steps

1. **Version and branch.** Run `git fetch --tags origin`. Use the version the maintainer gives. Otherwise propose one from the newest tag: after `6.1.0-beta.1` comes `6.1.0-beta.2`, or `6.1.0` when the maintainer wants the stable release; after a stable release, a new feature asks for the next minor version and only fixes for the next patch version. The branch is `main`, unless it is a patch release.
2. **Check.** Run `./Scripts/CheckRelease.ps1 -Version <version> -Commit origin/<branch>` with PowerShell 7. It only reads.
   - For a pull request without a type label, propose one from the table in `.agents/skills/create-pull-request/SKILL.md`. Change labels only after the maintainer agrees.
   - Point out pull requests whose label does not fit what they change.
3. **CI.** Check the newest completed Build run on the branch: `gh run list --branch <branch> --workflow build.yml --limit 5`. Report a failure before going on.
4. **Warnings for the top of the notes.** The generated notes list the pull requests and nothing else. Read what the pull requests change and draft the warnings a user needs: breaking changes, including every one accepted in a `CompatibilitySuppressions.xml`, a tile source that now needs an API key, obsolete members. A pre-release is compared with the previous version of any kind, a stable release with the previous stable release, so the stable release repeats the warnings of its pre-releases.
5. **Confirm.** Show the version, the branch, the commit, the pull requests by category and the drafted warnings, and ask whether to start the release. Skip the question only when the maintainer already named this version and asked to start it.
6. **Start.** `gh workflow run release.yml --ref <branch> -f version=<version> -f publish=true`. Use `publish=false` for only a check and a build.
7. **Hand over.** Give the maintainer the link to the run, and say that it waits for their approval once the build is done.
8. **Report.** After the approval, confirm that the run succeeded, that `gh release view <version>` shows the release, and that the version is listed in `https://api.nuget.org/v3-flatcontainer/brutile/index.json`. That list can lag a few minutes.
9. **Add the warnings.** With the maintainer's agreement, put the warnings from step 4 at the top of the GitHub release, above the generated notes, under `## ⚠️ Breaking changes` or a heading that fits.
10. **Move the baseline.** After a stable release, propose a pull request that moves the baseline of package validation to the new version. *Move the baseline after a stable release* in `documentation/mkdocs/docs/releasing.md` has the steps.
