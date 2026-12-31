#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void VulkanGetPixelFormatFromVkFormatImport(IntPtr library)
    {
        Check(
            library, "SDL_Vulkan_GetPixelFormatFromVkFormat", "VulkanGetPixelFormatFromVkFormat",
            typeof(global::SDL3.SDL.PixelFormat),
            typeof(uint));
    }

    internal static void VulkanGetVkFormatFromPixelFormatImport(IntPtr library)
    {
        Check(
            library, "SDL_Vulkan_GetVkFormatFromPixelFormat", "VulkanGetVkFormatFromPixelFormat",
            typeof(uint),
            typeof(global::SDL3.SDL.PixelFormat));
    }
}
#endif
