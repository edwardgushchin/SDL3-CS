# Stable and Preview releases

This specification defines the target behavior for [3.5.2-preview.1](https://github.com/edwardgushchin/SDL3-CS/milestone/14)
and later official SDL previews. The first tests expose gaps in the existing pipeline.
Each implementation change must update its release guide under `docs/documentation/release/`
and enable the corresponding passing tests in CI.

## Android bridge inputs

Stable must keep API 35 and the tracked bridge. SDL 3.5.2 Preview must
compile against API 36. The latest Preview reservation supplies the SDK
level, platform archive URL and SHA-256, `android.jar` SHA-256 and bridge
SHA-256 together. Reject a mismatched platform or bridge before packaging.
Two builds from the pinned SDL commit must produce identical bytes.

The Android binding must omit the protected `SDLControllerManager.mDeviceListener`
field whose type is package-private. Keep the public controller methods in both
channels, including Preview's listener initialization and shutdown methods.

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

### SDL 3.5.2 bindings

`ShowNotification` requires a non-null title and accepts a null message.

Preview replaces `JoystickThread` with `JoystickAsync` and omits
`JoystickRawinput`, `JoystickRawinputCorrelateXInput`, `JoystickWGI` and
`OpenVRLibrary`. Stable retains all five legacy hints.
`GetCachePath` requires a non-null, non-empty organization. An empty
organization returns a null pointer.

Expose the new dynapi entries from SDL commit
`280c04af1645d52b49c59f16d0bf767f5c015a93` only under `SDL_PREVIEW`.
Use Cdecl, one-byte C booleans, UTF-8 for narrow strings and native
`wchar_t` buffers for wide conversions. OpenXR handles occupy 64 bits.
Keep native pointer lifetimes and release rules. A notification action
occupies 128 bytes. Its label and identifier are caller-owned UTF-8 pointers.
Use named Cdecl delegates so the Wiki can resolve the XML signatures.
Keep callbacks alive until SDL has finished using them.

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

The managed NuGet package must identify its channel's wrapper and native
package versions in `README-nuget.md`. Preview installation commands must
select those prereleases explicitly. Packing Stable again without cleaning
must restore the Stable guide.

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
CI runs the channel and bundle probes and checks both Windows runtimes.
Until the real binding lands, the compiled notification example belongs only
to the test project.

## Run the first contract tests

From the repository root with PowerShell 7.3+ and the repository SDK:

```powershell
pwsh -NoProfile -File .github/release-tools/Test-ReleaseChannels.Tests.ps1
```

The [channel tests](../../../.github/release-tools/Test-ReleaseChannels.Tests.ps1)
build net10.0, reject an existing wrapper tag offline and check bundle identities.
The [publication tests](../../../.github/release-tools/Test-PreviewPublication.Tests.ps1)
run with the reservation fixtures. They must reject a different channel, SHA,
manifest digest, package set or run, including after archive extraction.
Preview must use the full matrix on the verified main commit even for validation.
Publish both targets together. GitHub must mark the release as a prerelease
and keep Latest unchanged. See the [release guide](../../documentation/release/managed-channels.md).

### Android SDL_net version

The Android smoke test must compare `SDL3.Net.Version()` with the SDL_net
native version in the selected manifest. A mismatch must prevent
`SDL3CS_RUNTIME_READY`. Package revisions and the SDL core version do not
affect this comparison.

## Examples and Wiki

Examples default to Stable and local wrapper projects. Explicit Preview uses
the published Preview package set. A build without a channel override must
return to Stable even after a Preview build. Pin each NuGet reference to its
exact version. Package mode must resolve the wrapper and Android bridge as
packages and fail when only newer versions exist.

Keep Stable Wiki URLs and sidebar intact. Generate Preview from its own
assembly and XML with separate page names, internal links and content hash.
Validate and update only the selected set in a shared Wiki.

## Metal fence completion

Release preflight must read the Metal implementation at the selected SDL commit, even if the checkout has local edits.
Stable must negate `METAL_INTERNAL_IsFenceBusy`, which tests for Committed or Scheduled.
Preview must return `METAL_INTERNAL_IsFenceFinished` directly. Both Completed and Error are terminal states.
Reject any other query or helper implementation, including the other channel's predicate.
