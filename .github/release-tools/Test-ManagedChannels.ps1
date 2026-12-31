#requires -Version 7.3
# Run from the repository root after restoring the tracked Stable test runtime.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$stable = 'SDL3-CS.Tests/bin/Release/net8.0'
$preview = 'SDL3-CS.Tests/bin/Preview/Release/net8.0'
$bridge = 'artifacts/Preview/Android/SDL3Bridge.jar'
$stableBridge = 'SDL3-CS.NativePackages/SDL3-CS.Android/SDL3Bridge.jar'

function Test-BridgeSelection {
    param($Channel, $Expected)

    $project = 'SDL3-CS.NativePackages/SDL3-CS.Android/SDL3-CS.Android.csproj'
    $items = dotnet msbuild $project "-p:SDLChannel=$Channel" -getItem:AndroidLibrary | ConvertFrom-Json
    $jars = @($items.Items.AndroidLibrary)
    if ($jars.Count -ne 1 -or $jars[0].FullPath -ne [IO.Path]::GetFullPath($Expected, $PWD.Path)) {
        throw "Expected one $Channel bridge at $Expected, got [$($jars.FullPath -join ', ')]."
    }
}

function Test-ChannelOutput {
    param($Directory, [bool] $IsPreview)

    & "$Directory/SDL3-CS.Tests.exe" --channel-only
    $xml = Get-Content "$Directory/SDL3-CS.Tests.xml" -Raw
    if ($xml.Contains('SDL_ShowNotification') -ne $IsPreview -or
        $xml.Contains('since SDL 3.6.0') -ne $IsPreview) {
        throw "Unexpected notification documentation in $Directory"
    }
}

function Get-StableHashes {
    foreach ($path in "$stable/SDL3.dll", "$stable/SDL3-CS.dll", "$stable/SDL3-CS.xml", $stableBridge) {
        (Get-FileHash $path).Hash
    }
}

Test-ChannelOutput $stable $false
Test-BridgeSelection Stable $stableBridge
$before = Get-StableHashes
dotnet build SDL3-CS.Tests -c Release -p:SDLChannel=Preview -p:GeneratePackageOnBuild=false
$temp = [IO.Directory]::CreateTempSubdirectory().FullName
try {
    $path = "$temp/SDL.zip"
    Invoke-WebRequest 'https://github.com/libsdl-org/SDL/releases/download/preview-3.5.2/SDL3-3.5.2-win32-x64.zip' -OutFile $path
    if ((Get-FileHash $path).Hash -ne '588b600ed82e64e32848b415d45f7f521f799a28a1c1964587e19c62db67b4bb') {
        throw 'Unexpected SHA-256 for the Preview SDL runtime.'
    }
    $archive = [IO.Compression.ZipFile]::OpenRead($path)
    try {
        [IO.Compression.ZipFileExtensions]::ExtractToFile($archive.GetEntry('SDL3.dll'), (Join-Path $PWD "$preview/SDL3.dll"), $true)
    }
    finally {
        $archive.Dispose()
    }
}
finally {
    [IO.Directory]::Delete($temp, $true)
}
& "$PSScriptRoot/Restore-ManagedReleaseTestRuntime.ps1" -UseTrackedPayload -NativePackageRevision 0 -PreviewAddOnsOnly -Destination $preview
Test-BridgeSelection Preview $bridge
Test-ChannelOutput $preview $true
& "$preview/SDL3-CS.Tests.exe"
& "$PSScriptRoot/Test-PublicWrapperXmlDocs.ps1" -SDLChannel Preview
dotnet build SDL3-CS.Tests -c Release -p:GeneratePackageOnBuild=false
Test-ChannelOutput $stable $false
if (Compare-Object $before (Get-StableHashes)) {
    throw 'Preview changed Stable outputs.'
}
Test-BridgeSelection Stable $stableBridge
Write-Host 'Stable / Preview / Stable runtime and XML checks passed.'
