#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetDeviceFormFactorImport(IntPtr library)
    {
        Check(library, "SDL_GetDeviceFormFactor", "GetDeviceFormFactor", typeof(global::SDL3.SDL.FormFactor));
    }

    internal static void GetDeviceFormFactorNameImport(IntPtr library)
    {
        Check(
            library, "SDL_GetDeviceFormFactorName", "GetDeviceFormFactorName",
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FormFactor));
    }

    internal static void GetOpenHarmonyInternalStoragePathImport(IntPtr library)
    {
        Check(
            library, "SDL_GetOpenHarmonyInternalStoragePath", "GetOpenHarmonyInternalStoragePath",
            typeof(IntPtr));
    }

    internal static void GetOpenHarmonySDKVersionImport(IntPtr library)
    {
        Check(library, "SDL_GetOpenHarmonySDKVersion", "GetOpenHarmonySDKVersion", typeof(int));
    }

    internal static void IsGooglePlayOnPCImport(IntPtr library)
    {
        Check(library, "SDL_IsGooglePlayOnPC", "IsGooglePlayOnPC", typeof(bool));
    }

    internal static void IsPhoneImport(IntPtr library)
    {
        Check(library, "SDL_IsPhone", "IsPhone", typeof(bool));
    }

    internal static void IsUbuntuTouchImport(IntPtr library)
    {
        Check(library, "SDL_IsUbuntuTouch", "IsUbuntuTouch", typeof(bool));
    }

    internal static void RequestOpenHarmonyPermissionImport(IntPtr library)
    {
        Check(
            library, "SDL_RequestOpenHarmonyPermission", "RequestOpenHarmonyPermission",
            typeof(bool),
            typeof(string),
            typeof(global::SDL3.SDL.RequestOpenHarmonyPermissionCallback),
            typeof(IntPtr));

        var received = (IntPtr.Zero, IntPtr.Zero, false);
        global::SDL3.SDL.RequestOpenHarmonyPermissionCallback callback = (data, value, state) =>
        {
            received = (data, value, state);
        };
        var address = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate(callback);
        var invoke = (delegate* unmanaged[Cdecl]<IntPtr, IntPtr, byte, void>)address;
        invoke(1, 2, 1);
        TestAssert.Equal(((IntPtr)1, (IntPtr)2, true), received, "Callback set");
        invoke(3, 4, 0);
        TestAssert.Equal(((IntPtr)3, (IntPtr)4, false), received, "Callback cleared");
        GC.KeepAlive(callback);
    }
}
#endif
