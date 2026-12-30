#requires -Version 7.0
$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '../..')
$projects = @(
    Get-Item (Join-Path $root 'SDL3-CS/SDL3-CS.csproj')
    Get-ChildItem (Join-Path $root 'SDL3-CS.NativePackages/*/*.csproj')
)
foreach ($project in $projects) {
    [xml] $xml = Get-Content -LiteralPath $project.FullName -Raw
    if ($project.Name -eq 'SDL3-CS.Android.csproj') {
        $expected = 'net10.0-android'
    }
    else {
        $expected = 'net8.0;net9.0;net10.0;net11.0'
    }
    $actual = $xml.SelectNodes('/Project/PropertyGroup/TargetFrameworks | /Project/PropertyGroup/TargetFramework').InnerText -join ';'
    if ($actual -cne $expected) {
        throw "$($project.Name) targets '$actual'. Expected '$expected'."
    }
}
Write-Host "Checked target frameworks in $($projects.Count) projects."
