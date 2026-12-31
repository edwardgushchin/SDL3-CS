#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetCachePathImport(IntPtr library)
    {
        Check(library, "SDL_GetCachePath", "GetCachePath", typeof(IntPtr), typeof(string), typeof(string));
    }
}
#endif
