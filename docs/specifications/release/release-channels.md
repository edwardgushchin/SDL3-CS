# Stable and Preview releases

This specification defines the target behavior for [3.5.2-preview.1](https://github.com/edwardgushchin/SDL3-CS/milestone/14)
and later official SDL previews. The first tests expose gaps in the existing pipeline.
Each implementation change must update its release guide under `docs/documentation/release/`
and enable the corresponding passing tests in CI.

## Select the API

Keep one permanent wrapper branch, `main`. Use short-lived topic branches from current
`origin/main` and merge through reviewed pull requests. Never push directly to `main`
or create wrapper version branches, `codex` or `codex/*`.

An ordinary build selects Stable. The MSBuild property `SDLChannel` accepts
`Stable` or `Preview`. Reject unknown values with a diagnostic naming the property
before compiling or packing. Only explicit Preview selects the preview manifest
inputs and defines `SDL_PREVIEW`. A timestamped Prerelease configuration, an
upstream tag or a cached DLL cannot select the API.

Build Stable, Preview and then ordinary Release in one checkout without cleaning.
Use separate intermediate and output directories for each channel, including XML,
test runtimes, native libraries and the Android bridge JAR. Check the compiled
members, version constants, XML and Wiki against the selected headers. For example,
once bound, `SDL_ShowNotification` must appear only in Preview until verified in
a stable release. Preserve its upstream “since SDL 3.6.0” text. Compile a consumer
that calls the binding against each package set. Only Preview should compile and
load it during that interval. Both Stable builds must expose the same API.

## Resolve one package set

Resolve the [manifest](../../../.github/release-tools/release-manifest.json) once
per channel. Record the SDL tag, exact upstream commit for every component
(including unchanged inputs), build settings, dependencies and all package IDs
and versions. Verify each fork and checkout against the pinned commit. Use the
latest stable add-ons or a verified upstream main commit where no suitable tag
exists. Audit API and ABI before changing pins.

Keep existing package IDs and Stable numbering. For `preview-3.5.2`, the wrapper
and platform SDL packages start at `3.5.2-preview.1`. Each add-on uses
`<nativeVersion>.<revision>-preview.N`. Reserve the next revision free across
all its platforms, checking normalized NuGet identities. For example, if revision
17 is free, pair TTF `3.2.2.17-preview.1` with SDL `3.5.2-preview.1`. Record the
exact mapping in both the manifest and the GitHub prerelease. Reject conflicting
platform revisions and dependencies that resolve outside that set. Test consumers
and examples against the resolved versions, including a negative case with a
Stable wrapper and Preview native package and the reverse.

## Schedule and retry

The daily T-0002 scan discovers every published official `libsdl-org/SDL`
`preview-*` release from `preview-3.5.2` onward. The weekly T-0022 audit reconciles
missed releases and checks the work against upstream, packages and tests. Both
use the same persistent keys, `libsdl-org/SDL:<tag>:prepare` and
`libsdl-org/SDL:<tag>:publish`. Queue preparation and then publication through
the board. The scans themselves never build or publish.

| Observation | Required outcome |
| --- | --- |
| Two new tags in one scan | Prepare both independently. Reserve fresh add-on revisions for each new tag. |
| Same tag and commit again | Reuse the milestone, cards, PRs and version reservation. Never duplicate a completed publication. |
| Draft, older tag or main commit alone | Do not schedule Preview. |
| Source API unavailable or tag moved | Preserve history. Retry unavailable reads and block changed pins for investigation. |
| Manual hold or cancellation | Respect it across scans. |
| Failed run before publication | Keep the numbers. Recheck inputs and repeat affected checks. |
| Partial publication | Reconcile the tag target, release assets, package identities and provenance. Stop on unknown or conflicting content. Resume only missing outputs with verified identical inputs and artifacts. Never overwrite a published version. |
| Corrected release for the same SDL tag | Increment N across the set and repeat validation. Keep the add-on revision for that tag. |

## Verify and publish

After independent review and required PR checks, reconcile the milestone and
manifest on merged `main`. Require green CI for that exact commit. Check current
`production` protections and preflight before dispatching the
[release workflow](../../../.github/workflows/release-native-packages.yml).
For full publication require `refs/heads/main` and a 40-digit hexadecimal
`expected_sha` equal to `GITHUB_SHA` before planning the matrix.

Bind each bundle, receipt and package to its channel and wrapper candidate SHA,
separately from native source SHAs. Reject missing or mismatched identity at
assembly and again before publication, even when all files agree with each other
but differ from the requested candidate. Verify hashes and provenance. Only publish
the validated assembly from the same full matrix run after package, consumer,
applicable Wiki, environment and NuGet trusted publishing checks. A build-only
run or partial matrix cannot authorize publication.

## Move an API to Stable

When a stable SDL release appears alongside a preview, track it independently.
Verify the official `release-*` tag at its peeled commit, match the fork and
checkout, and repeat the header and ABI audit. Test a mismatched tag SHA first:
Stable must remain unchanged. With a verified pin, promote only symbols and
signatures confirmed by those headers. Keep absent symbols out of Stable and
adapt changed ones to the stable ABI. Repeat the three-build sequence, consumer
checks and release gates with fresh Stable artifacts. Never relabel a preview
package or infer availability from a version number alone.

## Check the managed API boundary

Follow the [managed build guide](../../documentation/release/managed-channels.md).
CI runs the build probes with `-BuildOnly` and checks both Windows runtimes.
Until the real binding lands, the compiled notification example belongs only
to the test project.

## Run the first contract tests

From the repository root with PowerShell 7.3+ and the repository SDK:

```powershell
pwsh -NoProfile -File .github/release-tools/Test-ReleaseChannels.Tests.ps1
```

The [opt-in tests](../../../.github/release-tools/Test-ReleaseChannels.Tests.ps1)
build net10.0, simulate an existing wrapper tag offline and pass synthetic bundle
metadata to the bundle validator. On baseline `e6977221fa90fd25126486326a8f9a8f331016f7`,
ordinary and explicit Stable builds pass, including the final default build.
The publish check rejects the existing tag and matching bundles pass. Expect
exit 1 for six unmet assertions: Preview selection, rejection of `Preview1` and
`1e2`, and rejection of bundles differing by channel, candidate SHA or both.
The remaining bundle probes stay outside mandatory CI until implemented. The consumer,
scheduler, promotion and publication scenarios above require separate integration
checks.

## Examples and Wiki

Examples default to Stable and local wrapper projects. Explicit Preview uses
the reservation fixture until publication. Pin each NuGet reference to its
exact version. Package mode must resolve the wrapper and Android bridge as
packages and fail when only newer versions exist.

Keep Stable Wiki URLs and sidebar intact. Generate Preview from its own
assembly and XML with separate page names, internal links and content hash.
Validate and update only the selected set in a shared Wiki.
