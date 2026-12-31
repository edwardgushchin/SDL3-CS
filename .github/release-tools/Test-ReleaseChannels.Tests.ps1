#requires -Version 7.3
param([switch] $BuildOnly)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.Common.ps1"
$failed = @()
$project = Join-Path $PSScriptRoot '../../SDL3-CS/SDL3-CS.csproj'

function Test-ChannelBuild {
    param([string] $Channel, [string] $Expected)

    $options = @('-c', 'Release', '-f', 'net10.0', '-t:Build', '-getProperty:PackageVersion,DefineConstants,TargetPath')
    if ($Channel) {
        $options += "-p:SDLChannel=$Channel"
    }
    $output = dotnet build $project @options 2>&1 | Out-String
    if ($Expected -eq 'Reject') {
        return $LASTEXITCODE -ne 0 -and $output -match 'SDLChannel'
    }
    if ($LASTEXITCODE -ne 0) {
        throw $output
    }
    $properties = ($output | ConvertFrom-Json).Properties
    if (!(Test-Path -LiteralPath $properties.TargetPath -PathType Leaf)) {
        throw "Missing build output $($properties.TargetPath)"
    }
    $preview = $properties.DefineConstants.Split(';') -ccontains 'SDL_PREVIEW'
    if ($Expected -eq 'Preview') {
        return $preview -and $properties.PackageVersion -ceq '3.5.2-preview.1'
    }
    return !$preview -and $properties.PackageVersion -match '^\d+\.\d+\.\d+(\.\d+)?$'
}

function Test-RepeatedTag {
    # Simulate an existing tag with no release. Never contact GitHub.
    function gh {
        $script:LASTEXITCODE = 1
        'HTTP 404'
    }
    function git {
        $script:LASTEXITCODE = 0
        "existing $($args[-1])"
    }
    . "$PSScriptRoot/Release.Common.ps1"
    $manifest = Get-ReleaseManifest -ManifestPath "$PSScriptRoot/release-manifest.json"
    $wrapper = Get-ReleasePackageVersions -Manifest $manifest -PackageRevision 1 |
        Where-Object Id -eq SDL3-CS
    $path = Get-ReleaseNuGetPackagePath -PackageDir $temp -Package $wrapper
    New-Item -ItemType File -Path $path | Out-Null
    try {
        & "$PSScriptRoot/Test-ReleasePublishState.ps1" -GitHubRelease -ManagedOnly -PackageRevision 1 -PackageDir $temp | Out-Null
    }
    catch {
        return $_.Exception.Message -like "GitHub tag 'v$($wrapper.PackageVersion)' already exists*"
    }
    return $false
}

function New-TestBundle {
    param($Rid, $Channel, $Sha)

    $files = foreach ($kind in 'receipt', 'artifact') {
        @{
            Component = 'SDL'
            Rid = $Rid
            Kind = $kind
            RelativePath = "$Rid/$kind"
            Length = 1
            Sha256 = 'a' * 64
        }
    }
    $metadata = @{
        SchemaVersion = 1
        Identity = Get-ReleaseIdentity
        Components = @('SDL')
        Rids = @($Rid)
        Files = $files
    }
    $metadata.Identity.Channel = $Channel
    $metadata.Identity.CandidateSha = $Sha
    $dir = New-Item -ItemType Directory -Path (Join-Path $temp "$Rid-$Channel-$Sha")
    $metadata | ConvertTo-Json -Depth 5 | Set-Content "$dir/bundle-manifest.json"
    [IO.Compression.ZipFile]::CreateFromDirectory($dir.FullName, "$dir.zip")
    return "$dir.zip"
}

$temp = [IO.Directory]::CreateTempSubdirectory().FullName
try {
    foreach ($channel in '', 'Stable', 'Preview', 'Preview1', '1e2', '') {
        $expected = switch ($channel) {
            '' { 'Stable' }
            'Stable' { 'Stable' }
            'Preview' { 'Preview' }
            default { 'Reject' }
        }
        if (!(Test-ChannelBuild $channel $expected)) {
            $failed += "build '$channel' expected $expected"
        }
    }
    if ($BuildOnly) {
        if ($failed.Count) {
            throw "Channel selection failed: $($failed -join ', ')"
        }
        Write-Host 'Channel selection passed.'
        return
    }
    if (!(Test-RepeatedTag)) {
        $failed += 'existing tag'
    }

    $sha = (Get-ReleaseIdentity).CandidateSha
    $first = New-TestBundle win-x64 Stable $sha
    foreach ($case in 'match', 'channel', 'sha', 'both') {
        $channel = 'Stable'
        $other = $sha
        if ($case -in 'channel', 'both') {
            $channel = 'Preview'
        }
        if ($case -in 'sha', 'both') {
            $other = 'b' * 40
        }
        $second = New-TestBundle linux-x64 $channel $other
        try {
            & "$PSScriptRoot/Test-NativeBundleSet.ps1" -BundlePath $first,$second -Components SDL -Rids win-x64,linux-x64 | Out-Null
            if ($case -ne 'match') {
                $failed += "mixed bundles ($case)"
            }
        }
        catch {
            if ($case -eq 'match' -or $_.Exception.Message -notmatch 'channel|candidate SHA') {
                throw
            }
        }
    }
}
finally {
    [IO.Directory]::Delete($temp, $true)
}
if ($failed.Count) {
    throw "Release channel contract failed: $($failed -join ', ')"
}
Write-Host 'Release channel contract passed.'
