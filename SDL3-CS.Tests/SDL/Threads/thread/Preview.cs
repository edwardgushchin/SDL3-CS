#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetCurrentThreadNameImport(IntPtr library)
    {
        Check(library, "SDL_GetCurrentThreadName", "GetCurrentThreadName", typeof(IntPtr));
    }
}
#endif
