#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void EncodeURLImport(IntPtr library)
    {
        Check(library, "SDL_EncodeURL", "EncodeURL", typeof(IntPtr), typeof(string), typeof(string));
    }
}
#endif
