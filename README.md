<p align="center">
  <img src="./logo.png?raw=true" alt="SDL3#" width="520">
</p>

<h3 align="center">Modern C# bindings for SDL3 and its companion libraries.</h3>

<p align="center">
  Build cross-platform .NET applications with SDL3, SDL_image, SDL_ttf, SDL_mixer, SDL_net, and SDL_shadercross.
</p>

<p align="center">
  <a href="https://github.com/edwardgushchin/SDL3-CS/actions/workflows/ci.yml" title="Is CI passing on main?"><img alt="CI status on main" src="https://img.shields.io/github/actions/workflow/status/edwardgushchin/SDL3-CS/ci.yml?branch=main&amp;label=CI&amp;logo=githubactions&amp;logoColor=white&amp;style=flat&amp;labelColor=334155"></a>
  <a href="https://www.nuget.org/packages/SDL3-CS" title="Which version is available on NuGet?"><img alt="NuGet version of SDL3-CS" src="https://img.shields.io/nuget/v/SDL3-CS?label=NuGet&amp;logo=nuget&amp;logoColor=white&amp;style=flat&amp;labelColor=334155&amp;color=0369a1"></a>
  <a href="https://www.nuget.org/packages/SDL3-CS#versions-body-tab" title="How many times has SDL3-CS been downloaded?"><img alt="Downloads of SDL3-CS on NuGet" src="https://img.shields.io/nuget/dt/SDL3-CS?label=Downloads&amp;style=flat&amp;labelColor=334155&amp;color=0369a1"></a>
  <a href="https://github.com/edwardgushchin/SDL3-CS/graphs/contributors" title="How many people have contributed?"><img alt="Contributors on GitHub" src="https://img.shields.io/github/contributors/edwardgushchin/SDL3-CS?label=Contributors&amp;style=flat&amp;labelColor=334155&amp;color=0369a1"></a>
  <a href="https://github.com/edwardgushchin/SDL3-CS/commits/main/" title="When was the last commit to main?"><img alt="Last commit to main" src="https://img.shields.io/github/last-commit/edwardgushchin/SDL3-CS/main?label=Last%20Commit&amp;style=flat&amp;labelColor=334155&amp;color=0369a1"></a>
</p>

<p align="center">
  <a href="#-versioning-and-native-compatibility" title="Which SDL version do the bindings target?"><img alt="SDL3 target 3.4.22" src="https://img.shields.io/badge/SDL3%20Target-3.4.22-6545b5?style=flat&amp;labelColor=334155"></a>
  <a href="#-supported-platforms" title="Which .NET versions can I use?"><img alt=".NET 7, 8, 9, and 10" src="https://img.shields.io/badge/.NET-7%20%7C%208%20%7C%209%20%7C%2010-6545b5?style=flat&amp;labelColor=334155"></a>
  <a href="./SDL3-CS/SDL3-CS.csproj" title="Which C# version does the wrapper use?"><img alt="C# 14" src="https://img.shields.io/badge/C%23-14-6545b5?style=flat&amp;labelColor=334155"></a>
  <a href="#-supported-platforms" title="Which .NET versions support Native AOT with SDL3-CS?"><img alt="Native AOT compatibility on .NET 8 and later" src="https://img.shields.io/badge/Native%20AOT-.NET%208%2B-6545b5?style=flat&amp;labelColor=334155"></a>
  <a href="./LICENSE" title="Which license applies to SDL3-CS?"><img alt="License – zlib" src="https://img.shields.io/badge/License-zlib-6545b5?style=flat&amp;labelColor=334155"></a>
</p>

<p align="center">
  <a href="#-versioning-and-native-compatibility" title="Which SDL_image version do the bindings target?"><img alt="SDL_image target 3.4.10" src="https://img.shields.io/badge/Image-3.4.10-2563b9?style=flat&amp;labelColor=334155"></a>
  <a href="#-versioning-and-native-compatibility" title="Which SDL_mixer version do the bindings target?"><img alt="SDL_mixer target 3.2.6" src="https://img.shields.io/badge/Mixer-3.2.6-2563b9?style=flat&amp;labelColor=334155"></a>
  <a href="#-versioning-and-native-compatibility" title="Which SDL_net version do the bindings target?"><img alt="SDL_net target 3.2.0" src="https://img.shields.io/badge/Net-3.2.0-2563b9?style=flat&amp;labelColor=334155"></a>
  <a href="#-versioning-and-native-compatibility" title="Which SDL_shadercross version do the bindings target?"><img alt="SDL_shadercross target 3.0.0" src="https://img.shields.io/badge/Shadercross-3.0.0-2563b9?style=flat&amp;labelColor=334155"></a>
  <a href="#-versioning-and-native-compatibility" title="Which SDL_ttf version do the bindings target?"><img alt="SDL_ttf target 3.2.2" src="https://img.shields.io/badge/TTF-3.2.2-2563b9?style=flat&amp;labelColor=334155"></a>
</p>

<p align="center">
  <a href="#-supported-platforms" title="Which desktop platforms can I target?"><img alt="PC – Windows, Linux, macOS" src="https://img.shields.io/badge/PC-Windows%20%7C%20Linux%20%7C%20MacOS-0f766e?style=flat&amp;labelColor=334155"></a>
  <a href="#-supported-platforms" title="Which mobile platforms can I target?"><img alt="Mobile – Android, iOS" src="https://img.shields.io/badge/Mobile-Android%20%7C%20iOS-0f766e?style=flat&amp;labelColor=334155"></a>
  <a href="#-supported-platforms" title="Which TV platforms use the Android and tvOS packages?"><img alt="TV – Android TV, tvOS" src="https://img.shields.io/badge/TV-AndroidTV%20%7C%20tvOS-0f766e?style=flat&amp;labelColor=334155"></a>
</p>

<p align="center">
  <a href="#-about">About</a> -
  <a href="#-versioning-and-native-compatibility">Versioning</a> -
  <a href="#-documentation">Documentation</a> -
  <a href="#-supported-platforms">Platforms</a> -
  <a href="#-installation">Installation</a> -
  <a href="#-examples">Examples</a> -
  <a href="#-projects-using-sdl3-cs">Projects</a> -
  <a href="#-feedback-and-contributions">Feedback</a> -
  <a href="#-license">License</a>
</p>

<p align="center">⭐ <a href="https://github.com/edwardgushchin/SDL3-CS">Star us on GitHub</a> - it motivates us a lot!</p>

## 🚀 About

SDL3# is a C# wrapper and native package set for SDL3. It gives .NET applications direct access to SDL3 APIs while keeping native runtime distribution predictable across desktop, mobile, and Apple TV targets.

The repository contains:

- managed C# bindings for SDL3, SDL_image, SDL_ttf, SDL_mixer, SDL_net, and SDL_shadercross;
- platform-specific native NuGet packages for Windows, Linux, macOS, Android, iOS, and tvOS;
- Android SDLActivity bridge bindings for managed Android applications;
- examples that cover window creation, rendering, input, audio, images, fonts, GPU usage, and mobile app setup;
- release tooling and tests that validate package layout, native assets, and wrapper metadata.

SDL3# is intended for developers who want low-level SDL3 access from modern .NET without maintaining a separate native binary distribution pipeline for every supported platform.

## 🔢 Versioning and Native Compatibility

SDL3# package versions follow the native SDL component versions. The first three version segments identify the upstream native component version. The final segment is the SDL3# package revision and may contain binding, packaging, or documentation fixes.

This source tree targets the following release lines:

| Component | Package pattern | Native target | Package line |
|-----------|-----------------|---------------|--------------|
| SDL3 managed bindings | `SDL3-CS` | SDL `3.4.22` | `3.4.22.x` |
| SDL3 native runtime | `SDL3-CS.{Platform}` | SDL `3.4.22` | `3.4.22.x` |
| SDL_image native runtime | `SDL3-CS.{Platform}.Image` | SDL_image `3.4.10` | `3.4.10.x` |
| SDL_ttf native runtime | `SDL3-CS.{Platform}.TTF` | SDL_ttf `3.2.2` | `3.2.2.x` |
| SDL_net native runtime | `SDL3-CS.{Platform}.Net` | SDL_net `3.2.0` | `3.2.0.x` |
| SDL_mixer native runtime | `SDL3-CS.{Platform}.Mixer` | SDL_mixer `3.2.6` | `3.2.6.x` |
| SDL_shadercross native runtime | `SDL3-CS.{Platform}.Shadercross` | SDL_shadercross `3.0.0` | `3.0.0.x` |

`{Platform}` is one of `Windows`, `Linux`, `MacOS`, `Android`, `iOS`, or `tvOS`.

Published NuGet packages can lag behind the development state in `main` while native packages are being assembled. The NuGet badge, package pages, and [GitHub Releases](https://github.com/edwardgushchin/SDL3-CS/releases) are authoritative for what is currently published.

## 📚 Documentation

Project documentation lives in the [SDL3-CS Wiki](https://github.com/edwardgushchin/SDL3-CS/wiki). Use the wiki, examples, and [GitHub Releases](https://github.com/edwardgushchin/SDL3-CS/releases) for version notes, migration guidance, platform details, and release documentation.

For upstream SDL API documentation, see the official [SDL3 Wiki](https://wiki.libsdl.org/SDL3/FrontPage).

## 🧭 Supported Platforms

The managed `SDL3-CS` wrapper targets .NET 7, .NET 8, .NET 9, and .NET 10.

The wrapper declares Native AOT compatibility for .NET 8 and later.
[Linux x64 CI](.github/workflows/ci.yml) builds the wrapper with the AOT and
trimming analyzers enabled for those targets, then publishes and runs a .NET 8
Native AOT console app that checks the SDL version and event subsystem using
the repository's Linux x64 SDL3 library.

Official native package families are built for the following release targets:

| Platform family | Package suffix | Supported RIDs / ABIs | Notes |
|-----------------|----------------|------------------------|-------|
| Windows | `Windows` | `win-x86`, `win-x64`, `win-arm64` | Dynamic SDL libraries for desktop Windows apps. |
| Linux | `Linux` | `linux-x64`, `linux-arm64` | Built against glibc 2.28 or newer. |
| macOS | `MacOS` | `osx-x64`, `osx-arm64` | Dynamic SDL libraries for Intel and Apple Silicon macOS apps. |
| Android | `Android` | `android-arm` (`armeabi-v7a`), `android-arm64` (`arm64-v8a`), `android-x86` (`x86`), `android-x64` (`x86_64`) | Includes SDL Android bridge bindings and ABI-specific native libraries. |
| iOS | `iOS` | `ios-arm64`, `iossimulator-arm64`, `iossimulator-x64` | Static native assets are linked through package build targets. |
| tvOS | `tvOS` | `tvos-arm64`, `tvossimulator-arm64`, `tvossimulator-x64` | Static native assets are linked through package build targets. |

Other platforms can use the managed bindings if the application supplies compatible SDL native libraries manually.

## 📝 Installation

Install the managed bindings:

```bash
dotnet add package SDL3-CS
```

Add the native package for your target platform:

```bash
dotnet add package SDL3-CS.Windows
```

Replace `Windows` with the package suffix for your target platform:

| Target platform | Package suffix |
|-----------------|----------------|
| Windows | `Windows` |
| Linux | `Linux` |
| macOS | `MacOS` |
| Android | `Android` |
| iOS | `iOS` |
| tvOS | `tvOS` |

Optional SDL companion libraries use the same platform suffix:

```bash
dotnet add package SDL3-CS.Windows.Image
dotnet add package SDL3-CS.Windows.TTF
dotnet add package SDL3-CS.Windows.Net
dotnet add package SDL3-CS.Windows.Mixer
dotnet add package SDL3-CS.Windows.Shadercross
```

Use the same platform suffix for every SDL3# package in the same application.

### Android

Android applications that use SDL video, surfaces, input, or the full SDL lifecycle should reference `SDL3-CS.Android` and use `MainActivity : Org.Libsdl.App.SDLActivity` with a managed `Main()` override. The Android package includes the SDL Java bridge bindings and ABI-specific `libSDL3.so` files.

Audio-only applications can keep an existing Android Activity, including `AvaloniaMainActivity`, initialize the smaller SDL JNI/context bridge, and initialize only `SDL.InitFlags.Audio`. See the runnable [Avalonia + SDL_mixer audio example](SDL3-CS.Examples/Android/AndroidAvaloniaMixerAudio/README.md) for lifecycle, error handling, and an emulator/device smoke test. This narrower setup does not provide an SDL video surface inside the existing Activity.

### Build from Source

```bash
git clone https://github.com/edwardgushchin/SDL3-CS
cd SDL3-CS
dotnet build SDL3-CS.sln -c Release
```

### SDL_net loopback

Install the base runtime and its matching `.Net` package. For example, use `SDL3-CS.Windows` with `SDL3-CS.Windows.Net`. The following example resolves only the local IPv4 address. Change it to `::1` for IPv6.

```csharp
using SDL3;

if (!Net.Init())
{
    throw new InvalidOperationException(SDL.GetError());
}

try
{
    var address = Net.ResolveHostname("127.0.0.1");
    if (address == 0)
    {
        throw new InvalidOperationException(SDL.GetError());
    }

    try
    {
        var status = Net.WaitUntilResolved(address, 5000);
        if (status == Net.Status.Success)
        {
            Console.WriteLine(Net.GetAddressString(address));
        }
        else if (status == Net.Status.Waiting)
        {
            Console.WriteLine("Resolution timed out.");
        }
        else
        {
            throw new InvalidOperationException(SDL.GetError());
        }
    }
    finally
    {
        Net.UnrefAddress(address);
    }
}
finally
{
    Net.Quit();
}
```

`GetAddressString` copies borrowed UTF-8 text. `GetAddressBytes` returns a borrowed native socket address, including the family and port. Release the extra reference from `GetStreamSocketAddress` with `UnrefAddress`. A successful accept or receive can return a zero handle when nothing is ready. Destroy each received datagram after use. Its buffer and sender address belong to the packet.

See the [TCP and UDP loopback test](SDL3-CS.Tests/Net/PInvoke.cs) for bounded waits, packet access, and cleanup on both address families.

### Managed Main Callbacks

SDL3-CS can generate the application entry point for SDL's main-callback lifecycle. Implement `SDL.IMainCallbacks<TSelf>` on a partial class and opt in with `[SDL.GenerateMain]`:

```csharp
using SDL3;

[SDL.GenerateMain]
internal sealed partial class Game : SDL.IMainCallbacks<Game>
{
    public static SDL.AppResult AppInit(out Game? appState, string[] args)
    {
        appState = new Game();
        return SDL.AppResult.Continue;
    }

    public SDL.AppResult AppIterate() => SDL.AppResult.Continue;

    public SDL.AppResult AppEvent(ref SDL.Event @event) =>
        (SDL.EventType)@event.Type == SDL.EventType.Quit
            ? SDL.AppResult.Success
            : SDL.AppResult.Continue;

    public void AppQuit(SDL.AppResult result)
    {
    }
}
```

The package generator creates `Main(string[] args)` and calls `SDL.RunMainCallbacks<Game>`. The runner manages the native app-state handle, callback lifetime, argument conversion, cleanup, and managed exception boundary. The existing low-level callback APIs remain available for applications that need direct control.

## 🎓 Examples

```csharp
using SDL3;

namespace Create_Window;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        if (!SDL.Init(SDL.InitFlags.Video))
        {
            SDL.LogError(SDL.LogCategory.System, $"SDL could not initialize: {SDL.GetError()}");
            return;
        }

        if (!SDL.CreateWindowAndRenderer("SDL3 Create Window", 800, 600, 0, out var window, out var renderer))
        {
            SDL.LogError(SDL.LogCategory.Application, $"Error creating window and rendering: {SDL.GetError()}");
            return;
        }

        SDL.SetRenderDrawColor(renderer, 100, 149, 237, 255);

        var loop = true;

        while (loop)
        {
            while (SDL.PollEvent(out var e))
            {
                if ((SDL.EventType)e.Type == SDL.EventType.Quit)
                {
                    loop = false;
                }
            }

            SDL.RenderClear(renderer);
            SDL.RenderPresent(renderer);
        }

        SDL.DestroyRenderer(renderer);
        SDL.DestroyWindow(window);

        SDL.Quit();
    }
}
```

More examples can be found in [SDL3-CS.Examples](https://github.com/edwardgushchin/SDL3-CS/tree/main/SDL3-CS.Examples).

## 🌟 Projects Using SDL3-CS

- [3DEngine](https://github.com/EggyStudio/3DEngine) — a C# 3D engine and editor built with Vulkan and SDL3.
- [AITD-tools](https://github.com/tigrouind/AITD-tools) — disassemblers and utilities for classic Alone in the Dark games.
- [Bliss](https://github.com/MrScautHD/Bliss) — a cross-platform .NET rendering framework.
- [Call of Duty Alt Launcher](https://github.com/framilano/CallofDutyAltLauncher) — an offline launcher for custom Call of Duty clients.
- [concrete](https://github.com/sjoerdev/concrete) — a modern .NET game engine.
- [Cut the Rope: DX](https://github.com/yell0wsuit/cuttherope-dx) — a fan-made enhancement of the Cut the Rope PC game.
- [Dead Cells Core Modding](https://github.com/dead-cells-core-modding/core) — a modding API and loader for Dead Cells.
- [Electron2D](https://github.com/edwardgushchin/Electron2D) — an agent-native, cross-platform C# 2D game engine.
- [Genouka UndertaleModTool](https://github.com/Genouka/UndertaleModTool) — an UndertaleModTool fork with an Avalonia desktop frontend.
- [OpenUtau](https://github.com/openutau/OpenUtau) — an open-source singing synthesis editor.
- [QBX](https://github.com/logiclrd/QBX) — a cross-platform reimplementation of QuickBASIC 7.1.
- [Win32Emu](https://github.com/archanox/Win32Emu) — a cross-platform emulator for classic Windows executables.

## 🤝 Feedback and Contributions

Found a bug or have an idea? Open an [issue](https://github.com/edwardgushchin/SDL3-CS/issues) or start a [discussion](https://github.com/edwardgushchin/SDL3-CS/discussions).

Before contributing, read the [contribution guide](CONTRIBUTING.md). Please follow the [Code of Conduct](CODE_OF_CONDUCT.md) in all project interactions.

For usage help, see the [support guide](SUPPORT.md). Report suspected vulnerabilities privately according to the [security policy](SECURITY.md); do not disclose them in a public issue.

You can contact the maintainer at [eduardgushchin@yandex.ru](mailto:eduardgushchin@yandex.ru) or join the [Telegram chat](https://t.me/sdl3cs) for questions and feedback.

## 💻 Contributors

<a href="https://github.com/edwardgushchin/SDL3-CS/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=edwardgushchin/SDL3-CS" alt="SDL3-CS contributors">
</a>

See the full list of [contributors](https://github.com/edwardgushchin/SDL3-CS/graphs/contributors) who participated in this project.

## 📃 License

SDL3 and SDL3# are released under the zlib license. See [LICENSE](LICENSE) for details.
