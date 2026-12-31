#requires -Version 7.0
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$validator = Join-Path $PSScriptRoot 'Test-StableApiSurface.ps1'
$fixture = Join-Path $PSScriptRoot "../../.agents/stable-api-tests/$([guid]::NewGuid().ToString('N'))"
$source = Join-Path $fixture 'source'
$manifest = Join-Path $fixture 'manifest.json'

function Assert-Rejected {
    param([string] $Expected)
    try { & $validator -SourceRoot $source -ManifestPath $manifest *> $null }
    catch {
        if ($_.Exception.Message.Contains($Expected, [StringComparison]::Ordinal)) { return }
        throw
    }
    throw "Expected rejection: $Expected"
}

try {
    New-Item -ItemType Directory -Path $source -Force | Out-Null
    $components = @('SDL', 'SDL_image', 'SDL_mixer', 'SDL_ttf', 'SDL_net', 'SDL_shadercross')
    @{ components = @($components | ForEach-Object { @{ id = $_; nativeVersion = '3.4.18' } }) } |
        ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifest
    $file = Join-Path $source 'PInvoke.cs'
    foreach ($component in $components) {
        "/// <since>This function is available since $component 3.4.18.</since>" | Set-Content -LiteralPath $file
        & $validator -SourceRoot $source -ManifestPath $manifest
        "/// <since>`n/// This function is available since $component 3.6.0.`n/// </since>" | Set-Content -LiteralPath $file
        Assert-Rejected 'Stable API boundary violation'
    }
    '/// <since>This function is available since SDL_unknown 3.0.0.</since>' | Set-Content -LiteralPath $file
    Assert-Rejected 'Unknown since component'
    '/// <since>This function is available since SDL 3.2.0.</since>' | Set-Content -LiteralPath $file
    New-Item -ItemType Directory -Path (Join-Path $source 'obj') | Out-Null
    '/// <since>This function is available since SDL 9.0.0.</since>' | Set-Content -LiteralPath (Join-Path $source 'obj/Generated.cs')
    & $validator -SourceRoot $source -ManifestPath $manifest
    @'
#if SDL_PREVIEW
/// <code>SDL_ShowNotification</code>
/// <since>This function is available since SDL 3.6.0.</since>
public static void ShowNotification() {}
#else
/// <since>This function is available since SDL 3.4.18.</since>
public static void StableMethod() {}
#endif
'@ | Set-Content -LiteralPath $file
    & $validator -SourceRoot $source -ManifestPath $manifest

    # Preview validates the Stable component pins before checking reservations.
    $previewManifest = Join-Path $fixture 'no-preview.json'
    $release = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'release-manifest.json') -Raw |
        ConvertFrom-Json -Depth 64
    $release.preview.releases = @()
    $release | ConvertTo-Json -Depth 64 | Set-Content -LiteralPath $previewManifest
    try {
        & $validator -SourceRoot $source -ManifestPath $previewManifest -SDLChannel Preview *> $null
        throw 'Preview without a reservation was accepted.'
    }
    catch {
        if ($_.Exception.Message -notmatch 'No Preview release') {
            throw
        }
    }
    '/// <since>This function is available since SDL 3.6.0.</since>' | Add-Content -LiteralPath $file
    Assert-Rejected 'Stable API boundary violation'
    $docs = Join-Path $PSScriptRoot 'Test-PublicWrapperXmlDocs.ps1'
    @'
#if SDL_PREVIEW
public static void ShowNotification() {}
#endif
'@ | Set-Content -LiteralPath $file
    & $docs -SourceRoot $source
    try {
        & $docs -SourceRoot $source -SDLChannel Preview *> $null
        throw 'Missing Preview documentation was accepted.'
    }
    catch {
        if ($_.Exception.Message -notmatch 'without XML documentation') {
            throw
        }
    }
    Write-Host 'Stable API boundary regression tests passed (all six components).'
}
finally {
    if (Test-Path -LiteralPath $fixture) { Remove-Item -LiteralPath $fixture -Recurse -Force }
}
