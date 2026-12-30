<p align="center">
  <img src="./logo.png?raw=true" alt="SDL3#" width="520">
</p>

<h3 align="center">Modern C# bindings for SDL3 and its companion libraries.</h3>

<p align="center">
  Use SDL3, SDL_image, SDL_ttf, SDL_mixer, SDL_net, and SDL_shadercross in cross-platform .NET apps.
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
  <a href="#-supported-platforms" title="Which .NET versions can I use?"><img alt=".NET 8, 9, 10, and 11" src="https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-6545b5?style=flat&amp;labelColor=334155"></a>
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

<p align="center">⭐ <a href="https://github.com/edwardgushchin/SDL3-CS">Star us on GitHub</a>! It keeps us going.</p>

## 🚀 About

SDL3# lets you call SDL3's low-level APIs directly from C#. The same managed bindings work on Windows, Linux, macOS, Android, iOS, and tvOS (Apple TV).

NuGet packages supply the native libraries for each platform, so you don't have to build and package SDL yourself. On Android, you can also use SDLActivity from C# through SDL's Java bridge.

The repository includes example apps, along with release tools and tests that check the package layout, native assets, and wrapper metadata.

## 🔢 Versioning and Native Compatibility

The first three numbers in each package version match the upstream library version this source tree targets. The fourth number is the SDL3# revision. It can change when we fix the bindings, packaging, or documentation.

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

While we build the native packages, `main` may target newer versions than you can install from NuGet. Check the NuGet badge, the package pages, and [GitHub Releases](https://github.com/edwardgushchin/SDL3-CS/releases) to see what's available.

## 📚 Documentation

The [SDL3-CS Wiki](https://github.com/edwardgushchin/SDL3-CS/wiki) and examples cover platform setup and migration. For changes in a specific version, see the release notes on [GitHub Releases](https://github.com/edwardgushchin/SDL3-CS/releases).

The official [SDL3 Wiki](https://wiki.libsdl.org/SDL3/FrontPage) documents the underlying C API.

## 🧭 Supported Platforms

The managed `SDL3-CS` wrapper on `main` targets .NET 8, 9, 10, and 11. It declares Native AOT compatibility for all four targets. We recommend .NET 10 LTS for new applications.

**[SDL3-CS 3.4.22.0](https://github.com/edwardgushchin/SDL3-CS/releases/tag/v3.4.22.0) is the last release for .NET 7.** If your app still targets .NET 7, stay on that package set until you can upgrade. The next release adds a dedicated .NET 11 assembly.

We will keep shipping .NET 8 and 9 assemblies through **June 30, 2027**. Microsoft has already [ended support for these runtimes](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). For future retirements, we will keep each target for at least six months after Microsoft ends support and give at least six months' notice before removing it.

[Linux x64 CI](.github/workflows/ci.yml) builds those targets with the AOT and trimming analyzers enabled. It then publishes and runs a .NET 8 Native AOT console app. The app uses the Linux x64 SDL3 library in this repository to check the SDL version and event subsystem.

Check that the native package for your platform includes your runtime identifier (RID) or Android ABI.

| Platform family | Package suffix | Supported RIDs / ABIs | Notes |
|-----------------|----------------|------------------------|-------|
| Windows | `Windows` | `win-x86`, `win-x64`, `win-arm64` | Dynamic SDL libraries for desktop Windows apps. |
| Linux | `Linux` | `linux-x64`, `linux-arm64` | Built against glibc 2.28 or newer. |
| macOS | `MacOS` | `osx-x64`, `osx-arm64` | Dynamic SDL libraries for Intel and Apple Silicon macOS apps. |
| Android | `Android` | `android-arm` (`armeabi-v7a`), `android-arm64` (`arm64-v8a`), `android-x86` (`x86`), `android-x64` (`x86_64`) | Includes SDL Android bridge bindings and ABI-specific native libraries. |
| iOS | `iOS` | `ios-arm64`, `iossimulator-arm64`, `iossimulator-x64` | Static native assets are linked through package build targets. |
| tvOS | `tvOS` | `tvos-arm64`, `tvossimulator-arm64`, `tvossimulator-x64` | Static native assets are linked through package build targets. |

On other platforms, you can use the managed bindings if you supply compatible native SDL libraries yourself.

## 📝 Installation

Install the managed bindings in your app project.

```bash
dotnet add package SDL3-CS
```

Next, add the native runtime for your target platform. This example targets Windows.

```bash
dotnet add package SDL3-CS.Windows
```

For other platforms, replace `Windows` with the corresponding package suffix.

| Target platform | Package suffix |
|-----------------|----------------|
| Windows | `Windows` |
| Linux | `Linux` |
| macOS | `MacOS` |
| Android | `Android` |
| iOS | `iOS` |
| tvOS | `tvOS` |

The companion libraries are optional. Add the ones your app needs, using the same platform suffix as the native runtime.

```bash
dotnet add package SDL3-CS.Windows.Image
dotnet add package SDL3-CS.Windows.TTF
dotnet add package SDL3-CS.Windows.Net
dotnet add package SDL3-CS.Windows.Mixer
dotnet add package SDL3-CS.Windows.Shadercross
```

### Android

If your app uses SDL video, surfaces, input, or the full SDL lifecycle, reference `SDL3-CS.Android`. Declare `MainActivity : Org.Libsdl.App.SDLActivity` and override `Main()` in C#. The package includes the SDL Java bridge bindings and a `libSDL3.so` file for each supported ABI.

If you only need SDL for audio, you can keep your existing Activity, including `AvaloniaMainActivity`. Set up the SDL JNI bridge with your Android context, then initialize SDL with just `SDL.InitFlags.Audio`. This setup doesn't create an SDL video surface in your Activity.

The [Avalonia + SDL_mixer audio example](SDL3-CS.Examples/Android/AndroidAvaloniaMixerAudio/README.md) shows how to handle Activity lifecycle events and errors. You can run its smoke test on an emulator or a device.

### Build from Source

Install the .NET 11 SDK to build all targets. The examples still target .NET 10.

```bash
git clone https://github.com/edwardgushchin/SDL3-CS
cd SDL3-CS
dotnet build SDL3-CS.sln -c Release
```

### SDL_net loopback

Install the base runtime and the matching `.Net` package. On Windows, use `SDL3-CS.Windows` and `SDL3-CS.Windows.Net`.

This example resolves the IPv4 loopback address. To try IPv6, change the address to `::1`.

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

`GetAddressString` copies the borrowed UTF-8 text into a managed string. `GetAddressBytes` returns a borrowed pointer to the native socket address, including the address family and port. Keep the address alive while you use that pointer.

`GetStreamSocketAddress` gives you an extra reference to the address. Release it with `UnrefAddress` when you're done.

An accept or receive call can succeed and still return a zero handle if nothing is ready. Each datagram owns its buffer and sender address. Destroy the datagram when you're done with both.

The [TCP and UDP loopback test](SDL3-CS.Tests/Net/PInvoke.cs) shows how to set timeouts, read packets, and clean up resources with both IPv4 and IPv6.

### Managed Main Callbacks

If you use SDL's main callbacks, SDL3-CS can generate your app's entry point. Implement `SDL.IMainCallbacks<TSelf>` on a partial class and mark it with `[SDL.GenerateMain]`.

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

In this example, the generator creates a `Main(string[] args)` method that calls `SDL.RunMainCallbacks<Game>`. The runner converts the arguments, keeps the callbacks alive, and manages the native handle for the app state. It also cleans up resources and keeps managed exceptions from crossing into native code.

If you need direct control, you can still use the low-level callback APIs.

## 🎓 Examples

This program opens an 800 × 600 window, fills it with cornflower blue, and handles events until you close the window.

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

The projects in [SDL3-CS.Examples](https://github.com/edwardgushchin/SDL3-CS/tree/main/SDL3-CS.Examples) show how to create windows, render graphics, handle input, play audio, load images and fonts, use the GPU, and set up a mobile app.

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

For help using SDL3-CS, see the [support guide](SUPPORT.md).

If you suspect a vulnerability, follow the [security policy](SECURITY.md) to report it privately. Don't disclose it in a public issue.

For questions or feedback, email the maintainer at [eduardgushchin@yandex.ru](mailto:eduardgushchin@yandex.ru) or join the [Telegram chat](https://t.me/sdl3cs).

## 💻 Contributors

<a href="https://github.com/edwardgushchin/SDL3-CS/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=edwardgushchin/SDL3-CS" alt="SDL3-CS contributors">
</a>

See the full list of [contributors](https://github.com/edwardgushchin/SDL3-CS/graphs/contributors).

## 📃 License

SDL3 and SDL3# are released under the zlib license. See [LICENSE](LICENSE) for details.
