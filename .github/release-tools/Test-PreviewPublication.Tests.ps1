#requires -Version 7.3
param(
    [Parameter(Mandatory)][string] $ManifestPath,
    [Parameter(Mandatory)][string] $PackageDir
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.Common.ps1"

function Assert-Rejected {
    param([string] $Pattern, [scriptblock] $Action)
    try {
        & $Action *> $null
    }
    catch {
        if ($_.Exception.Message -match $Pattern) {
            return
        }
        throw
    }
    throw "Expected rejection matching $Pattern"
}

function Test-Resume {
    param($Folder)
    $draft = @{
        isDraft = $true
        isPrerelease = $true
        targetCommitish = $env:GITHUB_SHA
        tagName = 'v3.5.2-preview.1'
        assets = @(Get-ChildItem $Folder -File | ForEach-Object {
            @{
                name = $_.Name
                digest = "sha256:$((Get-FileHash $_.FullName).Hash)"
            }
        })
    }
    function gh {
        $script:LASTEXITCODE = 0
        $draft | ConvertTo-Json -Depth 4
    }
    function git {
        if ($args[0] -eq 'ls-remote') {
            $script:LASTEXITCODE = 2
            return
        }
        $script:LASTEXITCODE = 0
        $env:GITHUB_SHA
    }
    function Invoke-WebRequest {
        param($Uri, $Method, $OutFile)
        if ($Method -eq 'Head') {
            $status = if ($Uri -like '*/sdl3-cs/*') { 200 } else { 404 }
            return [pscustomobject]@{ StatusCode = $status }
        }
        if ($changed) {
            Set-Content $OutFile 'foreign'
        }
        else {
            [IO.File]::WriteAllBytes($OutFile, [byte[]]@())
        }
    }
    $check = "$PSScriptRoot/Test-ReleasePublishState.ps1"
    $options = @{
        ManifestPath = $ManifestPath
        PackageDir = $Folder
        GitHubRelease = $true
        NuGetPush = $true
        AllowExistingGitHubRelease = $true
        AllowExistingNuGetPackages = $true
        Resume = @{ Packages = @() }
    }
    $changed = $false
    & $check @options *> $null
    if (!$options.Resume.Draft -or $options.Resume.Packages.Count -ne 1 -or
        (Split-Path $options.Resume.Packages[0] -Leaf) -cne 'SDL3-CS.3.5.2-preview.1.nupkg') {
        throw 'Resume must reuse only the matching draft and existing wrapper.'
    }
    $changed = $true
    Assert-Rejected 'OpenRead|central directory|archive' { & $check @options }
    $draft.assets[0].digest = 'wrong'
    Assert-Rejected 'Draft asset mismatch' { & $check @options }
    $draft.targetCommitish = 'a' * 40
    Assert-Rejected 'candidate draft' { & $check @options }
}

$root = [IO.Directory]::CreateTempSubdirectory().FullName
$previous = $env:SDLChannel, $env:RELEASE_PACKAGE_HASH, $env:RELEASE_REVISION, $env:GITHUB_SHA, $env:GITHUB_RUN_ID
try {
    $env:SDLChannel = 'Preview'
    $env:RELEASE_REVISION = '0'
    $env:GITHUB_SHA = git rev-parse HEAD
    $env:GITHUB_RUN_ID = '123'
    $launcher = "$PSScriptRoot/Invoke-GitHubReleaseWorkflow.ps1"
    $options = @{
        Branch = 'main'
        ManifestPath = $ManifestPath
        SkipLocalValidation = $true
        SkipRemoteStateCheck = $true
    }
    Assert-Rejected 'ExpectedSha' { & $launcher @options }
    $dispatch = & $launcher @options -ExpectedSha $env:GITHUB_SHA 6>&1 | Out-String
    if (!$dispatch.Contains('sdl_channel=Preview') -or !$dispatch.Contains("expected_sha=$env:GITHUB_SHA")) {
        throw 'Missing Preview dispatch inputs.'
    }
    $publish = @{
        ManifestPath = $ManifestPath
        PackageDir = $PackageDir
        GitHubRelease = $true
        NuGetPush = $true
        DryRun = $true
    }
    $plan = & "$PSScriptRoot/Publish-Release.ps1" @publish 6>&1 | Out-String
    if ($plan -notmatch 'v3\.5\.2-preview\.1' -or $plan.Split('--prerelease --latest=false').Count -ne 3 -or
        $plan.Contains('--skip-duplicate')) {
        throw 'Unsafe Preview publication plan'
    }
    Assert-Rejected 'full native release' {
        & "$PSScriptRoot/Publish-Release.ps1" @publish -ManagedOnly
    }

    $state = Join-Path $root 'state'
    $packages = New-Item -ItemType Directory -Path "$state/artifacts/release/nuget"
    $manifest = Get-ReleaseManifest $ManifestPath
    foreach ($package in Get-ReleasePackageVersions -Manifest $manifest -PackageRevision 0) {
        Copy-Item -LiteralPath (Get-ReleaseNuGetPackagePath -PackageDir $PackageDir -Package $package) -Destination $packages
    }
    Test-Resume $packages
    $env:RELEASE_PACKAGE_HASH = Get-ReleasePackageHash $packages
    $component = Get-ReleaseComponent $manifest SDL
    $project = Get-ReleaseNativePackageProjectForRid -Manifest $manifest -Component $component -Rid win-x64
    $lib = New-Item -ItemType Directory -Path "$state/$(Split-Path $project -Parent)/lib/win-x64"
    $artifact = Join-Path $lib 'SDL3.dll'
    Set-Content $artifact 'test' -NoNewline
    $receipt = @{
        SchemaVersion = 3
        Identity = Get-ReleaseIdentity $ManifestPath
        Component = 'SDL'
        Rid = 'win-x64'
        PackageId = Get-ReleaseNativePackageIdForRid -Manifest $manifest -Component $component -Rid win-x64
        Artifacts = @(@{
            RelativePath = 'lib/win-x64/SDL3.dll'
            Length = 4
            Sha256 = (Get-FileHash $artifact).Hash
        })
    }
    $receipts = New-Item -ItemType Directory -Path "$state/artifacts/release/receipts/SDL"
    $receiptPath = Join-Path $receipts 'win-x64.json'
    $receipt | ConvertTo-Json -Depth 6 | Set-Content $receiptPath
    $validate = "$PSScriptRoot/Test-ReleaseAssemblyState.ps1"
    $scope = @{
        ManifestPath = $ManifestPath
        Components = 'SDL'
        Rids = 'win-x64'
    }
    [IO.Compression.ZipFile]::CreateFromDirectory($state, "$root/state.zip")
    & $validate @scope -StatePath "$root/state.zip" *> $null
    & $validate @scope -StatePath $state *> $null
    foreach ($field in 'Channel', 'CandidateSha', 'ManifestSha256', 'RunId', 'Packages') {
        $original = $receipt.Identity.$field
        $receipt.Identity.$field = 'foreign'
        $receipt | ConvertTo-Json -Depth 6 | Set-Content $receiptPath
        Assert-Rejected "identity mismatch for $field" { & $validate @scope -StatePath $state }
        $receipt.Identity.$field = $original
    }
    $receipt | ConvertTo-Json -Depth 6 | Set-Content $receiptPath
    Set-Content $artifact 'fake' -NoNewline
    Assert-Rejected 'SHA256 mismatch' { & $validate @scope -StatePath $state }
    Set-Content $artifact 'test' -NoNewline
    Assert-Rejected 'missing receipt' {
        & $validate -ManifestPath $ManifestPath -StatePath $state -Components SDL -Rids win-x64,linux-x64
    }
    $file = (Get-ChildItem $packages -File)[0]
    $original = Join-Path $PackageDir $file.Name
    Assert-PublishedPackage $original $file.FullName
    Set-Content $file.FullName 'changed'
    Assert-Rejected 'package hash mismatch' { & $validate @scope -StatePath $state }
    Assert-Rejected 'OpenRead|central directory|archive' { Assert-PublishedPackage $original $file.FullName }
    Copy-Item $original $file.FullName
    & $validate @scope -StatePath $state *> $null
}
finally {
    $env:SDLChannel, $env:RELEASE_PACKAGE_HASH, $env:RELEASE_REVISION, $env:GITHUB_SHA, $env:GITHUB_RUN_ID = $previous
    [IO.Directory]::Delete($root, $true)
}
