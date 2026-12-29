#requires -Version 7.0
[CmdletBinding()]
param(
    [string] $WorkflowPath = '.github/workflows/release-native-packages.yml',
    [string] $ManifestPath = (Join-Path $PSScriptRoot 'release-manifest.json')
)

$validator = Join-Path $PSScriptRoot 'Test-ReleaseWorkflow.ps1'
if (-not (Test-Path -LiteralPath $validator -PathType Leaf)) {
    throw "Release workflow validator was not found: $validator"
}

function Assert-WorkflowValidationFails {
    param(
        [Parameter(Mandatory)][string] $Description,
        [Parameter(Mandatory)][scriptblock] $Action
    )

    $failed = $false
    try {
        & $Action
    }
    catch {
        $failed = $true
    }

    if (-not $failed) {
        throw "Expected release workflow validation to fail: $Description"
    }
}

$resolvedWorkflow = [System.IO.Path]::GetFullPath($WorkflowPath)
$workflowText = Get-Content -LiteralPath $resolvedWorkflow -Raw -Encoding UTF8
$pinnedLoginPattern = '(?m)^\s+uses:\s+NuGet/login@[0-9a-f]{40}\s+#\s+v1\s*$'
if ($workflowText -notmatch $pinnedLoginPattern) {
    throw 'Release workflow fixture must contain a SHA-pinned NuGet/login v1 action.'
}

. (Join-Path $PSScriptRoot 'Release.Common.ps1')

& $validator -WorkflowPath $resolvedWorkflow -ManifestPath $ManifestPath

$tempBase = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath())
$tempRoot = [System.IO.Path]::GetFullPath((Join-Path $tempBase "sdl3-cs-release-workflow-$([guid]::NewGuid().ToString('N'))"))
if (-not $tempRoot.StartsWith($tempBase, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Unsafe temporary workflow path: $tempRoot"
}

New-Item -ItemType Directory -Force -Path $tempRoot | Out-Null
$tempWorkflow = Join-Path $tempRoot 'release-native-packages.yml'

try {
    $manifest = Get-Content -LiteralPath $ManifestPath -Raw -Encoding UTF8 | ConvertFrom-Json -Depth 64
    $expectedPackageRevisionDefault = [int]$manifest.versioning.packageRevisionDefault
    $managedPackages = @(Get-ReleasePackageVersions -Manifest $manifest -PackageRevision $expectedPackageRevisionDefault |
        Where-Object { $_.Kind -eq 'managed' })
    if ($managedPackages.Count -ne 1) {
        throw "Expected exactly one managed package for release revision $expectedPackageRevisionDefault, got $($managedPackages.Count)."
    }

    $readmePath = Join-Path (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)) 'README-nuget.md'
    $readmeText = Get-Content -LiteralPath $readmePath -Raw -Encoding UTF8
    $expectedReleaseMarker = "SDL3-CS $($managedPackages[0].PackageVersion)"
    if (-not $readmeText.Contains($expectedReleaseMarker, [System.StringComparison]::Ordinal)) {
        throw "README-nuget.md does not identify the default managed release $($managedPackages[0].PackageVersion)."
    }

    $packageRevisionDefaultRegex = [regex]::new(
        '(?m)(?<prefix>^[ ]{6}package_revision:[ \t]*\r?\n(?:^[ ]{8,}[^\r\n]*\r?\n)*?^[ ]{8}default:[ \t]+)["'']?\d+["'']?[ \t]*\r?$'
    )

    $normalizedWorkflowText = $workflowText -replace "\r\n?", "`n"
    foreach ($lineEndingCase in @(
        [pscustomobject]@{ Name = 'LF'; NewLine = "`n" },
        [pscustomobject]@{ Name = 'CRLF'; NewLine = "`r`n" }
    )) {
        $lineEndingWorkflow = $normalizedWorkflowText.Replace("`n", $lineEndingCase.NewLine)
        [System.IO.File]::WriteAllText(
            $tempWorkflow,
            $lineEndingWorkflow,
            [System.Text.UTF8Encoding]::new($false)
        )
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null

        $lineEndingMatches = $packageRevisionDefaultRegex.Matches($lineEndingWorkflow)
        if ($lineEndingMatches.Count -ne 1) {
            throw "Expected exactly one package_revision default in $($lineEndingCase.Name) workflow; found $($lineEndingMatches.Count)."
        }
    }

    $setupJavaPin = 'uses: actions/setup-java@d1374f8ac74474200d16ef8ecee22c7ae7a51880 # v6.3.0'
    foreach ($stepName in @('Setup exact Java for Android bridge', 'Setup Java for Android package build')) {
        $pinnedStep = "- name: $stepName`n        $setupJavaPin"
        if (-not $normalizedWorkflowText.Contains($pinnedStep, [System.StringComparison]::Ordinal)) {
            throw "Release workflow fixture must pin setup-java in '$stepName'."
        }

        $unpinnedStep = "- name: $stepName`n        uses: actions/setup-java@v6.3.0"
        $unpinnedJavaWorkflow = $normalizedWorkflowText.Replace($pinnedStep, $unpinnedStep)
        Set-Content -LiteralPath $tempWorkflow -Value $unpinnedJavaWorkflow -Encoding UTF8
        Assert-WorkflowValidationFails -Description "unpinned setup-java in '$stepName'" -Action {
            & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
        }
    }

    $hardcodedAppleXcodeWorkflow = $workflowText.Replace(
        'xcode_path="/Applications/Xcode_${APPLE_XCODE_VERSION}.app"',
        'xcode_path="/Applications/Xcode_26.6.app"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $hardcodedAppleXcodeWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'hardcoded Apple Xcode path' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unpinnedAppleSdkWorkflow = $workflowText.Replace(
        'dotnet-version: ${{ needs.plan.outputs.apple_dotnet_sdk_version }}',
        'dotnet-version: 10.0.x'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unpinnedAppleSdkWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'unpinned Apple .NET SDK' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unactivatedAppleSdkWorkflow = $workflowText.Replace(
        'test -x "$DOTNET_ROOT/dotnet"',
        'test -f "$DOTNET_ROOT/dotnet"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unactivatedAppleSdkWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Apple .NET SDK executable gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unpinnedAppleSdkSelectionWorkflow = $workflowText.Replace(
        '"$DOTNET_ROOT/dotnet" new globaljson --sdk-version "$APPLE_DOTNET_SDK_VERSION" --roll-forward disable',
        '"$DOTNET_ROOT/dotnet" new globaljson --sdk-version "$APPLE_DOTNET_SDK_VERSION" --roll-forward latestFeature'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unpinnedAppleSdkSelectionWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Apple .NET SDK selection pin' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unpinnedAppleWorkloadWorkflow = $workflowText.Replace(
        'dotnet workload install ios tvos --version "$APPLE_DOTNET_WORKLOAD_VERSION"',
        'dotnet workload install ios tvos'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unpinnedAppleWorkloadWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'unpinned Apple workload set' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAppleXcodeBuildGateWorkflow = $workflowText.Replace(
        'test "$actual_xcode_build" = "$APPLE_XCODE_BUILD"',
        'test -n "$actual_xcode_build"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAppleXcodeBuildGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Apple Xcode build gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAppleWorkloadGateWorkflow = $workflowText.Replace(
        'test "$actual_workload_version" = "$APPLE_DOTNET_WORKLOAD_VERSION"',
        'test -n "$actual_workload_version"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAppleWorkloadGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Apple workload-set gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $packageRevisionDefaultMatches = $packageRevisionDefaultRegex.Matches($workflowText)
    if ($packageRevisionDefaultMatches.Count -ne 1) {
        throw "Expected exactly one package_revision default in release workflow; found $($packageRevisionDefaultMatches.Count)."
    }
    $mismatchedPackageRevisionDefault = $expectedPackageRevisionDefault + 1
    $mismatchedPackageRevisionWorkflow = $packageRevisionDefaultRegex.Replace(
        $workflowText,
        ('${prefix}"' + $mismatchedPackageRevisionDefault + '"'),
        1
    )
    Set-Content -LiteralPath $tempWorkflow -Value $mismatchedPackageRevisionWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'package_revision default differs from release manifest' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $x86HelperBuilder = Join-Path $PSScriptRoot 'New-ShaderCrossDxcSmokeHelper.ps1'
    $x86HelperSource = Join-Path $PSScriptRoot 'ShaderCrossDxcSmoke.cs'
    foreach ($requiredPath in @($x86HelperBuilder, $x86HelperSource)) {
        if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) {
            throw "Required win-x86 ShaderCross smoke helper file was not found: $requiredPath"
        }
    }

    if ($IsWindows) {
        $x86HelperPath = Join-Path $tempRoot 'ShaderCrossDxcSmoke-x86.exe'
        & $x86HelperBuilder -OutputPath $x86HelperPath | Out-Null
        if (-not (Test-Path -LiteralPath $x86HelperPath -PathType Leaf)) {
            throw "win-x86 ShaderCross smoke helper was not created: $x86HelperPath"
        }

        $x86HelperStdout = Join-Path $tempRoot 'ShaderCrossDxcSmoke-x86.stdout.txt'
        $x86HelperStderr = Join-Path $tempRoot 'ShaderCrossDxcSmoke-x86.stderr.txt'
        $x86HelperProcess = Start-Process `
            -FilePath $x86HelperPath `
            -Wait `
            -PassThru `
            -NoNewWindow `
            -RedirectStandardOutput $x86HelperStdout `
            -RedirectStandardError $x86HelperStderr
        if ($x86HelperProcess.ExitCode -ne 2) {
            throw "win-x86 ShaderCross smoke helper did not execute as an x86 process with the expected usage exit code 2; actual exit code: $($x86HelperProcess.ExitCode)"
        }
    }

    $missingWinX86SmokeWorkflow = $workflowText.Replace(
        " || matrix.rid == 'win-x86'",
        ''
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingWinX86SmokeWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'win-x86 omitted from ShaderCross DXC runtime smoke gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unpinnedWorkflow = [regex]::Replace(
        $workflowText,
        $pinnedLoginPattern,
        '        uses: NuGet/login@v1'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unpinnedWorkflow -Encoding UTF8

    Assert-WorkflowValidationFails -Description 'unpinned NuGet/login action' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $hardcodedNdkWorkflow = $workflowText.Replace(
        'ndk_version="$SDL3CS_ANDROID_NDK_VERSION"',
        'ndk_version="28.2.13676358"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $hardcodedNdkWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'hardcoded Android NDK version' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $environmentFallbackWorkflow = $workflowText.Replace(
        'ndk="$ANDROID_HOME/ndk/$ndk_version"',
        'ndk="${ANDROID_NDK_HOME:-$ANDROID_HOME/ndk/$ndk_version}"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $environmentFallbackWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'Android NDK environment fallback' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingRevisionGateWorkflow = $workflowText.Replace(
        'test "$actual_ndk_version" = "$ndk_version"',
        'test -n "$actual_ndk_version"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingRevisionGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Android NDK revision gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingPartialPublishGateWorkflow = $workflowText.Replace(
        'Partial native RID scope requires all publish flags to be false.',
        'Partial scope accepted.'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingPartialPublishGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing partial RID publish gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $narrowedDefaultRidWorkflow = $workflowText.Replace(
        '$requestedRids = $allRids',
        '$requestedRids = @($allRids | Where-Object { $_ -like ''android-*'' })'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $narrowedDefaultRidWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'empty native RID input narrowed below the full manifest' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingSelectedRidHandoffWorkflow = $workflowText.Replace(
        '$params.Rids = $selectedRids',
        '$null = $selectedRids'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingSelectedRidHandoffWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing selected RID assembly handoff' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingWikiBuildWorkflow = $workflowText.Replace(
        'dotnet build ./SDL3-CS/SDL3-CS.csproj -c Release /p:GeneratePackageOnBuild=false',
        'dotnet --info'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingWikiBuildWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing Wiki Release output build before readiness' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $wikiReleaseBuildCommand = 'dotnet build ./SDL3-CS/SDL3-CS.csproj -c Release /p:GeneratePackageOnBuild=false'
    $publishJobStart = $workflowText.IndexOf('  publish:', [System.StringComparison]::Ordinal)
    $managedBuildJobStart = $workflowText.IndexOf('  managed-build:', [System.StringComparison]::Ordinal)
    $publishWikiBuildIndex = if ($publishJobStart -ge 0) {
        $workflowText.IndexOf($wikiReleaseBuildCommand, $publishJobStart, [System.StringComparison]::Ordinal)
    }
    else {
        -1
    }
    if ($publishJobStart -lt 0 -or $managedBuildJobStart -le $publishJobStart -or
        $publishWikiBuildIndex -lt $publishJobStart -or $publishWikiBuildIndex -ge $managedBuildJobStart) {
        throw 'Release workflow fixture must contain the Wiki Release output build inside the publish job.'
    }
    $missingPublishWikiBuildWorkflow = $workflowText.Remove(
        $publishWikiBuildIndex,
        $wikiReleaseBuildCommand.Length
    ).Insert($publishWikiBuildIndex, 'dotnet --info')
    Set-Content -LiteralPath $tempWorkflow -Value $missingPublishWikiBuildWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing publish-job Wiki Release output build before readiness' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingBridgeBuildWorkflow = $workflowText.Replace(
        './.github/release-tools/Build-AndroidBridgeJar.ps1',
        './.github/release-tools/Build-AndroidBridgeJar-disabled.ps1'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingBridgeBuildWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing exact Android bridge rebuild' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingBridgeCandidateValidationWorkflow = $workflowText.Replace(
        './.github/release-tools/Test-AndroidBridgeJar.ps1 -JarPath $candidatePath -SourceRoot ''native-forks/SDL'' -SkipPinnedJarHashValidation',
        '$null = $candidatePath'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingBridgeCandidateValidationWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing host-built Android bridge semantic validation gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $latestBundletoolWorkflow = $workflowText.Replace(
        'bundletool/releases/download/$BUNDLETOOL_VERSION',
        'bundletool/releases/latest/download'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $latestBundletoolWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'latest bundletool fallback' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingBundletoolHashGateWorkflow = $workflowText.Replace(
        'test "$actual_bundletool_sha256" = "$BUNDLETOOL_SHA256"',
        'test -n "$actual_bundletool_sha256"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingBundletoolHashGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing bundletool SHA-256 gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $hardcodedSystemImageWorkflow = $workflowText.Replace(
        'ANDROID_16KB_SYSTEM_IMAGE: ${{ needs.plan.outputs.android_16kb_system_image }}',
        'ANDROID_16KB_SYSTEM_IMAGE: system-images;android-35;google_apis_ps16k;x86_64'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $hardcodedSystemImageWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'hardcoded Android 16 KB system image' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingRuntimeSmokeWorkflow = $workflowText.Replace(
        './.github/release-tools/Test-Android16KbRuntime.ps1',
        './.github/release-tools/Test-Android16KbRuntime-disabled.ps1'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingRuntimeSmokeWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing Android 16 KB runtime smoke' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $unboundedEmulatorWorkflow = $workflowText.Replace(
        'for attempt in $(seq 1 60); do',
        'while true; do'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $unboundedEmulatorWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'unbounded Android emulator device wait' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAvdHomeWorkflow = $workflowText.Replace(
        'avd_home="$RUNNER_TEMP/android-avd"',
        'avd_home="$HOME/.android/avd"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAvdHomeWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing persistent Android AVD home' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAvdEnvironmentHandoffWorkflow = $workflowText.Replace(
        'echo "ANDROID_AVD_HOME=$avd_home" >> "$GITHUB_ENV"',
        'echo "ANDROID_AVD_HOME=$avd_home"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAvdEnvironmentHandoffWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing Android AVD environment handoff' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAvdEnvironmentExportWorkflow = $workflowText.Replace(
        'export ANDROID_AVD_HOME="$avd_home"',
        'test -n "$avd_home"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAvdEnvironmentExportWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing Android AVD environment export' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingExplicitAvdPathWorkflow = $workflowText.Replace(
        '--path "$ANDROID_AVD_HOME/sdl3cs-16kb.avd"',
        '--path "$HOME/.android/avd/sdl3cs-16kb.avd"'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingExplicitAvdPathWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing explicit persistent Android AVD path' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }

    $missingAvdVisibilityGateWorkflow = $workflowText.Replace(
        '"$emulator" -list-avds | grep -Fx ''sdl3cs-16kb''',
        'echo sdl3cs-16kb'
    )
    Set-Content -LiteralPath $tempWorkflow -Value $missingAvdVisibilityGateWorkflow -Encoding UTF8
    Assert-WorkflowValidationFails -Description 'missing Android AVD visibility gate' -Action {
        & $validator -WorkflowPath $tempWorkflow -ManifestPath $ManifestPath *> $null
    }
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        $resolvedTempRoot = [System.IO.Path]::GetFullPath($tempRoot)
        if (-not $resolvedTempRoot.StartsWith($tempBase, [System.StringComparison]::OrdinalIgnoreCase) -or
            -not ([System.IO.Path]::GetFileName($resolvedTempRoot)).StartsWith('sdl3-cs-release-workflow-', [System.StringComparison]::Ordinal)) {
            throw "Refusing to remove unsafe temporary workflow path: $resolvedTempRoot"
        }

        Remove-Item -LiteralPath $resolvedTempRoot -Recurse -Force
    }
}

Write-Host 'Release workflow tests passed.'
