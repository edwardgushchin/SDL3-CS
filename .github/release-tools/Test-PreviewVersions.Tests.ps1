#requires -Version 7.0
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.Common.ps1"

$dir = New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid()))
$path = Join-Path $dir 'manifest.json'

function Test-Selection {
    param([string] $ErrorPattern)

    $data | ConvertTo-Json -Depth 64 | Set-Content $path
    foreach ($script in 'Test-ReleaseManifest', 'Test-PackageVersioning', 'Test-ReleasePublishState') {
        $options = @{
            ManifestPath = $path
            SDLChannel = 'Preview'
        }
        if ($script -eq 'Test-ReleaseManifest') {
            $options.SkipSourceCheckoutValidation = $true
        }
        if ($script -eq 'Test-ReleasePublishState') {
            $options.PackageDir = $dir
            $options.SkipExternalStateCheck = $true
        }
        try {
            & "$PSScriptRoot/$script.ps1" @options *> $null
        }
        catch {
            if ($ErrorPattern -and $_.Exception.Message -match $ErrorPattern) {
                continue
            }
            throw
        }
        if ($ErrorPattern) {
            throw "$script accepted invalid input ($ErrorPattern)"
        }
    }
}

function Test-ManagedPackages {
    $previous = $env:SDLChannel
    try {
        foreach ($channel in 'Stable', 'Preview', $null) {
            $env:SDLChannel = $channel
            $output = Join-Path $dir 'managed'
            & "$PSScriptRoot/Pack-NuGet.ps1" -ManifestPath $path -OutputDir $output -ManagedOnly

            $selected = Get-ReleaseManifest -ManifestPath $path
            $rows = Get-ReleasePackageVersions -Manifest $selected -PackageRevision 0
            $wrapper = $rows | Where-Object Id -eq 'SDL3-CS'
            $package = Get-ReleaseNuGetPackagePath -PackageDir $output -Package $wrapper
            $zip = [IO.Compression.ZipFile]::OpenRead($package)
            try {
                $nuspec = [xml]::new()
                $stream = $zip.GetEntry('SDL3-CS.nuspec').Open()
                try {
                    $nuspec.Load($stream)
                }
                finally {
                    $stream.Dispose()
                }
                if ($nuspec.package.metadata.readme -cne 'README-nuget.md') {
                    throw "NuGet points to the wrong README in $package"
                }
                $reader = [IO.StreamReader]::new($zip.GetEntry('README-nuget.md').Open())
                try {
                    $text = $reader.ReadToEnd()
                }
                finally {
                    $reader.Dispose()
                }
            }
            finally {
                $zip.Dispose()
            }
            if ($channel -eq 'Preview' -and !$text.Contains("/releases/tag/v$($wrapper.PackageVersion)")) {
                throw "Wrong release link in $package"
            }
            foreach ($row in $rows) {
                $family = $row.Id
                if ($row.Kind -eq 'native') {
                    $family = $row.Id.Replace(".$($row.NativePackagePlatform)", '.<Platform>')
                }
                $line = '| `{0}` | `{1}` |' -f $family, $row.PackageVersion
                if (!$text.Contains($line)) {
                    throw "Missing package version in $package for $line"
                }
                if ($channel -eq 'Preview' -and $row.Id -match '^SDL3-CS(\.Windows(\..+)?)?$' -and
                    !$text.Contains("dotnet add package $($row.Id) --version $($row.PackageVersion)")) {
                    throw "Missing Preview installation command for $($row.Id)"
                }
            }
            if (($channel -eq 'Preview' -and $text.Contains('3.4.22.0')) -or
                ($channel -ne 'Preview' -and $text.Contains('-preview.'))) {
                throw "Found the other channel in $package"
            }
        }
    }
    finally {
        $env:SDLChannel = $previous
    }
}

function Test-PackageSet {
    param([string] $Core, [string] $Ttf)

    $data | ConvertTo-Json -Depth 64 | Set-Content $path
    $manifest = Get-ReleaseManifest -ManifestPath $path -SDLChannel Preview
    $sdl = Get-ReleaseComponent -Manifest $manifest -Component SDL
    $tag = $data.preview.releases[-1].tag
    if ($sdl.sourceTag -cne $tag -or $sdl.cmakeArgs -cnotcontains "-DSDL_REVISION=SDL-$($sdl.nativeVersion)-$tag") {
        throw 'Incorrect SDL build identity'
    }
    $rows = @(Get-ReleasePackageVersions -Manifest $manifest -PackageRevision 0)
    if ($rows.Count -ne 37 -or $manifest.components[0].sourceRef -ne $data.preview.releases[-1].sourceRef) {
        throw 'Incomplete Preview set'
    }
    foreach ($row in $rows) {
        if (($row.VersionComponent -eq 'SDL' -and $row.PackageVersion -cne $Core) -or
            ($row.VersionComponent -eq 'SDL_ttf' -and $row.PackageVersion -cne $Ttf)) {
            throw "Wrong version for $($row.Id)"
        }
        New-Item -ItemType File -Path (Get-ReleaseNuGetPackagePath -PackageDir $dir -Package $row) -Force | Out-Null
    }
    Test-Selection
    if ($Core -eq '3.5.2-preview.1' -and $Ttf -eq '3.2.2.17-preview.1') {
        & "$PSScriptRoot/Test-PreviewPublication.Tests.ps1" -ManifestPath $path -PackageDir $dir
    }
}

try {
    $data = Get-Content "$PSScriptRoot/release-manifest.json" -Raw | ConvertFrom-Json
    $upstream = 'https://github.com/libsdl-org/SDL_net'
    foreach ($channel in 'Preview', 'Stable') {
        $selected = Get-ReleaseManifest -SDLChannel $channel -ValidatePins
        $net = Get-ReleaseComponent -Manifest $selected -Component SDL_net
        $expected = if ($channel -eq 'Preview') {
            'https://github.com/edwardgushchin/SDL_net'
        } else {
            $upstream
        }
        if ($net.repository -cne $expected -or $net.upstreamRepository -cne $upstream -or
            $net.sourceTag -cne 'release-3.2.0' -or $net.sourceRef -cne '1a84a2a6b9663572f77e2eb5348d42845bac0053') {
            throw "Incorrect SDL_net source for $channel"
        }
    }
    $fork = $data.preview.netRepository
    $data.preview.netRepository = $upstream
    Test-Selection 'SDL_net fork'
    $data.preview.netRepository = $fork
    $bridge = $data.preview.releases[-1]
    $data.preview.releases = @()
    Test-Selection 'No Preview release'
    $entry = @{
        tag = 'preview-3.5.2'
        sourceRef = 'a' * 40
        number = 1
        revisions = @{
            SDL_image = 12
            SDL_ttf = 17
            SDL_shadercross = 17
            SDL_net = 1
            SDL_mixer = 1
        }
    }
    foreach ($key in (Get-PreviewAndroidBridgePins).Keys) {
        $entry[$key] = $bridge.$key
    }
    $data.preview.pins = @{ 'preview-3.5.2' = 'a' * 40 }
    $data.preview.releases = @($entry)
    $data | ConvertTo-Json -Depth 64 | Set-Content $path
    Test-ManagedPackages
    Test-PackageSet '3.5.2-preview.1' '3.2.2.17-preview.1'
    $resolved = Get-ReleaseManifest -ManifestPath $path -SDLChannel Preview
    $wrapper = Get-ReleasePackageVersions -Manifest $resolved -PackageRevision 0 |
        Where-Object Id -eq 'SDL3-CS'
    $project = Join-Path $PSScriptRoot '../../SDL3-CS/SDL3-CS.csproj'
    $version = dotnet msbuild $project -p:SDLChannel=Preview -p:Configuration=Release -getProperty:PackageVersion
    if ($LASTEXITCODE -ne 0 -or $version -cne $wrapper.PackageVersion) {
        throw "Preview build version '$version' differs from the reservation '$($wrapper.PackageVersion)'."
    }
    $surface = Join-Path $PSScriptRoot 'Test-StableApiSurface.ps1'
    & $surface -ManifestPath $path -SDLChannel Preview
    $example = New-Item -ItemType Directory -Path (Join-Path $dir 'example')
    Copy-Item "$PSScriptRoot/../../SDL3-CS.Tests/ChannelFixture.cs" $example
    & $surface -ManifestPath $path -SDLChannel Preview -SourceRoot $example
    Test-Selection
    $data.preview.occupied = @(@{
        id = 'sdl3-cs'
        version = '03.5.2.0-PREVIEW.1+build'
    })
    Test-Selection 'Occupied Preview version'
    $data.preview.occupied[0].version = '3.5.2.0e1-preview.1'
    Test-Selection 'Invalid occupied'
    $data.preview.occupied = @()
    $entry.tag = 'release-3.5.2'
    Test-Selection 'tag'
    $entry.tag = 'preview-3.5.2'
    foreach ($bad in 'abcd', ('b' * 40)) {
        $entry.sourceRef = $bad
        Test-Selection 'SHA'
    }
    $entry.sourceRef = 'a' * 40
    foreach ($bad in '1e2', '1a', '01', 0, 1.5) {
        $entry.number = $bad
        Test-Selection 'number'
    }
    $entry.number = 1
    $entry.revisions.SDL_ttf = @{
        Windows = 17
        Linux = 18
    }
    Test-Selection 'revision'
    $entry.revisions.SDL_ttf = '17e0'
    Test-Selection 'revision'
    $entry.revisions.SDL_ttf = 17
    $ttf = Get-ReleaseComponent -Manifest $data -Component SDL_ttf
    $id = Get-ReleaseNativePackageId -Component $ttf -Platform $data.nativePackagePlatforms[-1]
    $data.preview.occupied = @(@{
        id = $id.ToLowerInvariant()
        version = '03.2.2.017-PREVIEW.1+build'
    })
    Test-Selection 'revision'
    $entry.revisions.SDL_ttf = 18
    Test-PackageSet '3.5.2-preview.1' '3.2.2.18-preview.1'

    # A different package appears after the first tag reserved revision 17.
    $entry.revisions.SDL_ttf = 17
    $data.preview.occupied[0].version = '03.2.2.018+build'
    Test-Selection
    Test-PackageSet '3.5.2-preview.1' '3.2.2.17-preview.1'
    $fix = $entry.Clone()
    $data.preview.releases += $fix
    Test-Selection 'number'
    $fix.number = 2
    Test-PackageSet '3.5.2-preview.2' '3.2.2.17-preview.2'
    $next = @{
        tag = 'preview-3.5.4'
        sourceRef = 'c' * 40
        number = 1
        revisions = $entry.revisions.Clone()
    }
    foreach ($key in (Get-PreviewAndroidBridgePins).Keys) {
        $next[$key] = $bridge.$key
    }
    $data.preview.pins[$next.tag] = $next.sourceRef
    $data.preview.releases += $next
    Test-Selection 'revision'
    foreach ($key in @($next.revisions.Keys)) {
        $next.revisions[$key]++
    }
    Test-Selection 'SDL_ttf revision 19'
    $data.preview.occupied += @{
        id = Get-ReleaseNativePackageId -Component $ttf -Platform $data.nativePackagePlatforms[0]
        version = '3.2.2.19-preview.1'
    }
    $next.revisions.SDL_ttf = 20
    Test-PackageSet '3.5.4-preview.1' '3.2.2.20-preview.1'
    $data.preview.occupied = @($data.preview.occupied[0])
    $next.revisions.SDL_ttf = 19
    Test-PackageSet '3.5.4-preview.1' '3.2.2.19-preview.1'
    $data.preview.occupied += @{
        id = Get-ReleaseNativePackageId -Component $ttf -Platform $data.nativePackagePlatforms[0]
        version = '3.2.2.20-preview.1'
    }
    Test-PackageSet '3.5.4-preview.1' '3.2.2.19-preview.1'
    $lateFix = $entry.Clone()
    $lateFix.number = 3
    $lateFix.revisions = $next.revisions.Clone()
    $data.preview.releases += $lateFix
    Test-Selection 'revision'
    $lateFix.revisions = $entry.revisions.Clone()
    Test-PackageSet '3.5.2-preview.3' '3.2.2.17-preview.3'
    $stable = Get-ReleaseManifest -ManifestPath $path
    $explicit = Get-ReleaseManifest -ManifestPath $path -SDLChannel Stable
    if ($stable.components[0].sourceTag -ne 'release-3.4.22' -or
        (Compare-Object $stable.components $explicit.components -Property sourceRef, nativeVersion)) {
        throw 'Stable sources changed'
    }
    $rows = Get-ReleasePackageVersions -Manifest $stable -PackageRevision 0
    if ($rows[0].PackageVersion -ne '3.4.22.0' -or
        @($rows | Where-Object PackageVersion -eq '3.2.2.16').Count -ne 6) {
        throw 'Default Stable numbering changed'
    }
    Write-Host 'Preview reservations and Stable defaults passed.'
}
finally {
    Remove-Item -LiteralPath $dir.FullName -Recurse
}
