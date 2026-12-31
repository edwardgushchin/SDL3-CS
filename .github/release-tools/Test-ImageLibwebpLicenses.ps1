#requires -Version 7.0
[CmdletBinding()]
param(
    [string] $RepositoryRoot = (Join-Path $PSScriptRoot '../..'),
    [string[]] $PackagePaths
)

$repoRoot = [System.IO.Path]::GetFullPath($RepositoryRoot)
$licenseRelativePath = 'SDL3-CS.NativePackages/ThirdPartyLicenses/libwebp/COPYING'
$licensePath = Join-Path $repoRoot $licenseRelativePath
$projectRelativePaths = @(
    'SDL3-CS.NativePackages/SDL3-CS.Android.Image/SDL3-CS.Android.Image.csproj',
    'SDL3-CS.NativePackages/SDL3-CS.Linux.Image/SDL3-CS.Linux.Image.csproj',
    'SDL3-CS.NativePackages/SDL3-CS.Windows.Image/SDL3-CS.Windows.Image.csproj',
    'SDL3-CS.NativePackages/SDL3-CS.iOS.Image/SDL3-CS.iOS.Image.csproj',
    'SDL3-CS.NativePackages/SDL3-CS.MacOS.Image/SDL3-CS.MacOS.Image.csproj',
    'SDL3-CS.NativePackages/SDL3-CS.tvOS.Image/SDL3-CS.tvOS.Image.csproj'
)
$expectedPackagePath = 'licenses/libwebp'
$expectedPackageEntry = 'licenses/libwebp/COPYING'
$errors = New-Object System.Collections.Generic.List[string]

function ConvertTo-NormalizedLicenseText {
    param([Parameter(Mandatory)][AllowEmptyString()][string] $Text)

    return $Text.Replace("`r`n", "`n").Replace("`r", "`n")
}

if (-not (Test-Path -LiteralPath $licensePath -PathType Leaf)) {
    $errors.Add("Missing libwebp license source: $licenseRelativePath")
}

foreach ($relativeProjectPath in $projectRelativePaths) {
    $projectPath = Join-Path $repoRoot $relativeProjectPath
    if (-not (Test-Path -LiteralPath $projectPath -PathType Leaf)) {
        $errors.Add("Missing Image package project: $relativeProjectPath")
        continue
    }

    # Image projects import the license from NativePackageRidItems.targets.
    $items = dotnet msbuild $projectPath -p:Configuration=Release -getItem:None
    if ($LASTEXITCODE -ne 0) {
        throw "Cannot evaluate package items for $relativeProjectPath."
    }
    $licenses = @(($items | ConvertFrom-Json).Items.None | Where-Object {
        $_.FullPath -eq $licensePath -and $_.Pack -eq 'true' -and
        $_.PackagePath.Replace('\', '/') -ceq $expectedPackagePath
    })
    if ($licenses.Count -ne 1) {
        $errors.Add("$relativeProjectPath must pack libwebp license as $expectedPackageEntry")
    }
}

if ($PackagePaths) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $expectedLicenseText = Get-Content -LiteralPath $licensePath -Raw -Encoding UTF8
    foreach ($packagePath in $PackagePaths) {
        $resolvedPackagePath = [System.IO.Path]::GetFullPath($packagePath)
        if (-not (Test-Path -LiteralPath $resolvedPackagePath -PathType Leaf)) {
            $errors.Add("Package does not exist: $resolvedPackagePath")
            continue
        }

        $zip = [System.IO.Compression.ZipFile]::OpenRead($resolvedPackagePath)
        try {
            $licenseEntry = $zip.GetEntry($expectedPackageEntry)
            if (-not $licenseEntry) {
                $errors.Add("Package is missing libwebp license entry: $resolvedPackagePath -> $expectedPackageEntry")
            }
            else {
                $stream = $licenseEntry.Open()
                try {
                    $reader = [System.IO.StreamReader]::new($stream, [System.Text.Encoding]::UTF8, $true)
                    try {
                        $actualLicenseText = $reader.ReadToEnd()
                        if ((ConvertTo-NormalizedLicenseText -Text $actualLicenseText) -ne
                            (ConvertTo-NormalizedLicenseText -Text $expectedLicenseText)) {
                            $errors.Add("Package libwebp license entry does not match source: $resolvedPackagePath -> $expectedPackageEntry")
                        }
                    }
                    finally {
                        $reader.Dispose()
                    }
                }
                finally {
                    $stream.Dispose()
                }
            }
        }
        finally {
            $zip.Dispose()
        }
    }
}

if ($errors.Count -gt 0) {
    $errors | ForEach-Object { Write-Error $_ }
    throw "libwebp license package validation failed with $($errors.Count) error(s)."
}

Write-Host 'libwebp license package validation passed.'
