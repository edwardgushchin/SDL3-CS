#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetNumPropertiesImport(IntPtr library)
    {
        Check(library, "SDL_GetNumProperties", "GetNumProperties", typeof(int), typeof(uint));
    }
}
#endif
