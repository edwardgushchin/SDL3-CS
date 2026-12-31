#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void HasSVE2Import(IntPtr library)
    {
        Check(library, "SDL_HasSVE2", "HasSVE2", typeof(bool));
    }
}
#endif
