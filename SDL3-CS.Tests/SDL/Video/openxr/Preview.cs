#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void CreateGPUXRSessionImport(IntPtr library)
    {
        Check(
            library, "SDL_CreateGPUXRSession", "CreateGPUXRSession",
            typeof(int),
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(ulong*));
    }

    internal static void CreateGPUXRSwapchainImport(IntPtr library)
    {
        Check(
            library, "SDL_CreateGPUXRSwapchain", "CreateGPUXRSwapchain",
            typeof(int),
            typeof(IntPtr),
            typeof(ulong),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUTextureFormat),
            typeof(ulong*),
            typeof(IntPtr**));
    }

    internal static void DestroyGPUXRSwapchainImport(IntPtr library)
    {
        Check(
            library, "SDL_DestroyGPUXRSwapchain", "DestroyGPUXRSwapchain",
            typeof(int),
            typeof(IntPtr),
            typeof(ulong),
            typeof(IntPtr*));
    }

    internal static void GetGPUXRSwapchainFormatsImport(IntPtr library)
    {
        Check(
            library, "SDL_GetGPUXRSwapchainFormats", "GetGPUXRSwapchainFormats",
            typeof(global::SDL3.SDL.GPUTextureFormat*),
            typeof(IntPtr),
            typeof(ulong),
            typeof(int*));
    }

    internal static void OpenXRGetXrGetInstanceProcAddrImport(IntPtr library)
    {
        Check(library, "SDL_OpenXR_GetXrGetInstanceProcAddr", "OpenXRGetXrGetInstanceProcAddr", typeof(IntPtr));
    }

    internal static void OpenXRLoadLibraryImport(IntPtr library)
    {
        Check(library, "SDL_OpenXR_LoadLibrary", "OpenXRLoadLibrary", typeof(bool));
    }

    internal static void OpenXRUnloadLibraryImport(IntPtr library)
    {
        Check(library, "SDL_OpenXR_UnloadLibrary", "OpenXRUnloadLibrary", typeof(void));
    }
}
#endif
