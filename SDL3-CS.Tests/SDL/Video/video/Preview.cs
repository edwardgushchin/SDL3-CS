#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void SetWindowMousePassthroughImport(IntPtr library)
    {
        Check(
            library, "SDL_SetWindowMousePassthrough", "SetWindowMousePassthrough",
            typeof(bool),
            typeof(IntPtr),
            typeof(bool));
    }
}
#endif
