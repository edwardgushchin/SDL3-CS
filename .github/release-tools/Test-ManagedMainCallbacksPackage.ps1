[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$PackagePath,

    [Parameter(Mandatory = $true)]
    [string]$PackageVersion
)

$ErrorActionPreference = 'Stop'
$frameworks = @('net8.0', 'net9.0', 'net10.0', 'net11.0')
$resolvedPackage = (Resolve-Path -LiteralPath $PackagePath).Path
$packageDirectory = Split-Path -Parent $resolvedPackage
$temporaryBase = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath())
$temporaryRoot = [System.IO.Path]::GetFullPath((Join-Path $temporaryBase ("sdl3-cs-main-callbacks-" + [Guid]::NewGuid().ToString('N'))))

if (-not $temporaryRoot.StartsWith($temporaryBase, [StringComparison]::OrdinalIgnoreCase)) {
    throw "Temporary consumer path escaped the system temporary directory: $temporaryRoot"
}

New-Item -ItemType Directory -Path $temporaryRoot | Out-Null

try {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [System.IO.Compression.ZipFile]::OpenRead($resolvedPackage)
    try {
        foreach ($framework in $frameworks) {
            foreach ($extension in 'dll', 'xml') {
                $asset = "lib/$framework/SDL3-CS.$extension"
                if (!$archive.GetEntry($asset)) {
                    throw "The managed package is missing $asset."
                }
            }
        }
        if ($archive.Entries.FullName -match '^(lib|ref)/net7\.0/') {
            throw 'The managed package still includes .NET 7 assets.'
        }

        $analyzerEntry = $archive.GetEntry('analyzers/dotnet/cs/SDL3-CS.Generators.dll')
        if ($null -eq $analyzerEntry) {
            throw 'SDL3-CS package does not contain the managed main callback generator under analyzers/dotnet/cs.'
        }

        $analyzerStream = [System.IO.MemoryStream]::new()
        $archiveStream = $analyzerEntry.Open()
        try {
            $archiveStream.CopyTo($analyzerStream)
            $analyzerStream.Position = 0
        }
        finally {
            $archiveStream.Dispose()
        }
        $peReader = [System.Reflection.PortableExecutable.PEReader]::new($analyzerStream)
        try {
            $metadataReader = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($peReader)
            $roslynReferences = @($metadataReader.AssemblyReferences | ForEach-Object {
                $reference = $metadataReader.GetAssemblyReference($_)
                $name = $metadataReader.GetString($reference.Name)
                if ($name -in @('Microsoft.CodeAnalysis', 'Microsoft.CodeAnalysis.CSharp')) {
                    [pscustomobject]@{ Name = $name; Version = $reference.Version }
                }
            })
            $unsupportedReferences = @($roslynReferences | Where-Object Version -gt ([Version]'4.4.0.0'))
            if ($roslynReferences.Count -ne 2 -or $unsupportedReferences.Count -gt 0) {
                $actualReferences = @($roslynReferences | Sort-Object Name | ForEach-Object { "$($_.Name) $($_.Version)" }) -join ', '
                throw "SDL3-CS generator must reference Microsoft.CodeAnalysis assemblies at or below 4.4.0.0. Actual: $actualReferences."
            }
        }
        finally {
            $peReader.Dispose()
            $analyzerStream.Dispose()
        }

        $nuspecEntry = $archive.Entries | Where-Object { $_.FullName -like '*.nuspec' } | Select-Object -First 1
        if ($null -eq $nuspecEntry) {
            throw 'SDL3-CS package does not contain a nuspec.'
        }

        $reader = [System.IO.StreamReader]::new($nuspecEntry.Open())
        try {
            $nuspec = $reader.ReadToEnd()
        }
        finally {
            $reader.Dispose()
        }

        if ($nuspec -match 'Microsoft\.CodeAnalysis') {
            throw 'SDL3-CS runtime package must not expose a Microsoft.CodeAnalysis dependency.'
        }
    }
    finally {
        $archive.Dispose()
    }

    $projectPath = Join-Path $temporaryRoot 'Consumer.csproj'
    $sourcePath = Join-Path $temporaryRoot 'Game.cs'
    $nugetConfigPath = Join-Path $temporaryRoot 'NuGet.Config'

    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFrameworks>$($frameworks -join ';')</TargetFrameworks>
    <UseAppHost>false</UseAppHost>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>obj/Generated/`$(TargetFramework)</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="SDL3-CS" Version="$PackageVersion" />
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $projectPath -Encoding utf8NoBOM

    @'
using SDL3;

[SDL.GenerateMain]
internal sealed partial class Game : SDL.IMainCallbacks<Game>
{
    public static SDL.AppResult AppInit(out Game? appState, string[] args)
    {
        appState = new Game();
        return SDL.AppResult.Continue;
    }

    public SDL.AppResult AppIterate() => SDL.AppResult.Success;

    public SDL.AppResult AppEvent(ref SDL.Event @event) => SDL.AppResult.Continue;

    public void AppQuit(SDL.AppResult result)
    {
    }
}
'@ | Set-Content -LiteralPath $sourcePath -Encoding utf8NoBOM

    @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="$([System.Security.SecurityElement]::Escape($packageDirectory))" />
  </packageSources>
</configuration>
"@ | Set-Content -LiteralPath $nugetConfigPath -Encoding utf8NoBOM

    dotnet restore $projectPath --configfile $nugetConfigPath
    if ($LASTEXITCODE -ne 0) {
        throw "Managed main callback consumer restore failed with exit code $LASTEXITCODE."
    }

    dotnet build $projectPath -c Release --no-restore
    if ($LASTEXITCODE -ne 0) {
        throw "Managed main callback consumer build failed with exit code $LASTEXITCODE."
    }

    foreach ($framework in $frameworks) {
        $generatedSource = Get-ChildItem -LiteralPath (Join-Path $temporaryRoot "obj/Generated/$framework") -Recurse -Filter '*.g.cs' |
            Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match 'RunMainCallbacks<global::Game>' } |
            Select-Object -First 1
        if ($null -eq $generatedSource) {
            throw "The $framework consumer did not emit the expected SDL managed Main source."
        }
    }

    Write-Output 'Managed main callback package consumer validation passed.'
}
finally {
    if (Test-Path -LiteralPath $temporaryRoot) {
        $resolvedCleanupTarget = [System.IO.Path]::GetFullPath($temporaryRoot)
        if (-not $resolvedCleanupTarget.StartsWith($temporaryBase, [StringComparison]::OrdinalIgnoreCase)) {
            throw "Refusing to clean an unexpected path: $resolvedCleanupTarget"
        }

        Remove-Item -LiteralPath $resolvedCleanupTarget -Recurse -Force
    }
}
