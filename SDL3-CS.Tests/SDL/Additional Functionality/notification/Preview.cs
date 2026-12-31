#if SDL_PREVIEW
using System.Reflection;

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

        var parameters = typeof(global::SDL3.SDL).GetMethod("ShowNotification")!.GetParameters();
        var context = new NullabilityInfoContext();
        TestAssert.Equal(NullabilityState.NotNull, context.Create(parameters[0]).ReadState, "Required title");
        TestAssert.Equal(NullabilityState.Nullable, context.Create(parameters[1]).ReadState, "Optional message");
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
