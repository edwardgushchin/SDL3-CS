# Build the managed wrapper by channel

The [channel specification](../../specifications/release/release-channels.md)
defines the public API boundary. Run these commands from the repository root.
Stable uses the existing output paths. Only Preview defines `SDL_PREVIEW`
in the wrapper and tests and places outputs under `bin/Preview` and
`obj/Preview`, including generated XML. The Prerelease configuration alone
keeps the Stable API. An unknown channel fails with
`SDLChannel must be Stable or Preview.`

```powershell
dotnet build SDL3-CS/SDL3-CS.csproj -c Release
dotnet build SDL3-CS/SDL3-CS.csproj -c Release -p:SDLChannel=Preview
dotnet build SDL3-CS/SDL3-CS.csproj -c Release
```

The [reservation tests](../../../.github/release-tools/Test-PreviewVersions.Tests.ps1)
compare the Preview build version with the wrapper package selected by
`Get-ReleaseManifest` from the first test reservation. They check the wrapper
and notification fixture against those headers' version numbers. The API check
rejects an empty Preview history. Building the wrapper locally requires no
reservation and does not change the [release manifest](../../../.github/release-tools/release-manifest.json).

## Call the SDL 3.5.2 API

The [3.5.2 release notes](https://github.com/libsdl-org/SDL/releases/tag/preview-3.5.2)
describe the additions. The [pinned headers](https://github.com/libsdl-org/SDL/tree/280c04af1645d52b49c59f16d0bf767f5c015a93/include/SDL3)
define their signatures. Each header's new imports live in its `Preview.cs`
under `SDL3-CS/SDL`. The matching file under `SDL3-CS.Tests/SDL` checks
the entry point, calling convention and parameter types against the loaded
Windows x64 DLL. The channel test runs these checks for all 75 new exports.

Call `SDL.ShowNotification` from an unsafe context with a non-null title.
The message can be null. Pass a null actions
pointer and count zero for a notification without buttons. A missing title
returns zero. Read `SDL.GetError()` for the reason. The action array uses
128-byte elements. Keep its UTF-8 strings alive through the call.

In Preview, use `SDL.Hints.JoystickAsync` instead of `JoystickThread`.
Set it to `"1"` before initialization to receive joystick updates on a
background thread. Connected devices then arrive through hotplug events.
Preview also removes `JoystickRawinput`, `JoystickRawinputCorrelateXInput`,
`JoystickWGI` and `OpenVRLibrary`. Stable keeps these settings.

Pass a non-empty organization name to `SDL.GetCachePath`.
`SDL.EncodeURL` and `SDL.GetCachePath` return owned pointers. Check for
zero, copy the UTF-8 text and call `SDL.Free` in a finally block. Thread and
form factor names are borrowed. Pair `AlignedAllocZero` with `AlignedFree`.
The wide integer conversions take native wchar_t buffers. Use two-byte
characters on Windows and four-byte characters on Linux.

Pass OpenXR session and swapchain handles as 64-bit values. Supply native
create-info structures from your OpenXR binding. Release the format array
with `SDL.Free`. Pass the swapchain image array back to
`SDL.DestroyGPUXRSwapchain`. The tray menu and OpenHarmony permission
callbacks use Cdecl with a one-byte boolean. Keep the delegate and userdata
alive until the last callback. For tray activation properties use a Cdecl function
taking userdata, a tray pointer and a pointer to an SDL.FPoint.

## Verify the NuGet README

Stable packs the [root package guide](../../../README-nuget.md). Preview packs
[its own guide](../../../SDL3-CS/Preview/README-nuget.md) under the same
`README-nuget.md` entry. When changing a reservation, update the heading,
family versions, installation commands and release link together.

The reservation tests run `Pack-NuGet.ps1 -ManagedOnly` for Stable, Preview
and the default channel in one checkout. Each pack runs the package content
validator. The tests also read the archived guide and compare its versions
with the resolved manifest. These local checks never publish a package.

## Check both runtimes on Windows x64

Use PowerShell 7.3+, the repository SDK and the .NET 8 runtime.
The [managed channel test](../../../.github/release-tools/Test-ManagedChannels.ps1)
downloads the official SDL 3.5.2 Windows archive, verifies its SHA-256 and
extracts the core DLL only into the Preview test directory. Both channels
use the tracked add-ons. The Stable runtime comes from the tracked packages.
Run the test executable from its output directory so Windows finds codec DLLs.

```powershell
./.github/release-tools/Test-PreviewVersions.Tests.ps1
dotnet build SDL3-CS.Tests -c Release -p:GeneratePackageOnBuild=false
./.github/release-tools/Restore-ManagedReleaseTestRuntime.ps1 -UseTrackedPayload -NativePackageRevision 0
./.github/release-tools/Test-ReleaseChannels.Tests.ps1
./.github/release-tools/Test-ManagedChannels.ps1
```

The test compares the loaded SDL version with the wrapper version, checks
a conditional method and constant in the test assembly, and reads the generated
XML for the original SDL 3.6.0 availability text. The fixture exports no API
from SDL3-CS. The final Stable build must preserve the hashes of the wrapper,
its XML, the native core and the tracked Android bridge.

The Android binding generator uses
[`Transforms/Metadata.xml`](../../../SDL3-CS.NativePackages/SDL3-CS.Android/Transforms/Metadata.xml)
to skip `SDLControllerManager.mDeviceListener`. SDL 3.5.2 declares this protected
field with a package-private type. The Java listener stays in the JAR and
the public methods `InitializeDeviceListener` and `ShutdownDeviceListener`
remain available in C#. The Stable bridge has no such field.

The Android project selects its local `SDL3Bridge.jar` for Stable and
`artifacts/Preview/Android/SDL3Bridge.jar` for Preview. MSBuild checks the
selected path without building an Android package. Supply a separately built
and verified bridge for Preview packaging. The upstream AAR's `classes.jar`
lacks the project metadata required by the bridge validator.

## Check a full release

The [workflow](../../../.github/workflows/release-native-packages.yml) defaults
to Stable. For Preview select `sdl_channel=Preview` or set `$env:SDLChannel`
to `Preview` before using `Invoke-GitHubReleaseWorkflow.ps1`. Clear the
variable after the check. Use `main`, the verified 40-digit `expected_sha`
(`-ExpectedSha`), revision zero and an empty RID filter. Leave both publication
switches off for validation. Managed-only and selective repacks use Stable.

The workflow exports `SDLChannel` to PowerShell and MSBuild. Stable uses API 35
and the tracked JAR. For SDL 3.5.2 Preview, `Get-ReleaseManifest` takes
`androidCompileSdkVersion` (36), `androidPlatformArchiveUrl`,
`androidPlatformArchiveSha256`, `androidPlatformJarSha256` and
`androidBridgeJarSha256` from the last Preview reservation. The workflow
checks the platform archive and its `android.jar`, rebuilds twice with
Temurin 11.0.32+9 and checks the pinned bridge hash before copying the
candidate to `artifacts/Preview/Android/SDL3Bridge.jar`. Assembly validates the generated JAR and includes
it in the archive for the production check. Each bundle and receipt records
the checkout SHA, channel, run ID, package versions and SHA-256 of the UTF-8
manifest with LF endings. Apple and Android consumers check the assembly job's
package digest. Production checks the archive before extraction and rechecks
the package digest and receipts. The Wiki must match the channel, managed
version and candidate commit.

For an approved Preview publication enable both targets in the same run.
After a failed NuGet push, rerun the failed job with the original artifacts.
The publisher reuses a matching prerelease draft only after checking its target
and every asset digest. It skips only verified packages. For a signed download
it verifies the signature and compares every original entry, including the
nuspec. An existing tag, incomplete draft or conflicting package stops the run.
Investigate before retrying. Never replace a published version.

For a Stable selective repack, compare the resolved source and target package
versions. Release revisions can map to different component revisions. The
libwebp check evaluates the shared MSBuild items for all six Image projects
and verifies the license text in the selected repacks.

Run the offline workflow and publication checks from the repository root.

```powershell
pwsh -NoProfile -File .github/release-tools/Test-ReleaseWorkflow.Tests.ps1
pwsh -NoProfile -File .github/release-tools/Test-NativePackageRepack.Tests.ps1
pwsh -NoProfile -File .github/release-tools/Test-PreviewVersions.Tests.ps1
```

## Examples and Wiki

Examples use Stable and a local wrapper by default. Android also uses the
local bridge in this mode. To use NuGet for both, pass
`-p:SDL3CSExampleUseLocalWrapper=false` to `dotnet build`. Add
`-p:SDLChannel=Preview` for [3.5.2-preview.1](https://github.com/edwardgushchin/SDL3-CS/releases/tag/v3.5.2-preview.1).
Omit the channel on the next build to return to [Stable](https://www.nuget.org/packages/SDL3-CS/3.4.22).
Both sets are available on NuGet.org. [Directory.Build.props](../../../SDL3-CS.Examples/Directory.Build.props)
lists the exact versions for the wrapper, runtimes and individual add-ons.

With the .NET 10 Android workload and Android SDK installed, run both
package builds from the repository root. The script checks the resolved
packages in each project's `obj/project.assets.json`. Add `-Scope Desktop`
to skip Android.

```powershell
./.github/release-tools/Test-ExampleProjects.ps1 -UsePackages -SDLChannel Preview
./.github/release-tools/Test-ExampleProjects.ps1 -UsePackages
```

The isolated restore and build test runs without publishing packages or
installing an Android workload.

```powershell
./.github/release-tools/Test-ExampleProjects.Tests.ps1
```

Build the Release wrapper first. The Wiki test builds Preview and publishes
both candidates to a temporary local Git repository. It checks that the
Stable content hash, including the sidebar, survives the Preview update.

```powershell
dotnet build SDL3-CS -c Release -f net8.0 -p:GeneratePackageOnBuild=false
./.github/wiki-tools/Test-WikiTools.Tests.ps1
./.github/wiki-tools/Test-WikiReleaseContract.Tests.ps1
```

Use the same `-Channel` value for generation, validation, publication and
published Wiki verification. Stable keeps [API-Reference](https://github.com/edwardgushchin/SDL3-CS/wiki/API-Reference).
Preview uses `Preview-API-Reference` and `Preview-API-SDL` under the same Wiki
URL. Its candidate directory is `artifacts/wiki/Preview-SDL3-CS`. Supply the
Preview package version and release commit to the freshness check. Each
channel has its own nine pages and content hash.

## Check Metal fence completion

`Test-ReleaseReadiness.ps1` runs `Test-SDLMetalFenceSemantics.ps1` against the SDL commit selected by `SDLChannel`.
The check reads `src/gpu/metal/SDL_gpu_metal.m` with Git and compares the query and helper bodies after folding whitespace.
Stable checks for a negated busy result. Preview accepts Completed or Error as a finished command buffer.
If the upstream code changes, review both functions before updating the expected bodies and their regression tests.
This source check does not exercise a Metal device.
