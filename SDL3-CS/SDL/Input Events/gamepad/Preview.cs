#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string GamepadContainerIDString = JoystickContainerIDString;
        public const string GamepadSystemGuideButtonBoolean = JoystickSystemGuideButtonBoolean;
    }

    public enum GamepadCapSenseType
    {
        Invalid = -1,
        LeftStick,
        RightStick,
        LeftGrip,
        RightGrip,
        Count
    }

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GamepadHasCapSense(SDL_Gamepad *gamepad, SDL_GamepadCapSenseType type);</code>
    /// <summary>
    /// Return whether a gamepad has a particular capsense.
    /// </summary>
    /// <param name="gamepad">the gamepad to query.</param>
    /// <param name="type">the type of capsense to query.</param>
    /// <returns><c>true</c> if the capsense exists, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetGamepadCapSense"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GamepadHasCapSense")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GamepadHasCapSense(IntPtr gamepad, GamepadCapSenseType type);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetGamepadCapSense(SDL_Gamepad *gamepad, SDL_GamepadCapSenseType type);</code>
    /// <summary>
    /// Get the current state of a capsense on a gamepad.
    /// </summary>
    /// <param name="gamepad">a gamepad.</param>
    /// <param name="type">the type of capsense to query.</param>
    /// <returns><c>true</c> if the capsense is touched, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GamepadHasCapSense"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetGamepadCapSense")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetGamepadCapSense(IntPtr gamepad, GamepadCapSenseType type);
}
#endif
