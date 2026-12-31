#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_WGPU_CreateSurface(SDL_Window *window, WGPUInstance instance, WGPUSurface *surface);</code>
    /// <summary>
    /// Create a new WebGPU surface.
    /// <para>This will not configure the surface.</para>
    /// </summary>
    /// <param name="window">the window which the surface will attach itself to.</param>
    /// <param name="instance">a WebGPU instance.</param>
    /// <param name="surface">a pointer to a WGPUSurface handle to output the newly
    ///                created WebGPU surface.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="WGPUDestroySurface"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_WGPU_CreateSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool WGPUCreateSurface(IntPtr window, IntPtr instance, IntPtr* surface);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_WGPU_DestroySurface(WGPUSurface surface);</code>
    /// <summary>
    /// Destroy a WebGPU surface.
    /// </summary>
    /// <param name="surface">the surface to destroy.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="WGPUCreateSurface"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_WGPU_DestroySurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void WGPUDestroySurface(IntPtr surface);
}
#endif
