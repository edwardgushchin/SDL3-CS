#if SDL_PREVIEW
namespace SDL3;

public static partial class SDL
{
    public static partial class Hints
    {
        public const string AndroidAllowPersistentFolderAccess = "SDL_ANDROID_ALLOW_PERSISTENT_FOLDER_ACCESS";
        public const string AppleTVRemoteSwipeGestures = "SDL_APPLE_TV_REMOTE_SWIPE_GESTURES";
        public const string AudioDuckOthers = "SDL_AUDIO_DUCK_OTHERS";
        public const string DBUSPreferPortals = "SDL_DBUS_PREFER_PORTALS";
        public const string DosAllowDirectFramebuffer = "SDL_DOS_ALLOW_DIRECT_FRAMEBUFFER";
        public const string OpenXRLibrary = "SDL_OPENXR_LIBRARY";
        public const string JoystickAsync = "SDL_JOYSTICK_ASYNC";
        public const string JoystickAsyncUpdateInterval = "SDL_JOYSTICK_ASYNC_UPDATE_INTERVAL";
        public const string JoystickHIDAPIGamesir = "SDL_JOYSTICK_HIDAPI_GAMESIR";
        public const string MacUseGcmouse = "SDL_MAC_USE_GCMOUSE";
        public const string TextInputKeyboardMargin = "SDL_TEXTINPUT_KEYBOARD_MARGIN";
        public const string VideoEGLSwapTearingHint = "SDL_VIDEO_EGL_SWAP_TEARING_HINT";
        public const string VisionOSHDRHeadroomUi = "SDL_VISIONOS_HDR_HEADROOM_UI";
        public const string WindowsRawMouseNolegacy = "SDL_WINDOWS_RAW_MOUSE_NOLEGACY";
    }
}
#endif
