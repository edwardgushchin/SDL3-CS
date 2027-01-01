#requires -Version 7.0
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$validator = Join-Path $PSScriptRoot 'Test-SDLMetalFenceSemantics.ps1'
$originalChannel = $env:SDLChannel
$tempParent = [System.IO.Path]::GetTempPath()
$tempRoot = Join-Path $tempParent ([guid]::NewGuid().ToString('N'))
$fixtureRepository = Join-Path $tempRoot 'SDL'

function Invoke-FixtureGit {
    param([Parameter(Mandatory)][string[]] $Arguments)

    $output = @(& git -C $fixtureRepository @Arguments 2>&1)
    if ($LASTEXITCODE -ne 0) {
        throw "git $($Arguments -join ' ') failed in fixture repository: $($output -join [Environment]::NewLine)"
    }
    return ($output -join "`n").Trim()
}

function Get-MetalSource {
    param([string] $Helper, [string] $First, [string] $Second, [string] $Query)

    return @"
static bool METAL_INTERNAL_IsFence${Helper}(MetalFence *fence)
{
    MTLCommandBufferStatus status = fence->commandBuffer.status;
    return status == MTLCommandBufferStatus${First} || status == MTLCommandBufferStatus${Second};
}

static bool METAL_QueryFence(SDL_GPURenderer *driverData, SDL_GPUFence *fence)
{
    MetalFence *metalFence = (MetalFence *)fence;
    return ${Query}(metalFence);
}
"@
}

function Test-Fixture {
    param([string] $Channel, [string] $Source, [string] $ExpectedError)

    $env:SDLChannel = $Channel
    $path = Join-Path $fixtureRepository 'src/gpu/metal/SDL_gpu_metal.m'
    Set-Content -LiteralPath $path -Value $Source -Encoding utf8NoBOM
    Invoke-FixtureGit @('add', 'src/gpu/metal/SDL_gpu_metal.m') | Out-Null
    Invoke-FixtureGit @('commit', '--quiet', '-m', "$Channel fence fixture") | Out-Null
    $ref = Invoke-FixtureGit @('rev-parse', 'HEAD')

    $manifest = Get-Content (Join-Path $PSScriptRoot 'release-manifest.json') -Raw | ConvertFrom-Json
    if ($Channel -eq 'Preview') {
        $entry = $manifest.preview.releases[-1]
        $manifest.preview.pins.($entry.tag) = $ref
        $entry.sourceRef = $ref
    }
    else {
        ($manifest.components | Where-Object id -eq 'SDL').sourceRef = $ref
    }
    $file = Join-Path $tempRoot 'manifest.json'
    $manifest | ConvertTo-Json -Depth 64 | Set-Content -LiteralPath $file -Encoding utf8NoBOM

    if ($ExpectedError) {
        Assert-ValidationFails -ExpectedMessage $ExpectedError -Action {
            & $validator -ManifestPath $file -SourceRoot $fixtureRepository *> $null
        }
    }
    else {
        Set-Content -LiteralPath $path -Value '// Uncommitted local changes'
        & $validator -ManifestPath $file -SourceRoot $fixtureRepository
    }
}

function Assert-ValidationFails {
    param([Parameter(Mandatory)][string] $ExpectedMessage, [Parameter(Mandatory)][scriptblock] $Action)

    try {
        & $Action
    }
    catch {
        if ($_.Exception.Message.Contains($ExpectedMessage, [System.StringComparison]::Ordinal)) {
            return
        }
        throw "Validation failed for an unexpected reason: $($_.Exception.Message)"
    }
    throw "Expected SDL Metal fence validation to fail with: $ExpectedMessage"
}

try {
    New-Item -ItemType Directory -Force -Path (Join-Path $fixtureRepository 'src/gpu/metal') | Out-Null
    Invoke-FixtureGit @('init', '--quiet') | Out-Null
    Invoke-FixtureGit @('config', 'user.name', 'SDL3-CS Test') | Out-Null
    Invoke-FixtureGit @('config', 'user.email', 'sdl3-cs-test@example.invalid') | Out-Null

    $stable = Get-MetalSource Busy Committed Scheduled '!METAL_INTERNAL_IsFenceBusy'
    $preview = Get-MetalSource Finished Completed Error 'METAL_INTERNAL_IsFenceFinished'
    $queryError = 'completion-semantics regression'

    Test-Fixture Stable $stable
    Test-Fixture Stable ($stable.Replace('!METAL', 'METAL')) $queryError
    Test-Fixture Stable ($stable.Replace('Scheduled', 'Completed')) 'IsFenceBusy'
    Test-Fixture Preview $preview
    Test-Fixture Preview ($preview.Replace('return METAL', 'return !METAL')) $queryError
    Test-Fixture Preview ($preview.Replace('Error', 'Scheduled')) 'IsFenceFinished'
    Test-Fixture Preview ($preview.Replace('Completed', 'Committed')) 'IsFenceFinished'
    Test-Fixture Preview ($preview.Replace('IsFenceFinished', 'IsFenceReady')) $queryError
    Test-Fixture Preview $stable $queryError
    Test-Fixture Stable $preview $queryError

    Write-Host 'SDL Metal fence semantics tests passed.'
}
finally {
    $env:SDLChannel = $originalChannel
    if (Test-Path -LiteralPath $tempRoot) {
        $relative = [System.IO.Path]::GetRelativePath([System.IO.Path]::GetFullPath($tempParent), [System.IO.Path]::GetFullPath($tempRoot))
        if ([System.IO.Path]::IsPathRooted($relative) -or $relative.StartsWith('..')) {
            throw "Unsafe SDL Metal fence test cleanup path: $tempRoot"
        }
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
}
