#requires -Version 7.0
Set-StrictMode -Version Latest

function Get-ReleaseRepoRoot {
    return (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
}

function Resolve-ReleasePath {
    param(
        [Parameter(Mandatory)]
        [string] $Path
    )

    if ([System.IO.Path]::IsPathRooted($Path)) {
        return $Path
    }

    return (Join-Path (Get-ReleaseRepoRoot) $Path)
}

function Get-ReleaseRepoRelativePath {
    param(
        [Parameter(Mandatory)]
        [string] $Path
    )

    $repoRoot = (Resolve-Path -LiteralPath (Get-ReleaseRepoRoot)).Path
    $resolvedPath = (Resolve-Path -LiteralPath $Path).Path
    return [System.IO.Path]::GetRelativePath($repoRoot, $resolvedPath).Replace('\', '/')
}

function Assert-ReleaseSafeRelativePath {
    param(
        [Parameter(Mandatory)]
        [string] $RelativePath
    )

    if ([System.IO.Path]::IsPathRooted($RelativePath)) {
        throw "Relative path must not be rooted: $RelativePath"
    }

    $normalized = $RelativePath.Replace('\', '/')
    if ($normalized -eq '' -or $normalized -match '(^|/)\.\.(/|$)' -or $normalized -match '(^|/)\.(/|$)') {
        throw "Unsafe relative path: $RelativePath"
    }

    return $normalized
}

function Resolve-ReleaseSafeRelativePath {
    param(
        [Parameter(Mandatory)]
        [string] $Root,

        [Parameter(Mandatory)]
        [string] $RelativePath
    )

    $safeRelativePath = Assert-ReleaseSafeRelativePath -RelativePath $RelativePath
    $resolvedRoot = (Resolve-Path -LiteralPath $Root).Path
    $candidate = [System.IO.Path]::GetFullPath((Join-Path $resolvedRoot $safeRelativePath))

    if (-not $candidate.StartsWith($resolvedRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Resolved path escapes root '$resolvedRoot': $RelativePath"
    }

    return $candidate
}

function Remove-ReleaseGeneratedDirectory {
    param(
        [Parameter(Mandatory)]
        [string] $RootPath,

        [Parameter(Mandatory)]
        [string] $TargetPath,

        [Parameter(Mandatory)]
        [string] $ExpectedRelativePath,

        [Parameter(Mandatory)]
        [string] $Description
    )

    $safeRelativePath = Assert-ReleaseSafeRelativePath -RelativePath $ExpectedRelativePath
    $comparison = if ($IsWindows) {
        [System.StringComparison]::OrdinalIgnoreCase
    }
    else {
        [System.StringComparison]::Ordinal
    }

    $resolvedRoot = [System.IO.Path]::TrimEndingDirectorySeparator([System.IO.Path]::GetFullPath($RootPath))
    $resolvedTarget = [System.IO.Path]::TrimEndingDirectorySeparator([System.IO.Path]::GetFullPath($TargetPath))
    $expectedTarget = [System.IO.Path]::TrimEndingDirectorySeparator(
        [System.IO.Path]::GetFullPath((Join-Path $resolvedRoot $safeRelativePath))
    )

    if (-not $resolvedTarget.Equals($expectedTarget, $comparison)) {
        throw "Refusing to remove unexpected $Description path '$resolvedTarget'; expected '$expectedTarget'."
    }

    $rootPrefix = $resolvedRoot
    if (-not $rootPrefix.EndsWith([System.IO.Path]::DirectorySeparatorChar) -and
        -not $rootPrefix.EndsWith([System.IO.Path]::AltDirectorySeparatorChar)) {
        $rootPrefix += [System.IO.Path]::DirectorySeparatorChar
    }
    if (-not $resolvedTarget.StartsWith($rootPrefix, $comparison)) {
        throw "Refusing to remove $Description outside root '$resolvedRoot': $resolvedTarget"
    }

    $rootItem = Get-Item -LiteralPath $resolvedRoot -Force -ErrorAction SilentlyContinue
    if (-not $rootItem -or -not $rootItem.PSIsContainer) {
        throw "Cannot validate $Description because its allowed root is not a directory: $resolvedRoot"
    }

    $pathChain = [System.Collections.Generic.List[string]]::new()
    $currentPath = $resolvedTarget
    while ($true) {
        $pathChain.Add($currentPath)
        if ($currentPath.Equals($resolvedRoot, $comparison)) {
            break
        }

        $parent = [System.IO.Directory]::GetParent($currentPath)
        if (-not $parent) {
            throw "Cannot prove canonical containment for $Description path: $resolvedTarget"
        }
        $currentPath = [System.IO.Path]::TrimEndingDirectorySeparator($parent.FullName)
    }

    for ($index = $pathChain.Count - 1; $index -ge 0; $index--) {
        $path = $pathChain[$index]
        $item = Get-Item -LiteralPath $path -Force -ErrorAction SilentlyContinue
        if (-not $item) {
            continue
        }
        if (($item.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
            throw "Refusing to remove $Description through reparse point: $path"
        }
        if (-not $item.PSIsContainer) {
            throw "Refusing to remove $Description because a path segment is not a directory: $path"
        }
    }

    if (Test-Path -LiteralPath $resolvedTarget -PathType Container) {
        Remove-Item -LiteralPath $resolvedTarget -Recurse -Force
    }
}

function Assert-PublishedPackage {
    param([string] $Original, [string] $Download)
    if ((Get-FileHash -LiteralPath $Original).Hash -eq (Get-FileHash -LiteralPath $Download).Hash) {
        return
    }
    # NuGet.org signs the archive. Only the verified signature may differ.
    $remote = [IO.Compression.ZipFile]::OpenRead($Download)
    try {
        if (!$remote.GetEntry('.signature.p7s')) {
            throw 'Published package hash mismatch.'
        }
        Invoke-ReleaseCommand -FilePath 'dotnet' -Arguments @('nuget', 'verify', $Download, '--all')
        $local = [IO.Compression.ZipFile]::OpenRead($Original)
        try {
            if ($remote.Entries.Count -ne $local.Entries.Count + 1) {
                throw 'Published package entry count mismatch.'
            }
            foreach ($entry in $local.Entries) {
                $other = $remote.GetEntry($entry.FullName)
                if (!$other -or $entry.Length -ne $other.Length) {
                    throw "Published package entry mismatch for $($entry.FullName)."
                }
                $stream = $entry.Open()
                try {
                    $hash = (Get-FileHash -InputStream $stream).Hash
                }
                finally {
                    $stream.Dispose()
                }
                $stream = $other.Open()
                try {
                    if ($hash -ne (Get-FileHash -InputStream $stream).Hash) {
                        throw "Published package hash mismatch for $($entry.FullName)."
                    }
                }
                finally {
                    $stream.Dispose()
                }
            }
        }
        finally {
            $local.Dispose()
        }
    }
    finally {
        $remote.Dispose()
    }
}

function Get-ReleasePackageHash {
    param([string] $PackageDir)
    $files = @(Get-ChildItem -LiteralPath $PackageDir -Filter '*.nupkg' -File | Sort-Object Name)
    if (!$files.Count) {
        throw 'Empty release package set.'
    }
    $rows = foreach ($file in $files) {
        "$($file.Name)=$((Get-FileHash -LiteralPath $file.FullName).Hash)"
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes($rows -join ',')
    return [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
}

function Assert-ReleasePackageHash {
    param([string] $PackageDir)
    if ((Get-ReleasePackageHash $PackageDir) -cne $env:RELEASE_PACKAGE_HASH) {
        throw 'Assembly package hash mismatch.'
    }
}

function Get-ReleaseIdentity {
    param([string] $ManifestPath = (Join-Path $PSScriptRoot 'release-manifest.json'))

    $manifest = Get-ReleaseManifest -ManifestPath $ManifestPath
    $revision = if ($env:RELEASE_REVISION) { [int]$env:RELEASE_REVISION } else { $manifest.versioning.packageRevisionDefault }
    $packages = Get-ReleasePackageVersions -Manifest $manifest -PackageRevision $revision
    $head = Invoke-ReleaseGitValue -RepositoryPath (Get-ReleaseRepoRoot) -Arguments @('rev-parse', 'HEAD')
    if ($env:RELEASE_REVISION -and ($env:GITHUB_SHA -ne $head -or $env:GITHUB_RUN_ID -notmatch '\A[1-9][0-9]*\z')) {
        throw 'Release checkout or run ID does not match the workflow.'
    }
    # Windows and Unix checkouts may use different line endings.
    $content = (Get-Content -LiteralPath (Resolve-ReleasePath $ManifestPath) -Raw -Encoding utf8).Replace("`r`n", "`n")
    $bytes = [Text.Encoding]::UTF8.GetBytes($content)
    [pscustomobject]@{
        Channel = if ($manifest.PSObject.Properties['stableSdlVersion']) { 'Preview' } else { 'Stable' }
        CandidateSha = $head
        RunId = if ($env:RELEASE_REVISION) { $env:GITHUB_RUN_ID } else { 'local' }
        ManifestSha256 = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
        Packages = ($packages | Sort-Object Id | ForEach-Object { "$($_.Id)=$($_.PackageVersion)" }) -join ','
    }
}

function Assert-ReleaseIdentity {
    param($Identity, [string] $ManifestPath)
    $expected = Get-ReleaseIdentity -ManifestPath $ManifestPath
    foreach ($field in $expected.PSObject.Properties.Name) {
        if (!$Identity -or !$Identity.PSObject.Properties[$field] -or
            $Identity.$field -isnot [string] -or $Identity.$field -cne $expected.$field) {
            throw "Release identity mismatch for $field (channel, candidate SHA, manifest, run or packages)."
        }
    }
}

function Get-ReleaseManifest {
    param(
        [string] $ManifestPath = (Join-Path $PSScriptRoot 'release-manifest.json'),
        [ValidateSet('Stable', 'Preview')]
        [string] $SDLChannel = $(if ($env:SDLChannel) { $env:SDLChannel } else { 'Stable' }),
        [switch] $ValidatePins
    )

    $resolved = Resolve-ReleasePath $ManifestPath
    if (-not (Test-Path -LiteralPath $resolved -PathType Leaf)) {
        throw "Release manifest not found: $resolved"
    }

    $manifest = Get-Content -LiteralPath $resolved -Raw -Encoding UTF8 | ConvertFrom-Json -Depth 64
    if ($manifest.PSObject.Properties['stableSdlVersion']) {
        throw 'stableSdlVersion is reserved for the resolved Preview manifest.'
    }
    if (!$ValidatePins -and $SDLChannel -eq 'Stable') {
        return $manifest
    }

    $requiredComponentBaselines = [ordered]@{
        SDL = @{
            sourceRef = '4efb4a0d95e8187a77f2574d197e6843e483c5bf'
            nativeVersion = '3.4.22'
        }
        SDL_image = @{
            sourceRef = '9c8724d8d375b5576571ab1da7dd4ae384406308'
            nativeVersion = '3.4.10'
        }
        SDL_mixer = @{
            sourceRef = '53390b72d605efddbd7385e6fcfcef592e9d82c0'
            nativeVersion = '3.2.6'
        }
        SDL_ttf = @{
            sourceRef = 'a1ce3670aec736ecbf0936c43f2f0cc53aa61e5b'
            nativeVersion = '3.2.2'
        }
        SDL_net = @{
            sourceRef = '1a84a2a6b9663572f77e2eb5348d42845bac0053'
            nativeVersion = '3.2.0'
        }
        SDL_shadercross = @{
            sourceRef = '45ffcfb83004651755c816c196666d0d7456ee63'
            nativeVersion = '3.0.0'
        }
    }
    if ($manifest.components.Count -ne $requiredComponentBaselines.Count) {
        throw 'Unexpected set of native components.'
    }
    foreach ($required in $requiredComponentBaselines.GetEnumerator()) {
        $component = Get-ReleaseComponent -Manifest $manifest -Component $required.Key
        if ($component.sourceRef -isnot [string] -or $component.sourceRef -ne $required.Value.sourceRef -or
            $component.nativeVersion -cne $required.Value.nativeVersion) {
            throw "Invalid Stable SHA or version for $($required.Key)."
        }
        if ($component.PSObject.Properties['sourceTag'] -and $component.sourceTag -cne "release-$($component.nativeVersion)") {
            throw "Invalid Stable tag for $($required.Key)."
        }
    }
    $sdl = Get-ReleaseComponent -Manifest $manifest -Component SDL
    if ($sdl.sourceTag -cne "release-$($sdl.nativeVersion)") {
        throw 'Invalid Stable SDL tag.'
    }
    if ($SDLChannel -eq 'Preview') {
        Set-ReleasePreview -Manifest $manifest -SDL $sdl
    }
    return $manifest
}

function Get-RequiredReleaseToolchains {
    param([Parameter(Mandatory)] $Manifest)

    $requiredToolchains = [ordered]@{
        androidNdkVersion = '28.2.13676358'
        androidCompileSdkVersion = '35'
        androidPlatformArchiveUrl = 'https://dl.google.com/android/repository/platform-35_r02.zip'
        androidPlatformArchiveSha256 = '0988cacad01b38a18a47bac14a0695f246bc76c1b06c0eeb8eb0dc825ab0c8e0'
        androidPlatformJarSha256 = '4566663c3876e022b4fa4ced8c8697c4ab1688267f090114fd92d027b32e619b'
        androidBridgeJarSha256 = '50ba4bfa384f74f44a3b43e8c29a3d2b6e6e15881353075ce94b188126f9aa17'
        androidBridgeJavaRelease = '11'
        androidBridgeSetupJavaVersion = '11.0.32+9'
        androidBridgeJavacVersion = '11.0.32'
        androidBuildToolsVersion = '35.0.0'
        bundletoolVersion = '1.18.3'
        bundletoolSha256 = 'a099cfa1543f55593bc2ed16a70a7c67fe54b1747bb7301f37fdfd6d91028e29'
        android16KbSystemImage = 'system-images;android-35;google_apis_ps16k;x86_64'
        appleXcodeVersion = '26.6'
        appleXcodeBuild = '17F113'
        appleDotnetSdkVersion = '10.0.302'
        appleDotnetWorkloadVersion = '10.0.302.1'
    }
    if ($Manifest.PSObject.Properties['stableSdlVersion']) {
        $pins = Get-PreviewAndroidBridgePins
        foreach ($key in $pins.Keys) {
            $requiredToolchains[$key] = $pins[$key]
        }
    }
    return $requiredToolchains
}

function Get-PreviewAndroidBridgePins {
    return @{
        androidCompileSdkVersion = '36'
        androidPlatformArchiveUrl = 'https://dl.google.com/android/repository/platform-36_r02.zip'
        androidPlatformArchiveSha256 = '37607369a28c5b640b3a7998868d45898ebcb777565a0e85f9acf36f29631d2e'
        androidPlatformJarSha256 = 'd9eb9da824d9e247a352f570f01e1169e725b2954bca9e283a71786c59b59f9a'
        androidBridgeJarSha256 = 'b86b26f77f5ac9bf9a37a6e7e35890654742a305cb4bb530a72aa422d5f8b546'
    }
}

function Set-ReleasePreview {
    param($Manifest, $SDL)

    $preview = $Manifest.preview
    if ($preview.releases -isnot [array] -or !$preview.releases.Count) {
        throw 'No Preview release reserved.'
    }

    # Start above all recorded Stable revisions for this native version.
    $highest = @{}
    $packages = @{}
    foreach ($override in $Manifest.versioning.componentPackageRevisionOverrides.PSObject.Properties) {
        foreach ($item in $override.Value.PSObject.Properties) {
            if ($item.Value -isnot [long] -or $item.Value -lt 0 -or $item.Value -gt [int]::MaxValue) {
                throw "Invalid Stable revision for $($item.Name)."
            }
            $highest[$item.Name] = [Math]::Max([long]$highest[$item.Name], $item.Value)
        }
    }

    foreach ($row in Get-ReleasePackageVersions -Manifest $Manifest -PackageRevision 0) {
        $packages.Add($row.Id, $row)
        if (!$highest.ContainsKey($row.VersionComponent)) {
            $highest[$row.VersionComponent] = $row.PackageRevision
        }
    }

    if ($preview.occupied -isnot [array]) {
        throw 'Expected an array of occupied package identities.'
    }
    $occupied = @{}
    $occupiedRevisions = @{}
    foreach ($item in $preview.occupied) {
        $row = $packages[$item.id]
        if (!$row -or $item.id -isnot [string] -or $item.version -isnot [string] -or
            $item.version -cnotmatch '\A[0-9]+(?:\.[0-9]+){2,3}(?:-[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*)?(?:\+[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*)?\z') {
            throw 'Invalid occupied package identity.'
        }
        $version = Get-ReleaseNormalizedNuGetVersion -PackageVersion $item.version
        $occupied.Add("$($item.id)/$version", $true)
        $core = [version]($version.Split('-')[0])
        if ($core.ToString(3) -eq $row.NativeVersion) {
            $occupiedRevisions["$($row.VersionComponent)/$($core.Revision)"] = $true
        }
    }

    $byTag = @{}
    $bridgePins = Get-PreviewAndroidBridgePins
    foreach ($entry in $preview.releases) {
        if ($entry.tag -isnot [string] -or $entry.tag -cnotmatch '\Apreview-(3\.(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*))\z' -or
            [version]$Matches[1] -lt [version]'3.5.2') {
            throw 'Invalid Preview SDL tag.'
        }
        $native = $Matches[1]
        $pin = $preview.pins.PSObject.Properties[$entry.tag]
        if (!$pin -or $pin.Name -cne $entry.tag -or $pin.Value -isnot [string] -or
            $entry.sourceRef -isnot [string] -or $entry.sourceRef -notmatch '\A[0-9a-f]{40}\z' -or
            $entry.sourceRef -eq ('0' * 40) -or $entry.sourceRef -ne $pin.Value) {
            throw "Invalid SHA for $($entry.tag)."
        }
        $previous = $byTag[$entry.tag]
        $number = 1
        if ($previous) {
            $number = $previous.number + 1
        }
        if ($entry.number -isnot [long] -or $entry.number -ne $number) {
            throw "Expected Preview number $number for $($entry.tag)."
        }
        if (@($entry.PSObject.Properties.Name).Count -ne (4 + $bridgePins.Count)) {
            throw 'Unexpected Preview fields. Use one revision per component.'
        }
        if (@($entry.revisions.PSObject.Properties).Count -ne $Manifest.components.Count - 1) {
            throw 'Expected one revision per add-on.'
        }
        foreach ($component in $Manifest.components) {
            $id = $component.id
            if ($id -eq 'SDL') {
                continue
            }
            if ($previous) {
                $expected = $previous.revisions.$id
            }
            else {
                # Replay reservations in order. Later occupied revisions do not move earlier ones.
                $expected = $highest[$id] + 1
                while ($occupiedRevisions.ContainsKey("$id/$expected")) {
                    $expected++
                }
            }
            $revision = $entry.revisions.PSObject.Properties[$id]
            if (!$revision -or $revision.Value -isnot [long] -or $revision.Value -ne $expected -or $expected -gt [int]::MaxValue) {
                throw "Expected $id revision $expected for $($entry.tag)."
            }
            if (!$previous) {
                $highest[$id] = $expected
            }
        }
        foreach ($row in $packages.Values) {
            if ($row.VersionComponent -eq 'SDL' -and $occupied.ContainsKey("$($row.Id)/$native-preview.$number")) {
                throw "Occupied Preview version for $($row.Id)."
            }
        }
        $byTag[$entry.tag] = $entry
    }

    foreach ($key in $bridgePins.Keys) {
        if ($entry.$key -isnot [string] -or $entry.$key -cne $bridgePins[$key]) {
            throw "Invalid Preview Android bridge pin: $key."
        }
        $Manifest.toolchains.$key = $entry.$key
    }

    $net = Get-ReleaseComponent -Manifest $Manifest -Component SDL_net
    if ($preview.netRepository -isnot [string] -or $preview.netRepository -cne 'https://github.com/edwardgushchin/SDL_net') {
        throw 'Expected the SDL_net fork for Preview.'
    }
    $net.repository = $preview.netRepository
    $Manifest | Add-Member -NotePropertyName stableSdlVersion -NotePropertyValue $SDL.nativeVersion
    $SDL.nativeVersion = $native
    $SDL.sourceTag = $entry.tag
    $SDL.sourceRef = $entry.sourceRef
    if (@($SDL.cmakeArgs -match '^-DSDL_REVISION=').Count -ne 1) {
        throw 'Expected a single SDL revision argument.'
    }
    $SDL.cmakeArgs = @($SDL.cmakeArgs -replace '^-DSDL_REVISION=.*$', "-DSDL_REVISION=SDL-$native-$($entry.tag)")
}

function Get-ReleaseComponent {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [string] $Component
    )

    $match = @($Manifest.components | Where-Object { $_.id -eq $Component })
    if ($match.Count -ne 1) {
        throw "Component '$Component' was not found in release manifest."
    }

    return $match[0]
}

function Get-ReleaseRid {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [string] $Rid
    )

    $match = @($Manifest.rids | Where-Object { $_.rid -eq $Rid })
    if ($match.Count -ne 1) {
        throw "RID '$Rid' was not found in release manifest."
    }

    return $match[0]
}

function Get-ReleaseHostOs {
    if ($IsWindows) { return 'windows' }
    if ($IsLinux) { return 'linux' }
    if ($IsMacOS) { return 'macos' }
    throw "Unsupported host OS."
}

function Get-ReleaseHostArch {
    $arch = [System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString().ToLowerInvariant()
    switch ($arch) {
        'x64' { return 'x64' }
        'arm64' { return 'arm64' }
        default { throw "Unsupported host architecture: $arch" }
    }
}

function Assert-ReleaseRidHost {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo,

        [switch] $AllowCrossCompile
    )

    $hostOs = Get-ReleaseHostOs
    $hostArch = Get-ReleaseHostArch

    if ($RidInfo.os -eq 'android') {
        if ($hostOs -notin @('windows', 'linux', 'macos')) {
            throw "RID '$($RidInfo.rid)' requires a Windows, Linux, or macOS host with Android SDK/NDK, current host is $hostOs."
        }

        return
    }

    if ($RidInfo.os -in @('ios', 'tvos')) {
        if ($hostOs -ne 'macos') {
            throw "RID '$($RidInfo.rid)' requires a macOS host with Xcode, current host is $hostOs."
        }

        return
    }

    if ($RidInfo.os -ne $hostOs) {
        throw "RID '$($RidInfo.rid)' requires $($RidInfo.os) host, current host is $hostOs."
    }

    if (-not $AllowCrossCompile -and $RidInfo.arch -ne $hostArch) {
        throw "RID '$($RidInfo.rid)' requires $($RidInfo.arch) host architecture, current host is $hostArch. Pass -AllowCrossCompile only when the local toolchain is configured for this target."
    }
}

function Get-ReleaseOsArtifactKey {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo
    )

    switch ($RidInfo.os) {
        'windows' { return 'windows' }
        'linux' { return 'linux' }
        'macos' { return 'macos' }
        'android' { return 'android' }
        'ios' { return 'ios' }
        'tvos' { return 'tvos' }
        default { throw "Unsupported RID OS '$($RidInfo.os)'." }
    }
}

function Get-ReleasePackageVersion {
    param(
        [Parameter(Mandatory)]
        [string] $NativeVersion,

        [Parameter(Mandatory)]
        [int] $PackageRevision,

        [string] $Pattern = '{nativeVersion}.{packageRevision}'
    )

    if ($PackageRevision -lt 0) {
        throw "PackageRevision must be zero or greater."
    }

    if (-not $Pattern -or -not $Pattern.Contains('{nativeVersion}') -or -not $Pattern.Contains('{packageRevision}')) {
        throw "Package version pattern must contain '{nativeVersion}' and '{packageRevision}': $Pattern"
    }

    return $Pattern.Replace('{nativeVersion}', $NativeVersion).Replace('{packageRevision}', $PackageRevision.ToString([System.Globalization.CultureInfo]::InvariantCulture))
}

function Get-ReleaseNormalizedNuGetVersion {
    param(
        [Parameter(Mandatory)]
        [string] $PackageVersion
    )

    $version = $PackageVersion.Trim()
    if ([string]::IsNullOrWhiteSpace($version)) {
        throw "PackageVersion must not be empty."
    }

    $metadataIndex = $version.IndexOf('+')
    if ($metadataIndex -ge 0) {
        $version = $version.Substring(0, $metadataIndex)
    }

    $suffix = ''
    $suffixIndex = $version.IndexOf('-')
    if ($suffixIndex -ge 0) {
        $suffix = $version.Substring($suffixIndex)
        $version = $version.Substring(0, $suffixIndex)
    }

    $parts = @($version.Split('.'))
    for ($i = 0; $i -lt $parts.Count; $i++) {
        if ($parts[$i] -notmatch '\A[0-9]+\z') {
            throw "Invalid NuGet version: $PackageVersion"
        }
        $parts[$i] = ([int]$parts[$i]).ToString()
    }
    $version = $parts -join '.'
    if ($parts.Count -eq 4 -and $parts[3] -eq '0') {
        $version = "$($parts[0]).$($parts[1]).$($parts[2])"
    }

    return "$version$suffix"
}

function Get-ReleaseNuGetPackageFileName {
    param(
        [Parameter(Mandatory)]
        [object] $Package
    )

    if (-not $Package.PSObject.Properties.Name.Contains('Id') -or [string]::IsNullOrWhiteSpace([string] $Package.Id)) {
        throw "Package row must contain Id."
    }
    if (-not $Package.PSObject.Properties.Name.Contains('PackageVersion') -or [string]::IsNullOrWhiteSpace([string] $Package.PackageVersion)) {
        throw "Package row must contain PackageVersion."
    }

    $normalizedVersion = Get-ReleaseNormalizedNuGetVersion -PackageVersion $Package.PackageVersion
    return "$($Package.Id).$normalizedVersion.nupkg"
}

function Get-ReleaseNuGetPackagePath {
    param(
        [Parameter(Mandatory)]
        [string] $PackageDir,

        [Parameter(Mandatory)]
        [object] $Package
    )

    return Join-Path $PackageDir (Get-ReleaseNuGetPackageFileName -Package $Package)
}

function Get-ReleaseNativePackagePlatforms {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest
    )

    if ($Manifest.PSObject.Properties.Name.Contains('nativePackagePlatforms')) {
        return @($Manifest.nativePackagePlatforms)
    }

    return @([pscustomobject]@{
        id = 'All'
        suffix = ''
        rids = @($Manifest.rids | ForEach-Object { $_.rid })
    })
}

function Get-ReleaseNativePackageId {
    param(
        [Parameter(Mandatory)]
        [object] $Component,

        [Parameter(Mandatory)]
        [object] $Platform
    )

    if ($Platform.PSObject.Properties.Name.Contains('packageId') -and $Platform.packageId) {
        $componentSuffix = ''
        if ($Component.PSObject.Properties.Name.Contains('packageNameSuffix') -and $Component.packageNameSuffix) {
            $componentSuffix = [string] $Component.packageNameSuffix
        }

        if ([string]::IsNullOrWhiteSpace($componentSuffix)) {
            return [string] $Platform.packageId
        }

        return "$($Platform.packageId).$componentSuffix"
    }

    $suffix = if ($Platform.suffix) { ".$($Platform.suffix)" } else { '' }
    return "$($Component.packageId)$suffix"
}

function Get-ReleaseNativePackageProject {
    param(
        [Parameter(Mandatory)]
        [object] $Component,

        [Parameter(Mandatory)]
        [object] $Platform
    )

    if ($Platform.PSObject.Properties.Name.Contains('packageProjectOverrides') -and $Platform.packageProjectOverrides) {
        $override = $Platform.packageProjectOverrides.PSObject.Properties[$Component.id]
        if ($override -and $override.Value) {
            return [string] $override.Value
        }
    }

    $packageId = Get-ReleaseNativePackageId -Component $Component -Platform $Platform
    return "SDL3-CS.NativePackages/$packageId/$packageId.csproj"
}

function Get-ReleaseNativePackagePlatformForRid {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [string] $Rid
    )

    $matches = @(Get-ReleaseNativePackagePlatforms -Manifest $Manifest | Where-Object {
        @($_.rids) -contains $Rid
    })

    if ($matches.Count -ne 1) {
        throw "RID '$Rid' must belong to exactly one native package platform, got $($matches.Count)."
    }

    return $matches[0]
}

function Get-ReleaseNativePackageProjectForRid {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [object] $Component,

        [Parameter(Mandatory)]
        [string] $Rid
    )

    $platform = Get-ReleaseNativePackagePlatformForRid -Manifest $Manifest -Rid $Rid
    return Get-ReleaseNativePackageProject -Component $Component -Platform $platform
}

function Get-ReleaseNativePackageIdForRid {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [object] $Component,

        [Parameter(Mandatory)]
        [string] $Rid
    )

    $platform = Get-ReleaseNativePackagePlatformForRid -Manifest $Manifest -Rid $Rid
    return Get-ReleaseNativePackageId -Component $Component -Platform $platform
}

function Get-ReleaseComponentPackageRevision {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [string] $ComponentId,

        [Parameter(Mandatory)]
        [int] $ReleaseRevision
    )

    if ($ReleaseRevision -lt 0) {
        throw "ReleaseRevision must be zero or greater."
    }

    $effectiveRevision = $ReleaseRevision
    if (-not $Manifest.PSObject.Properties.Name.Contains('versioning') -or
        -not $Manifest.versioning.PSObject.Properties.Name.Contains('componentPackageRevisionOverrides')) {
        return $effectiveRevision
    }

    $releaseKey = $ReleaseRevision.ToString([System.Globalization.CultureInfo]::InvariantCulture)
    $releaseOverride = $Manifest.versioning.componentPackageRevisionOverrides.PSObject.Properties[$releaseKey]
    if (-not $releaseOverride) {
        return $effectiveRevision
    }

    $componentOverride = $releaseOverride.Value.PSObject.Properties[$ComponentId]
    if ($componentOverride) {
        $effectiveRevision = [int] $componentOverride.Value
        if ($effectiveRevision -lt 0) {
            throw "Component package revision override for release '$releaseKey', component '$ComponentId' must be zero or greater."
        }
    }

    return $effectiveRevision
}

function Get-ReleasePackageVersions {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [int] $PackageRevision
    )

    $rows = New-Object System.Collections.Generic.List[object]
    $pattern = '{nativeVersion}.{packageRevision}'
    if ($Manifest.PSObject.Properties.Name.Contains('versioning') -and
        $Manifest.versioning.PSObject.Properties.Name.Contains('packageVersionPattern') -and
        $Manifest.versioning.packageVersionPattern) {
        $pattern = $Manifest.versioning.packageVersionPattern
    }

    foreach ($managed in $Manifest.managedPackages) {
        $component = Get-ReleaseComponent -Manifest $Manifest -Component $managed.versionComponent
        $effectivePackageRevision = Get-ReleaseComponentPackageRevision `
            -Manifest $Manifest `
            -ComponentId $component.id `
            -ReleaseRevision $PackageRevision
        $rows.Add([pscustomobject]@{
            Id = $managed.id
            Project = $managed.project
            VersionComponent = $component.id
            NativeVersion = $component.nativeVersion
            ReleaseRevision = $PackageRevision
            PackageRevision = $effectivePackageRevision
            PackageVersion = Get-ReleasePackageVersion -NativeVersion $component.nativeVersion -PackageRevision $effectivePackageRevision -Pattern $pattern
            Kind = 'managed'
        })
    }

    $nativePackagePlatforms = Get-ReleaseNativePackagePlatforms -Manifest $Manifest
    foreach ($component in $Manifest.components) {
        $effectivePackageRevision = Get-ReleaseComponentPackageRevision `
            -Manifest $Manifest `
            -ComponentId $component.id `
            -ReleaseRevision $PackageRevision
        foreach ($platform in $nativePackagePlatforms) {
            $id = Get-ReleaseNativePackageId -Component $component -Platform $platform
            $project = Get-ReleaseNativePackageProject -Component $component -Platform $platform
            $rows.Add([pscustomobject]@{
                Id = $id
                Project = $project
                VersionComponent = $component.id
                NativeVersion = $component.nativeVersion
                ReleaseRevision = $PackageRevision
                PackageRevision = $effectivePackageRevision
                PackageVersion = Get-ReleasePackageVersion -NativeVersion $component.nativeVersion -PackageRevision $effectivePackageRevision -Pattern $pattern
                Kind = 'native'
                NativePackageBaseId = $platform.packageId
                NativePackagePlatform = $platform.id
                NativeArtifactProject = $project
                ExpectedProjectPackageId = $id
                Rids = @($platform.rids)
            })
        }
    }

    if ($Manifest.PSObject.Properties['stableSdlVersion']) {
        if ($PackageRevision -ne 0) {
            throw 'Preview uses reserved revisions. PackageRevision must be zero.'
        }
        $entry = $Manifest.preview.releases[-1]
        foreach ($row in $rows) {
            $row.PackageRevision = 0
            $row.PackageVersion = $row.NativeVersion
            if ($row.VersionComponent -ne 'SDL') {
                $row.PackageRevision = $entry.revisions.($row.VersionComponent)
                $row.PackageVersion += ".$($row.PackageRevision)"
            }
            $row.PackageVersion += "-preview.$($entry.number)"
        }
    }
    return $rows
}

function Get-ReleaseToolPath {
    param(
        [Parameter(Mandatory)]
        [string] $Name,

        [string] $EnvironmentVariable,

        [string[]] $WindowsCandidates = @()
    )

    if ($EnvironmentVariable -and [Environment]::GetEnvironmentVariable($EnvironmentVariable)) {
        $candidate = [Environment]::GetEnvironmentVariable($EnvironmentVariable)
        if (Test-Path -LiteralPath $candidate -PathType Leaf) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }

        throw "$EnvironmentVariable points to a missing file: $candidate"
    }

    $command = Get-Command $Name -ErrorAction SilentlyContinue
    if ($command) {
        return $command.Source
    }

    if ($IsWindows) {
        foreach ($candidate in $WindowsCandidates) {
            $expanded = [Environment]::ExpandEnvironmentVariables($candidate)
            if (Test-Path -LiteralPath $expanded -PathType Leaf) {
                return (Resolve-Path -LiteralPath $expanded).Path
            }
        }
    }

    return $null
}

function Get-ReleaseFirstToolPath {
    param(
        [Parameter(Mandatory)]
        [string[]] $Names
    )

    foreach ($name in $Names) {
        $path = Get-ReleaseToolPath -Name $name
        if ($path) {
            return $path
        }
    }

    return $null
}

function Get-ReleaseCMakePath {
    $candidates = @(
        '%ProgramFiles%\CMake\bin\cmake.exe',
        '%LocalAppData%\Programs\CMake\bin\cmake.exe',
        '%ProgramFiles(x86)%\Microsoft Visual Studio\2022\BuildTools\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe',
        '%ProgramFiles%\Microsoft Visual Studio\2022\Community\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe',
        '%ProgramFiles%\Microsoft Visual Studio\2022\Professional\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe',
        '%ProgramFiles%\Microsoft Visual Studio\2022\Enterprise\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe'
    )

    return Get-ReleaseToolPath -Name 'cmake' -EnvironmentVariable 'CMAKE_EXE' -WindowsCandidates $candidates
}

function Get-ReleaseNinjaPath {
    return Get-ReleaseToolPath -Name 'ninja' -EnvironmentVariable 'NINJA_EXE'
}

function Get-ReleaseNasmPath {
    $repoRoot = Get-ReleaseRepoRoot
    $candidates = @(
        '%ProgramFiles%\NASM\nasm.exe',
        '%ProgramFiles(x86)%\NASM\nasm.exe',
        (Join-Path $repoRoot 'artifacts\tools\nasm-3.01\nasm-3.01\nasm.exe')
    )

    return Get-ReleaseToolPath -Name 'nasm' -EnvironmentVariable 'NASM_EXE' -WindowsCandidates $candidates
}

function Get-ReleasePerlPath {
    $candidates = @(
        'C:\Strawberry\perl\bin\perl.exe',
        '%ProgramFiles%\Strawberry Perl\perl\bin\perl.exe',
        '%ProgramFiles(x86)%\Strawberry Perl\perl\bin\perl.exe'
    )

    return Get-ReleaseToolPath -Name 'perl' -EnvironmentVariable 'PERL_EXE' -WindowsCandidates $candidates
}

function Assert-ReleaseCMake {
    $cmake = Get-ReleaseCMakePath
    if (-not $cmake) {
        throw "CMake was not found. Install CMake or set CMAKE_EXE to cmake.exe before running native release builds."
    }

    return $cmake
}

function Assert-ReleaseNinja {
    $ninja = Get-ReleaseNinjaPath
    if (-not $ninja) {
        throw "Ninja was not found. Install Ninja or set NINJA_EXE before running Android native release builds on Windows."
    }

    return $ninja
}

function Assert-ReleaseNasm {
    $nasm = Get-ReleaseNasmPath
    if (-not $nasm) {
        throw "NASM was not found. Install NASM, set NASM_EXE, or bootstrap artifacts/tools/nasm-3.01 before building components that use vendored assembly dependencies."
    }

    return $nasm
}

function Assert-ReleasePerl {
    $perl = Get-ReleasePerlPath
    if (-not $perl) {
        throw "Perl was not found. Install Strawberry Perl or set PERL_EXE before building components that use vendored dependencies requiring Perl."
    }

    return $perl
}

function Get-ReleaseAndroidNdkExpectedVersion {
    param(
        [AllowNull()]
        [object] $Manifest
    )

    if ($null -eq $Manifest) {
        $Manifest = Get-ReleaseManifest
    }

    if (-not $Manifest.PSObject.Properties.Name.Contains('toolchains') -or
        $null -eq $Manifest.toolchains -or
        -not $Manifest.toolchains.PSObject.Properties.Name.Contains('androidNdkVersion')) {
        throw 'Release manifest must declare toolchains.androidNdkVersion.'
    }

    $version = [string]$Manifest.toolchains.androidNdkVersion
    if ($version -notmatch '^\d+\.\d+\.\d+$') {
        throw "Release manifest toolchains.androidNdkVersion is not an exact stable SDK revision: '$version'."
    }

    return $version
}

function Get-ReleaseAndroidNdkVersion {
    param(
        [Parameter(Mandatory)]
        [string] $NdkPath
    )

    $sourceProperties = Join-Path $NdkPath 'source.properties'
    if (-not (Test-Path -LiteralPath $sourceProperties -PathType Leaf)) {
        return $null
    }

    $revisionLines = @(Get-Content -LiteralPath $sourceProperties -Encoding UTF8 | Where-Object {
        $_ -match '^\s*Pkg\.Revision\s*=\s*(\S+)\s*$'
    })
    if ($revisionLines.Count -ne 1) {
        return $null
    }

    $revisionMatch = [regex]::Match($revisionLines[0], '^\s*Pkg\.Revision\s*=\s*(\S+)\s*$')
    if (-not $revisionMatch.Success) {
        return $null
    }

    return $revisionMatch.Groups[1].Value
}

function Test-ReleaseAndroidNdkCandidate {
    param(
        [Parameter(Mandatory)]
        [string] $Path,

        [Parameter(Mandatory)]
        [string] $ExpectedVersion
    )

    if (-not (Test-Path -LiteralPath $Path -PathType Container)) {
        return $false
    }

    $toolchain = Join-Path $Path 'build/cmake/android.toolchain.cmake'
    if (-not (Test-Path -LiteralPath $toolchain -PathType Leaf)) {
        return $false
    }

    $actualVersion = Get-ReleaseAndroidNdkVersion -NdkPath $Path
    return $actualVersion -eq $ExpectedVersion
}

function Get-ReleaseAndroidNdkPath {
    param(
        [AllowNull()]
        [object] $Manifest
    )

    $expectedVersion = Get-ReleaseAndroidNdkExpectedVersion -Manifest $Manifest
    $candidates = New-Object System.Collections.Generic.List[string]

    foreach ($environmentVariable in @('ANDROID_NDK_HOME', 'ANDROID_NDK_ROOT')) {
        $candidate = [Environment]::GetEnvironmentVariable($environmentVariable)
        if (-not [string]::IsNullOrWhiteSpace($candidate)) {
            $candidates.Add($candidate)
        }
    }

    foreach ($environmentVariable in @('ANDROID_HOME', 'ANDROID_SDK_ROOT')) {
        $androidHome = [Environment]::GetEnvironmentVariable($environmentVariable)
        if (-not [string]::IsNullOrWhiteSpace($androidHome)) {
            $candidates.Add((Join-Path $androidHome "ndk/$expectedVersion"))
        }
    }

    foreach ($candidate in @($candidates | Select-Object -Unique)) {
        if (Test-ReleaseAndroidNdkCandidate -Path $candidate -ExpectedVersion $expectedVersion) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }

    return $null
}

function Assert-ReleaseAndroidNdk {
    param(
        [AllowNull()]
        [object] $Manifest
    )

    $expectedVersion = Get-ReleaseAndroidNdkExpectedVersion -Manifest $Manifest
    $ndk = Get-ReleaseAndroidNdkPath -Manifest $Manifest
    if (-not $ndk) {
        throw "Android NDK $expectedVersion was not found. Install the exact SDK package 'ndk;$expectedVersion' under ANDROID_HOME/ndk or point ANDROID_NDK_HOME/ANDROID_NDK_ROOT to that exact revision."
    }

    $actualVersion = Get-ReleaseAndroidNdkVersion -NdkPath $ndk
    if ($actualVersion -ne $expectedVersion) {
        throw "Android NDK revision mismatch at '$ndk': expected $expectedVersion, got '$actualVersion'."
    }

    return $ndk
}

function Get-ReleaseVisualStudioPath {
    if (-not $IsWindows) {
        return $null
    }

    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (-not (Test-Path -LiteralPath $vswhere -PathType Leaf)) {
        return $null
    }

    $path = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
    if ($LASTEXITCODE -ne 0 -or -not $path) {
        return $null
    }

    return $path
}

function Get-ReleaseVisualStudioCMakeGenerator {
    $fallbackGenerator = 'Visual Studio 17 2022'

    if (-not $IsWindows) {
        return $fallbackGenerator
    }

    $vs = Get-ReleaseVisualStudioPath
    if (-not $vs) {
        return $fallbackGenerator
    }

    if ($vs -match 'Microsoft Visual Studio[\\/](?<major>\d+)[\\/]') {
        switch ($Matches.major) {
            '18' { return 'Visual Studio 18 2026' }
            '17' { return 'Visual Studio 17 2022' }
        }
    }

    return $fallbackGenerator
}

function Get-ReleaseVisualStudioHostToolset {
    $hostArch = Get-ReleaseHostArch
    switch ($hostArch) {
        'x64' { return 'Hostx64' }
        'arm64' { return 'Hostarm64' }
        default { throw "Unsupported Visual Studio host architecture: $hostArch" }
    }
}

function Get-ReleaseVisualStudioTargetToolset {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo
    )

    switch ($RidInfo.vsArchitecture) {
        'Win32' { return 'x86' }
        'x64' { return 'x64' }
        'ARM64' { return 'arm64' }
        default { throw "Unsupported Visual Studio target architecture: $($RidInfo.vsArchitecture)" }
    }
}

function Get-ReleaseVisualStudioCompilerPath {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo
    )

    if (-not $IsWindows) {
        return $null
    }

    $vs = Get-ReleaseVisualStudioPath
    if (-not $vs) {
        return $null
    }

    $msvcRoot = Join-Path $vs 'VC\Tools\MSVC'
    if (-not (Test-Path -LiteralPath $msvcRoot -PathType Container)) {
        return $null
    }

    $hostToolset = Get-ReleaseVisualStudioHostToolset
    $targetToolset = Get-ReleaseVisualStudioTargetToolset -RidInfo $RidInfo
    $toolsetVersions = @(Get-ChildItem -LiteralPath $msvcRoot -Directory | Sort-Object Name -Descending)
    foreach ($toolsetVersion in $toolsetVersions) {
        $compilerPath = Join-Path $toolsetVersion.FullName "bin\$hostToolset\$targetToolset\cl.exe"
        if (Test-Path -LiteralPath $compilerPath -PathType Leaf) {
            return $compilerPath
        }
    }

    return $null
}

function Assert-ReleaseVisualStudio {
    $vs = Get-ReleaseVisualStudioPath
    if (-not $vs) {
        throw "Visual Studio Build Tools with MSBuild were not found. Install Visual Studio Build Tools 2022 with the C++ workload for Windows native release builds."
    }

    return $vs
}

function Assert-ReleaseVisualStudioCompiler {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo
    )

    $compilerPath = Get-ReleaseVisualStudioCompilerPath -RidInfo $RidInfo
    if (-not $compilerPath) {
        $hostToolset = Get-ReleaseVisualStudioHostToolset
        $targetToolset = Get-ReleaseVisualStudioTargetToolset -RidInfo $RidInfo
        throw "Visual Studio C++ compiler for RID '$($RidInfo.rid)' was not found. Expected a $hostToolset\\$targetToolset\\cl.exe toolchain under Visual Studio Build Tools."
    }

    return $compilerPath
}

function Get-ReleaseUnixBuildTools {
    if ($IsWindows) {
        return $null
    }

    $tools = [ordered]@{
        CCompiler = Get-ReleaseFirstToolPath -Names @('cc', 'clang', 'gcc')
        CxxCompiler = Get-ReleaseFirstToolPath -Names @('c++', 'clang++', 'g++')
        Make = Get-ReleaseToolPath -Name 'make'
        Shell = Get-ReleaseToolPath -Name 'sh'
        PkgConfig = Get-ReleaseToolPath -Name 'pkg-config'
        Bison = Get-ReleaseToolPath -Name 'bison'
        NASM = Get-ReleaseToolPath -Name 'nasm'
        Patchelf = Get-ReleaseToolPath -Name 'patchelf'
        InstallNameTool = Get-ReleaseToolPath -Name 'install_name_tool'
    }

    return [pscustomobject]$tools
}

function Test-ReleasePerlModule {
    param(
        [Parameter(Mandatory)]
        [string] $Module
    )

    $perl = Get-ReleaseToolPath -Name 'perl'
    if (-not $perl) {
        return $false
    }

    & $perl "-M$Module" -e '1' *> $null
    return $LASTEXITCODE -eq 0
}

function Assert-ReleaseUnixBuildTools {
    param(
        [Parameter(Mandatory)]
        [object] $RidInfo
    )

    if ($RidInfo.os -eq 'windows') {
        return $null
    }

    $tools = Get-ReleaseUnixBuildTools
    $errors = New-Object System.Collections.Generic.List[string]

    if (-not $tools.CCompiler) { $errors.Add("C compiler was not found. Install clang/gcc or Xcode command line tools for RID '$($RidInfo.rid)'.") }
    if (-not $tools.CxxCompiler) { $errors.Add("C++ compiler was not found. Install clang++/g++ or Xcode command line tools for RID '$($RidInfo.rid)'.") }
    if (-not $tools.Make) { $errors.Add("make was not found. Install build-essential/make or Xcode command line tools for RID '$($RidInfo.rid)'.") }
    if (-not $tools.Shell) { $errors.Add("sh was not found. A POSIX shell is required for RID '$($RidInfo.rid)'.") }
    if (-not $tools.Bison) { $errors.Add("bison was not found. SDL_shadercross runtime build uses vkd3d and requires bison for RID '$($RidInfo.rid)'.") }

    if ($RidInfo.os -eq 'linux') {
        if (-not $tools.PkgConfig) { $errors.Add("pkg-config was not found. Install pkg-config for Linux native dependency discovery.") }
        if (-not $tools.NASM) { $errors.Add("nasm was not found. Install nasm for vendored SDL_image/libaom Linux builds.") }
        if (-not $tools.Patchelf) { $errors.Add("patchelf was not found. SDL_shadercross runtime install uses patchelf to set Linux RPATH.") }
        if (-not (Test-ReleasePerlModule -Module 'JSON')) { $errors.Add("Perl module JSON was not found. Install libjson-perl for SDL_shadercross/vkd3d Linux builds.") }
    }
    elseif ($RidInfo.os -eq 'android') {
        if (-not $tools.NASM) { $errors.Add("nasm was not found. Install nasm for vendored SDL_image/libaom Android builds.") }
        try {
            Assert-ReleaseAndroidNdk | Out-Null
        }
        catch {
            $errors.Add($_.Exception.Message)
        }
    }
    elseif ($RidInfo.os -in @('macos', 'ios', 'tvos')) {
        if (-not $tools.InstallNameTool) { $errors.Add("install_name_tool was not found. Install Xcode command line tools for macOS runtime RPATH updates.") }
        if (-not (Test-ReleasePerlModule -Module 'JSON')) { $errors.Add("Perl module JSON was not found. Install JSON with cpanm for SDL_shadercross/vkd3d Apple builds.") }
    }
    else {
        $errors.Add("Unsupported Unix RID OS '$($RidInfo.os)'.")
    }

    if ($errors.Count -gt 0) {
        throw "Unix build tool preflight failed with $($errors.Count) error(s): $($errors -join '; ')"
    }

    return $tools
}

function Invoke-ReleaseGitValue {
    param(
        [Parameter(Mandatory)]
        [string] $RepositoryPath,

        [Parameter(Mandatory)]
        [string[]] $Arguments
    )

    $output = & git -C $RepositoryPath @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "git -C $RepositoryPath $($Arguments -join ' ') failed with exit code $LASTEXITCODE"
    }

    return ($output | Out-String).Trim()
}

function Get-ReleaseGitDirtyCount {
    param(
        [Parameter(Mandatory)]
        [string] $RepositoryPath
    )

    $status = Invoke-ReleaseGitValue -RepositoryPath $RepositoryPath -Arguments @('status', '--porcelain', '--untracked-files=no')
    if (-not $status) {
        return 0
    }

    return @($status -split '\r?\n').Count
}

function Get-ReleaseNativeReceiptPath {
    param(
        [Parameter(Mandatory)]
        [object] $Manifest,

        [Parameter(Mandatory)]
        [string] $Component,

        [Parameter(Mandatory)]
        [string] $Rid
    )

    return (Join-Path (Resolve-ReleasePath $Manifest.artifactsRoot) "receipts/$Component/$Rid.json")
}

function Invoke-ReleaseCommand {
    param(
        [Parameter(Mandatory)]
        [string] $FilePath,

        [Parameter()]
        [string[]] $Arguments = @(),

        [Parameter()]
        [string] $WorkingDirectory = (Get-ReleaseRepoRoot),

        [switch] $DryRun
    )

    $rendered = "$FilePath $($Arguments -join ' ')"
    if ($env:NUGET_API_KEY) {
        $rendered = $rendered.Replace($env:NUGET_API_KEY, '<NUGET_API_KEY>')
    }
    if ($DryRun) {
        Write-Host "[dry-run] $rendered"
        return
    }

    Push-Location $WorkingDirectory
    try {
        & $FilePath @Arguments
        if ($LASTEXITCODE -ne 0) {
            throw "Command failed with exit code $LASTEXITCODE`: $rendered"
        }
    }
    finally {
        Pop-Location
    }
}

function Get-ReleaseFilesByPattern {
    param(
        [Parameter(Mandatory)]
        [string] $Root,

        [Parameter(Mandatory)]
        [string] $Pattern
    )

    if (-not (Test-Path -LiteralPath $Root -PathType Container)) {
        return @()
    }

    $normalizedPattern = $Pattern.Replace('\', '/')
    $files = Get-ChildItem -LiteralPath $Root -Recurse -File -Force

    return @($files | Where-Object {
        $relative = [System.IO.Path]::GetRelativePath($Root, $_.FullName).Replace('\', '/')
        $relative -like $normalizedPattern
    })
}
