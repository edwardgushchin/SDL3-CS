#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void LoadJPGImport(IntPtr library)
    {
        Check(library, "SDL_LoadJPG", "LoadJPG", typeof(IntPtr), typeof(string));
    }

    internal static void LoadJPGIOImport(IntPtr library)
    {
        Check(library, "SDL_LoadJPG_IO", "LoadJPGIO", typeof(IntPtr), typeof(IntPtr), typeof(bool));
    }
}
#endif
