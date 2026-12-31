#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GamepadHasCapSenseImport(IntPtr library)
    {
        Check(
            library, "SDL_GamepadHasCapSense", "GamepadHasCapSense",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GamepadCapSenseType));
    }

    internal static void GetGamepadCapSenseImport(IntPtr library)
    {
        Check(
            library, "SDL_GetGamepadCapSense", "GetGamepadCapSense",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GamepadCapSenseType));
    }
}
#endif
