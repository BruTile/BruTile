# Releasing

This page describes the release procedure for BruTile maintainers. One workflow does the whole release: it checks the release notes, builds and tests the packages, waits for approval, and then creates the tag, publishes to NuGet and publishes the GitHub release.

## Step 1: Start the workflow

Go to [Actions → Release](https://github.com/BruTile/BruTile/actions/workflows/release.yml) and click **Run workflow**.

- **Use workflow from**: the branch to release, `main` for a regular release or a patch branch for a patch release. Do not pick a tag: the workflow creates the tag itself.
- **Version**: for example `6.1.0` or `6.1.0-beta.1`, without a leading `v`.
- **Publish**: check this to release. Leave it unchecked to only check and build, for example to review the labels in advance. No tag or release is created then.

## Step 2: Review the release notes

Open the run. After a short while its summary shows the previous version, the commit and the release notes, with each pull request in the category it will be published in.

The check fails, and lists what to fix, when:

- a pull request has no `PR type:` label, or more than one. Follow the link, correct the label and choose **Re-run failed jobs**.
- the version is not valid, already exists, or is lower than a version already released from the branch. Start a new run.
- no pull requests were merged since the previous version.

A stable release is compared with the previous stable release, a pre-release with the previous version of any kind.

If a pull request is in the wrong category, reject or cancel the run, correct the label and choose **Re-run all jobs**. The run publishes the notes as the summary shows them. A run always releases the commit it was started on, so start a new run to include a later merge.

Add anything the generated notes do not say, such as a breaking change, by editing the GitHub release after it is published.

## Step 3: Approve

When the packages are built and tested, the run waits. Click **Review deployments**, select **release** and click **Approve and deploy**. The workflow then:

1. creates the tag
2. publishes the packages to [nuget.org](https://www.nuget.org/packages?q=BruTile)
3. publishes the GitHub release, marked as a pre-release when the version has a suffix such as `-beta.1`

A version on nuget.org can be hidden but not removed or replaced, so this step cannot be undone.

If one of these steps fails, choose **Re-run failed jobs**. Steps that were already done are skipped.

## When package validation fails

Every build compares the three NuGet packages with the last stable release on nuget.org, the baseline. It fails when the public API has a breaking change, such as a removed or renamed member (`CP0002`) or a dropped target framework (`PKV006`). The baseline is `PackageValidationBaselineVersion` in `Directory.Build.targets`. New members are not a breaking change.

The check does not see a change in behavior, a renamed parameter or a changed package dependency. Those still need a review.

When it fails, choose one:

- **Fix the break.** This is the normal choice. Put the old member back, for example as an `[Obsolete]` member that calls the new one.
- **Accept the break on purpose.** Add a suppression to the package that has the break, here `BruTile`:

    ```powershell
    dotnet build BruTile -p:ApiCompatGenerateSuppressionFile=true
    ```

    This writes `CompatibilitySuppressions.xml` in the project folder. Check that it lists only the break you want to accept, and commit it with the change. At the next release, put a warning about the break at the top of the release notes.

### Move the baseline after a stable release

Do this when a stable release is on nuget.org, not after a pre-release. In one pull request:

1. Set `PackageValidationBaselineVersion` in `Directory.Build.targets` to the new version.
2. Set `Version` in `Directory.Build.props` to the new version too. A local build uses it, and fails with `CP0003` when it is lower than the baseline.
3. Delete the `CompatibilitySuppressions.xml` files. The breaks they accept are part of the new baseline.

## Patch releases

For a patch release, create a branch off the tag you want to patch (e.g. `release/6.1`), cherry-pick or backport the fix, and start the workflow from that branch.

GitHub runs the workflow as it is on the selected branch. A branch off a tag older than this workflow needs `.github/workflows/release.yml`, `.github/release.yml` and `Scripts/CheckRelease.ps1` from `main` first. Changes that reached the patch branch without a pull request do not appear in the release notes.

## Checking from the command line

The check also runs locally. It only reads:

```powershell
git fetch --tags origin
./Scripts/CheckRelease.ps1 -Version 6.1.0-beta.1 -Commit origin/main
```

## Settings this depends on

- The `release` [environment](https://github.com/BruTile/BruTile/settings/environments) in the GitHub repository lists who can approve a release.
- The `PR type:` labels, such as `PR type: 🐛 Fix`, exist in the repository. `.github/release.yml` maps them to the categories of the release notes.
- The Trusted Publishing policy on nuget.org names the repository `BruTile/BruTile` and the workflow file `release.yml`. Set its environment to `release` as well. Without that, someone with write access could publish from a branch where the approval was taken out of the workflow.
