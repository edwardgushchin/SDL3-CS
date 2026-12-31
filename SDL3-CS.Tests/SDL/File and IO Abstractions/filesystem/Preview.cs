#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetCachePathImport(IntPtr library)
    {
        var method = typeof(global::SDL3.SDL).GetMethod("GetCachePath")!;
        var org = new System.Reflection.NullabilityInfoContext().Create(method.GetParameters()[0]);
        TestAssert.Equal(System.Reflection.NullabilityState.NotNull, org.ReadState, "Organization required");
        TestAssert.Equal(IntPtr.Zero, global::SDL3.SDL.GetCachePath("", "test"), "Empty organization");
        Check(library, "SDL_GetCachePath", "GetCachePath", typeof(IntPtr), typeof(string), typeof(string));
    }
}
#endif
