#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC SDL_PixelFormat SDLCALL SDL_Vulkan_GetPixelFormatFromVkFormat(Uint32 format);</code>
    /// <summary>
    /// Get the SDL pixel format corresponding to a Vulkan format.
    /// </summary>
    /// <param name="format">the VkFormat, cast to Uint32.</param>
    /// <returns>the corresponding pixel format, or <see cref="PixelFormat.Unknown"/> if
    ///          there is no corresponding pixel format.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="VulkanGetVkFormatFromPixelFormat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_Vulkan_GetPixelFormatFromVkFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelFormat VulkanGetPixelFormatFromVkFormat(uint format);

    /// <code>extern SDL_DECLSPEC Uint32 SDLCALL SDL_Vulkan_GetVkFormatFromPixelFormat(SDL_PixelFormat format);</code>
    /// <summary>
    /// Get the Vulkan format corresponding to an SDL pixel format.
    /// <para>Vulkan doesn't have formats with unused color bits, so pixel formats like
    /// <see cref="PixelFormat.XRGB8888"/> return the corresponding format with an alpha
    /// channel.</para>
    /// <para>YUV formats map to the multi-planar Vulkan formats with the same layout.</para>
    /// </summary>
    /// <param name="format">a pixel format.</param>
    /// <returns>the corresponding VkFormat, or VK_FORMAT_UNDEFINED if there is no
    ///          corresponding Vulkan format. The return value should be cast to
    ///          VkFormat if needed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="VulkanGetPixelFormatFromVkFormat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_Vulkan_GetVkFormatFromPixelFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint VulkanGetVkFormatFromPixelFormat(PixelFormat format);
}
#endif
