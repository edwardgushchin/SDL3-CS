#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void WGPUCreateSurfaceImport(IntPtr library)
    {
        Check(
            library, "SDL_WGPU_CreateSurface", "WGPUCreateSurface",
            typeof(bool),
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(IntPtr*));
    }

    internal static void WGPUDestroySurfaceImport(IntPtr library)
    {
        Check(library, "SDL_WGPU_DestroySurface", "WGPUDestroySurface", typeof(void), typeof(IntPtr));
    }
}
#endif
