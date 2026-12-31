#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string GlobalVideoWaylandSessionIDString = "SDL.video.wayland.session_id";
        public const string WindowCreateMousePassthroughBoolean = "SDL.window.create.mouse_passthrough";
        public const string WindowCreateWaylandWindowIDString = "SDL.window.create.wayland.window_id";
        public const string WindowCreateWaylandEnableInsetsBoolean = "SDL.window.create.wayland.enable_insets";
        public const string WindowCreateWin32StyleExNumber = "SDL.window.create.win32.style_ex";
        public const string WindowOpenHarmonyXcomponentPointer = "SDL.window.openharmony.xcomponent";
        public const string WindowOpenHarmonyWindowPointer = "SDL.window.openharmony.window";
        public const string WindowOpenHarmonySurfacePointer = "SDL.window.openharmony.surface";
        public const string WindowWaylandWindowIDString = "SDL.window.wayland.window_id";
        public const string WindowWaylandBorderInsetLeftNumber = "SDL.window.wayland.border_inset_left";
        public const string WindowWaylandBorderInsetTopNumber = "SDL.window.wayland.border_inset_top";
        public const string WindowWaylandBorderInsetRightNumber = "SDL.window.wayland.border_inset_right";
        public const string WindowWaylandBorderInsetBottomNumber = "SDL.window.wayland.border_inset_bottom";
    }

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetWindowMousePassthrough(SDL_Window *window, bool passthrough);</code>
    /// <summary>
    /// Enable or disable mouse passthrough for a window.
    /// <para>This will add or remove the window's `<see cref="WindowFlags.MousePassthrough"/>` flag.</para>
    /// <para>When enabled, the window will lose mouse focus and will not get any further
    /// mouse, pen, or touch events (except release events for buttons held down at
    /// the time) and clicks in the window will go through and hit windows behind
    /// it.</para>
    /// </summary>
    /// <param name="window">the window to set mouse passthrough for.</param>
    /// <param name="passthrough"><c>true</c> to make the window transparent to mouse input,
    ///                    <c>false</c> to accept mouse input.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetWindowMousePassthrough")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowMousePassthrough(
        IntPtr window,
        [MarshalAs(UnmanagedType.I1)] bool passthrough);
}
#endif
