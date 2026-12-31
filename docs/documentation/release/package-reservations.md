# Check Stable and Preview package versions

[Release channels](../../specifications/release/release-channels.md) defines the release policy.
The [manifest](../../../.github/release-tools/release-manifest.json) defaults to Stable.
Pass `-SDLChannel Preview` to select the latest reservation in the manifest.
Use `-ManifestPath` to check a different file. An empty history rejects Preview.

The first reservation uses [milestone 14](https://github.com/edwardgushchin/SDL3-CS/milestone/14).
The wrapper and core packages use `3.5.2-preview.1`. The add-on versions are
`3.4.10.12-preview.1` (Image), `3.2.6.1-preview.1` (Mixer), `3.2.2.17-preview.1`
(TTF), `3.2.0.1-preview.1` (Net) and `3.0.0.17-preview.1` (ShaderCross).

## Record a reservation

Keep the Stable components, dependencies, toolchains and package projects at the
top level. Preview inherits those inputs, including the exact add-on commits.
It replaces the SDL version, tag, commit and CMake revision argument in memory.
For SDL_net, Preview reads `preview.netRepository` to fetch the same commit
from `edwardgushchin/SDL_net`. Stable still uses `libsdl-org/SDL_net`.
The project version prefixes still describe Stable.

1. In `preview.pins`, map each verified SDL tag to its full upstream commit.
   Offline checks compare the reservation with this mapping. Verify the tag
   against upstream before adding it.
2. In `preview.occupied`, list existing package identities outside the reservation
   history as objects with `id` and `version`. Include all platforms. A revision
   occupied on any platform is unavailable on all of them.
3. Append an entry to `preview.releases`. Use `tag`, `sourceRef`, integer `number`
   and `revisions` keyed by add-on component ID. The last entry selects the set.
   Start each tag at 1. For each add-on, take the first free revision above
   the highest recorded Stable revision and earlier reservations for that
   native version. Leave `PackageRevision` at zero. Retry the same entry after
   failure. For a correction append the same tag, commit and revisions with
   the next number.

For example, `preview-3.5.2` with number 1 and `SDL_ttf` revision 17 pairs
`3.5.2-preview.1` with `3.2.2.17-preview.1`. The wrapper and SDL share the
first version. Each TTF package uses the second. If revision 18 later appears
in `occupied`, retries and corrections keep 17. The next SDL tag uses 19 if
it is free.

## Run offline checks

Run from the repository root with PowerShell 7. The test uses temporary manifests
and empty package files to check expected filenames. It runs
`Test-ReleaseManifest.ps1`, `Test-PackageVersioning.ps1` and
`Test-ReleasePublishState.ps1` without uploading packages or contacting feeds.
It does not verify binary contents or upstream availability.

```powershell
pwsh -NoProfile -File .github/release-tools/Test-PreviewVersions.Tests.ps1
```

The Android consumer generates its runtime check from `SDL_net.nativeVersion`
in the selected manifest. For example, `3.2.0` becomes `3002000` using
`major * 1000000 + minor * 1000 + patch`. The activity reports
`SDL3CS_RUNTIME_FAILED` if the loaded library returns another value.
