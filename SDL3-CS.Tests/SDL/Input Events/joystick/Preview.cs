#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetJoystickSensorDataImport(IntPtr library)
    {
        Check(
            library, "SDL_GetJoystickSensorData", "GetJoystickSensorData",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.SensorType),
            typeof(float*),
            typeof(int));
    }

    internal static void GetJoystickSensorDataRateImport(IntPtr library)
    {
        Check(
            library, "SDL_GetJoystickSensorDataRate", "GetJoystickSensorDataRate",
            typeof(float),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.SensorType));
    }

    internal static void JoystickHasSensorImport(IntPtr library)
    {
        Check(
            library, "SDL_JoystickHasSensor", "JoystickHasSensor",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.SensorType));
    }

    internal static void JoystickSensorEnabledImport(IntPtr library)
    {
        Check(
            library, "SDL_JoystickSensorEnabled", "JoystickSensorEnabled",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.SensorType));
    }

    internal static void SetJoystickSensorEnabledImport(IntPtr library)
    {
        Check(
            library, "SDL_SetJoystickSensorEnabled", "SetJoystickSensorEnabled",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.SensorType),
            typeof(bool));
    }

    internal static void TryLockJoysticksImport(IntPtr library)
    {
        Check(library, "SDL_TryLockJoysticks", "TryLockJoysticks", typeof(bool));
    }
}
#endif
