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
./.github/release-tools/Test-ReleaseChannels.Tests.ps1 -BuildOnly
./.github/release-tools/Test-ManagedChannels.ps1
```

The test compares the loaded SDL version with the wrapper version, checks
a conditional method and constant in the test assembly, and reads the generated
XML for the original SDL 3.6.0 availability text. The fixture exports no API
from SDL3-CS. The final Stable build must preserve the hashes of the wrapper,
its XML, the native core and the tracked Android bridge.

The Android project selects its local `SDL3Bridge.jar` for Stable and
`artifacts/Preview/Android/SDL3Bridge.jar` for Preview. MSBuild checks the
selected path without building an Android package. Supply a separately built
and verified bridge for Preview packaging. The upstream AAR's `classes.jar`
lacks the project metadata required by the bridge validator.
