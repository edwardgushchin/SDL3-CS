#requires -Version 7.0
[CmdletBinding()]
param(
    [string] $SourceRoot = (Join-Path $PSScriptRoot '../../SDL3-CS'),
    [string] $ManifestPath = (Join-Path $PSScriptRoot 'release-manifest.json'),
    [ValidateSet('Stable', 'Preview')]
    [string] $SDLChannel = 'Stable'
)
. "$PSScriptRoot/Get-ChannelSource.ps1"

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

. "$PSScriptRoot/Release.Common.ps1"
$manifest = Get-ReleaseManifest -ManifestPath $ManifestPath -SDLChannel $SDLChannel
$versions = @{}
foreach ($component in $manifest.components) {
    $versions[$component.id] = [version] $component.nativeVersion
}
if ($SDLChannel -eq 'Preview') {
    # Upstream documents Preview additions with the next stable version.
    $nextStable = [version]::new($versions.SDL.Major, $versions.SDL.Minor + 1, 0)
}
if (-not (Test-Path -LiteralPath $SourceRoot -PathType Container)) {
    throw "Wrapper source root not found: $SourceRoot"
}
$files = @(Get-ChildItem -LiteralPath $SourceRoot -Recurse -File -Filter '*.cs' |
    Where-Object FullName -NotMatch '[/\\](bin|obj)[/\\]')
if ($files.Count -eq 0) { throw 'No wrapper source files found.' }
$failures = @(
    foreach ($file in $files) {
        $source = Get-ChannelSource $file.FullName $SDLChannel
        foreach ($since in [regex]::Matches($source, '(?s)<since>(.*?)</since>')) {
            foreach ($match in [regex]::Matches($since.Groups[1].Value, '\b(SDL(?:_[A-Za-z]+)?)\s+(\d+\.\d+\.\d+)')) {
                $component = $match.Groups[1].Value
                $required = [version] $match.Groups[2].Value
                if (-not $versions.ContainsKey($component)) {
                    throw "Unknown since component $component in $($file.FullName)."
                }
                if ($SDLChannel -eq 'Preview' -and $component -eq 'SDL' -and $required -eq $nextStable) {
                    continue
                }
                if ($required -gt $versions[$component]) {
                    "$($file.FullName): requires $component $required, pinned $($versions[$component])"
                }
            }
        }
    }
)
if ($failures.Count -gt 0) {
    throw "$SDLChannel API boundary violation(s):`n$($failures -join "`n")"
}
Write-Host "$SDLChannel API since versions match the manifest ($($files.Count) wrapper source files)."
