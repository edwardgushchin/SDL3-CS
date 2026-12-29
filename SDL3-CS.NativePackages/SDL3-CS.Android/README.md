# SDL3-CS.Android

<p align="center">
  <img alt="Android native package" src="https://img.shields.io/badge/platform-Android-555?style=flat-square">
  <img alt="SDL3" src="https://img.shields.io/badge/component-SDL3-239120?style=flat-square">
  <img alt="SDL 3.4.22" src="https://img.shields.io/badge/native-SDL%203.4.22-004880?style=flat-square">
</p>

`SDL3-CS.Android` contains base SDL runtime libraries required by SDL3-CS applications for Android applications that use SDL3-CS.

## When To Use This Package

Use this package when a .NET application targets Android and needs windowing, events, rendering, audio, input, files, threading, timers, and the rest of the core SDL3 API. Keep all SDL3-CS packages in the same application on the same platform family; do not mix `SDL3-CS.Android` with native packages from another platform family.

## Native Version

| Package | Native library version | Package line |
|---------|------------------------|--------------|
| `SDL3-CS.Android` | SDL 3.4.22 | `3.4.22.x` |

## Supported Runtime Identifiers

- `android-arm`
- `android-arm64`
- `android-x86`
- `android-x64`

## Package Contents

- `runtimes/<rid>/native/` assets for each supported runtime identifier.
- `buildTransitive/SDL3-CS.Android.targets` for package-time native asset integration.
- `README.md`, `LICENSE`, and the SDL3-CS package icon for NuGet display.
- No application entry point and no managed SDL wrapper API beyond any bridge bindings required by the platform.

Native asset mode: Android ABI-specific native libraries and, for the base package, SDLActivity bridge bindings.

## Android Bridge

The base Android package also includes the SDL Java bridge binding. Apps that use SDL video, surfaces, input, or the full SDL lifecycle can inherit from `Org.Libsdl.App.SDLActivity`, override `GetLibraries()` to load `SDL3`, and run managed SDL code from the activity `Main()` override. See [`AndroidCircularColorFade`](../../SDL3-CS.Examples/Android/AndroidCircularColorFade/README.md).

Audio-only apps can retain an existing Activity, including `AvaloniaMainActivity`, and initialize the smaller JNI/context bridge before initializing `SDL.InitFlags.Audio`. The [`AndroidAvaloniaMixerAudio`](../../SDL3-CS.Examples/Android/AndroidAvaloniaMixerAudio/README.md) example demonstrates the supported scope, error propagation, pause/resume/cleanup order, and a deterministic device smoke test. This integration does not embed an SDL video surface in the existing Activity.

## Installation

```powershell
dotnet add package SDL3-CS
dotnet add package SDL3-CS.Android
```

## Companion Packages

| Package | Native component | Use when you need |
|---------|------------------|-------------------|
| `SDL3-CS.Android` | SDL 3.4.22 | Core SDL3 runtime assets. |
| `SDL3-CS.Android.Image` | SDL_image 3.4.10 | Image loading and saving. |
| `SDL3-CS.Android.TTF` | SDL_ttf 3.2.2 | Font and text rendering APIs. |
| `SDL3-CS.Android.Mixer` | SDL_mixer 3.2.6 | Music and mixer playback APIs. |
| `SDL3-CS.Android.Shadercross` | SDL_shadercross 3.0.0 | Shader translation APIs. |

## Build From This Repository

From the repository root:

```powershell
dotnet pack .\SDL3-CS.NativePackages\SDL3-CS.Android\SDL3-CS.Android.csproj -c Release
```

The release pipeline populates the `lib/<rid>/` folders before packaging. A local pack without those native assets is useful only for metadata validation.

## Verification Checklist

- The package RID list matches the release manifest and native artifact layout.
- `PackageReadmeFile` points to this README.
- `buildTransitive` targets are packed under `buildTransitive/$(PackageId).targets`.
- Applications reference `SDL3-CS` plus the matching Android native package family.

## Related Documentation

- [Repository README](../../README.md)
- [Managed wrapper project](../../SDL3-CS/README.md)
- [SDL3-CS Wiki](https://github.com/edwardgushchin/SDL3-CS/wiki)
- [NuGet package search](https://www.nuget.org/profiles/edwardgushchin)
