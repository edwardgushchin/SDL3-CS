#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void CreateTrayWithPropertiesImport(IntPtr library)
    {
        Check(library, "SDL_CreateTrayWithProperties", "CreateTrayWithProperties", typeof(IntPtr), typeof(uint));
    }

    internal static void GetTrayIconRectImport(IntPtr library)
    {
        Check(
            library, "SDL_GetTrayIconRect", "GetTrayIconRect",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.Rect*));
    }

    internal static void GetTrayVisibleImport(IntPtr library)
    {
        Check(library, "SDL_GetTrayVisible", "GetTrayVisible", typeof(bool), typeof(IntPtr));
    }

    internal static void SetTrayMenuOpenCallbackImport(IntPtr library)
    {
        Check(
            library, "SDL_SetTrayMenuOpenCallback", "SetTrayMenuOpenCallback",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.TrayMenuOpenCallback),
            typeof(IntPtr));

        var received = (IntPtr.Zero, IntPtr.Zero, false);
        global::SDL3.SDL.TrayMenuOpenCallback callback = (data, value, state) =>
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

    internal static void SetTrayVisibleImport(IntPtr library)
    {
        Check(library, "SDL_SetTrayVisible", "SetTrayVisible", typeof(bool), typeof(IntPtr), typeof(bool));
    }

    internal static void ShowTrayMenuImport(IntPtr library)
    {
        Check(
            library, "SDL_ShowTrayMenu", "ShowTrayMenu",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FPoint*));
    }
}
#endif
