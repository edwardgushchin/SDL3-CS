#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GDKResumeRendererImport(IntPtr library)
    {
        Check(library, "SDL_GDKResumeRenderer", "GDKResumeRenderer", typeof(void), typeof(IntPtr));
    }

    internal static void GDKSuspendRendererImport(IntPtr library)
    {
        Check(library, "SDL_GDKSuspendRenderer", "GDKSuspendRenderer", typeof(void), typeof(IntPtr));
    }

    internal static void GetRenderClipRectFloatImport(IntPtr library)
    {
        Check(
            library, "SDL_GetRenderClipRectFloat", "GetRenderClipRectFloat",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FRect*));
    }

    internal static void GetRenderHDRHeadroomImport(IntPtr library)
    {
        Check(
            library, "SDL_GetRenderHDRHeadroom", "GetRenderHDRHeadroom",
            typeof(bool),
            typeof(IntPtr),
            typeof(float*));
    }

    internal static void GetRenderViewportFloatImport(IntPtr library)
    {
        Check(
            library, "SDL_GetRenderViewportFloat", "GetRenderViewportFloat",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FRect*));
    }

    internal static void LoadTextureImport(IntPtr library)
    {
        Check(library, "SDL_LoadTexture", "LoadTexture", typeof(IntPtr), typeof(IntPtr), typeof(string));
    }

    internal static void LoadTextureIOImport(IntPtr library)
    {
        Check(
            library, "SDL_LoadTexture_IO", "LoadTextureIO",
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(bool));
    }

    internal static void SetGPURenderStateSamplerBindingsImport(IntPtr library)
    {
        Check(
            library, "SDL_SetGPURenderStateSamplerBindings", "SetGPURenderStateSamplerBindings",
            typeof(bool),
            typeof(IntPtr),
            typeof(int),
            typeof(global::SDL3.SDL.GPUTextureSamplerBinding*));
    }

    internal static void SetGPURenderStateStorageBuffersImport(IntPtr library)
    {
        Check(
            library, "SDL_SetGPURenderStateStorageBuffers", "SetGPURenderStateStorageBuffers",
            typeof(bool),
            typeof(IntPtr),
            typeof(int),
            typeof(IntPtr));
    }

    internal static void SetGPURenderStateStorageTexturesImport(IntPtr library)
    {
        Check(
            library, "SDL_SetGPURenderStateStorageTextures", "SetGPURenderStateStorageTextures",
            typeof(bool),
            typeof(IntPtr),
            typeof(int),
            typeof(IntPtr));
    }

    internal static void SetRenderClipRectFloatImport(IntPtr library)
    {
        Check(
            library, "SDL_SetRenderClipRectFloat", "SetRenderClipRectFloat",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FRect*));
    }

    internal static void SetRenderHDRHeadroomImport(IntPtr library)
    {
        Check(
            library, "SDL_SetRenderHDRHeadroom", "SetRenderHDRHeadroom",
            typeof(bool),
            typeof(IntPtr),
            typeof(float));
    }

    internal static void SetRenderLogicalPresentationRectImport(IntPtr library)
    {
        Check(
            library, "SDL_SetRenderLogicalPresentationRect", "SetRenderLogicalPresentationRect",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FRect*));
    }

    internal static void SetRenderViewportFloatImport(IntPtr library)
    {
        Check(
            library, "SDL_SetRenderViewportFloat", "SetRenderViewportFloat",
            typeof(bool),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.FRect*));
    }

    internal static void SetSoftwareRendererSurfaceImport(IntPtr library)
    {
        Check(
            library, "SDL_SetSoftwareRendererSurface", "SetSoftwareRendererSurface",
            typeof(bool),
            typeof(IntPtr),
            typeof(IntPtr));
    }

    internal static void SetSoftwareRendererWindowImport(IntPtr library)
    {
        Check(
            library, "SDL_SetSoftwareRendererWindow", "SetSoftwareRendererWindow",
            typeof(bool),
            typeof(IntPtr),
            typeof(IntPtr));
    }
}
#endif
