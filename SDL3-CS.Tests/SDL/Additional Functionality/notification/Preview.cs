#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void RemoveNotificationImport(IntPtr library)
    {
        Check(library, "SDL_RemoveNotification", "RemoveNotification", typeof(bool), typeof(uint));
    }

    internal static void RequestNotificationPermissionImport(IntPtr library)
    {
        Check(library, "SDL_RequestNotificationPermission", "RequestNotificationPermission", typeof(bool));
    }

    internal static void ShowNotificationImport(IntPtr library)
    {
        Check(
            library, "SDL_ShowNotification", "ShowNotification",
            typeof(uint),
            typeof(string),
            typeof(string),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.NotificationAction*),
            typeof(int));
    }

    internal static void ShowNotificationWithPropertiesImport(IntPtr library)
    {
        Check(
            library, "SDL_ShowNotificationWithProperties", "ShowNotificationWithProperties",
            typeof(uint),
            typeof(uint));
    }
}
#endif
