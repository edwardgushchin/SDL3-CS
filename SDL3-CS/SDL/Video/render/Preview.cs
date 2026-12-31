#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string RendererCreateGPUShadersDXBCBoolean = "SDL.renderer.create.gpu.shaders_dxbc";
        public const string RendererCreateGPUShadersMetallibBoolean = "SDL.renderer.create.gpu.shaders_metallib";
        public const string RendererCreateGPUShadersPrivateBoolean = "SDL.renderer.create.gpu.shaders_private";
        public const string RendererCreateMetalDevicePointer = "SDL.renderer.create.metal.device";
        public const string RendererCreateMetalCommandQueuePointer = "SDL.renderer.create.metal.command_queue";
        public const string RendererMetalDevicePointer = "SDL.renderer.metal.device";
        public const string RendererMetalCommandQueuePointer = "SDL.renderer.metal.command_queue";
        public const string TextureCreateMetalTexturePointer = "SDL.texture.create.metal.texture";
        public const string TextureCreateMetalTextureUVPointer = "SDL.texture.create.metal.texture_uv";
        public const string TextureCreateMetalTextureUPointer = "SDL.texture.create.metal.texture_u";
        public const string TextureCreateMetalTextureVPointer = "SDL.texture.create.metal.texture_v";
        public const string TextureCreateMetalTextureUsageNumber = "SDL.texture.create.metal.texture_usage";
        public const string TextureCreateVulkanTextureUNumber = "SDL.texture.create.vulkan.texture_u";
        public const string TextureCreateVulkanTextureUVNumber = "SDL.texture.create.vulkan.texture_uv";
        public const string TextureCreateVulkanTextureVNumber = "SDL.texture.create.vulkan.texture_v";
        public const string TextureCreateVulkanUsageNumber = "SDL.texture.create.vulkan.usage";
        public const string TextureCreateVulkanAndroidHardwareBufferPointer = "SDL.texture.create.vulkan.android_hardware_buffer";
        public const string TextureMetalTexturePointer = "SDL.texture.metal.texture";
        public const string TextureMetalTextureUVPointer = "SDL.texture.metal.texture_uv";
        public const string TextureMetalTextureUPointer = "SDL.texture.metal.texture_u";
        public const string TextureMetalTextureVPointer = "SDL.texture.metal.texture_v";
        public const string TextureVulkanTextureUVNumber = "SDL.texture.vulkan.texture_uv";
        public const string TextureVulkanTextureUNumber = "SDL.texture.vulkan.texture_u";
        public const string TextureVulkanTextureVNumber = "SDL.texture.vulkan.texture_v";
    }

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_GDKResumeRenderer(SDL_Renderer *renderer);</code>
    /// <summary>
    /// Call this to resume Render operations on Xbox after receiving the
    /// <see cref="EventType.WillEnterForeground"/> event.
    /// <para>When resuming, this function MUST be called before calling any other
    /// <c>SDL_Render</c> functions.</para>
    /// <para>This function MUST be called on the application's render thread.</para>
    /// </summary>
    /// <param name="renderer">the renderer which should resume operation.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GDKResumeRenderer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GDKResumeRenderer(IntPtr renderer);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_GDKSuspendRenderer(SDL_Renderer *renderer);</code>
    /// <summary>
    /// Call this to suspend Render operations on Xbox after receiving the
    /// <see cref="EventType.DidEnterBackground"/> event.
    /// <para>Do NOT call any <c>SDL_Render</c> functions after calling this function! This must
    /// also be called before calling <see cref="GDKSuspendComplete"/>.</para>
    /// <para>This function MUST be called on the application's render thread.</para>
    /// </summary>
    /// <param name="renderer">the renderer which should suspend operation.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GDKSuspendRenderer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GDKSuspendRenderer(IntPtr renderer);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetRenderClipRectFloat(SDL_Renderer *renderer, SDL_FRect *rect);</code>
    /// <summary>
    /// Get the clip rectangle for the current target.
    /// <para>Each render target has its own clip rectangle. This function gets the
    /// cliprect for the current render target.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="rect">an <see cref="FRect"/> structure filled in with the current clipping area
    ///             or an empty rectangle if clipping is disabled.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="SetRenderClipRectFloat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetRenderClipRectFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool GetRenderClipRectFloat(IntPtr renderer, FRect* rect);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetRenderHDRHeadroom(SDL_Renderer *renderer, float *headroom);</code>
    /// <summary>
    /// Get the HDR headroom used for render output.
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="headroom">a pointer filled in with the HDR headroom being used for
    ///                 rendering.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="SetRenderHDRHeadroom"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetRenderHDRHeadroom")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool GetRenderHDRHeadroom(IntPtr renderer, float* headroom);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetRenderViewportFloat(SDL_Renderer *renderer, SDL_FRect *rect);</code>
    /// <summary>
    /// Get the drawing area for the current target.
    /// <para>Each render target has its own viewport. This function gets the viewport
    /// for the current render target.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="rect">an <see cref="FRect"/> structure filled in with the current drawing area.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="SetRenderViewportFloat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetRenderViewportFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool GetRenderViewportFloat(IntPtr renderer, FRect* rect);

    /// <code>extern SDL_DECLSPEC SDL_Texture * SDLCALL SDL_LoadTexture(SDL_Renderer *renderer, const char *file);</code>
    /// <summary>
    /// Load a BMP, PNG or JPEG image from a file.
    /// <para>This is designed as a convenience function for loading images from trusted
    /// sources. Crashes or other issues with invalid content should not be
    /// considered security issues. If you want to load arbitrary images you should
    /// use an image loading library designed with security in mind.</para>
    /// <para>The new texture should be freed with <see cref="DestroyTexture"/>(). Not doing so
    /// will result in a memory leak.</para>
    /// </summary>
    /// <param name="renderer">the renderer to use.</param>
    /// <param name="file">the file to load.</param>
    /// <returns>a pointer to a new <c>SDL_Texture</c> structure or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="DestroyTexture"/>
    /// <seealso cref="LoadTextureIO"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_LoadTexture", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr LoadTexture(IntPtr renderer, string file);

    /// <code>extern SDL_DECLSPEC SDL_Texture * SDLCALL SDL_LoadTexture_IO(SDL_Renderer *renderer, SDL_IOStream *src, bool closeio);</code>
    /// <summary>
    /// Load a BMP, PNG or JPEG image from a seekable SDL data stream.
    /// <para>This is designed as a convenience function for loading images from trusted
    /// sources. Crashes or other issues with invalid content should not be
    /// considered security issues. If you want to load arbitrary images you should
    /// use an image loading library designed with security in mind.</para>
    /// <para>The new texture should be freed with <see cref="DestroyTexture"/>(). Not doing so
    /// will result in a memory leak.</para>
    /// </summary>
    /// <param name="renderer">the renderer to use.</param>
    /// <param name="src">the data stream for the texture.</param>
    /// <param name="closeio">if <c>true</c>, calls <see cref="CloseIO"/>() on `src` before returning, even
    ///                in the case of an error.</param>
    /// <returns>a pointer to a new <c>SDL_Texture</c> structure or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="DestroyTexture"/>
    /// <seealso cref="LoadTexture"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_LoadTexture_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr LoadTextureIO(
        IntPtr renderer,
        IntPtr src,
        [MarshalAs(UnmanagedType.I1)] bool closeio);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetGPURenderStateSamplerBindings(SDL_GPURenderState *state, int num_sampler_bindings, const SDL_GPUTextureSamplerBinding *sampler_bindings);</code>
    /// <summary>
    /// Set sampler bindings variables in a custom GPU render state.
    /// <para>The data is copied and will be binded using <see cref="BindGPUFragmentSamplers(IntPtr, uint, IntPtr, uint)"/>()
    /// during draw call execution.</para>
    /// </summary>
    /// <param name="state">the state to modify.</param>
    /// <param name="numSamplerBindings">The number of additional fragment samplers to
    ///                             bind.</param>
    /// <param name="samplerBindings">Additional fragment samplers to bind.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               renderer.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetGPURenderStateSamplerBindings")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool SetGPURenderStateSamplerBindings(
        IntPtr state,
        int numSamplerBindings,
        GPUTextureSamplerBinding* samplerBindings);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetGPURenderStateStorageBuffers(SDL_GPURenderState *state, int num_storage_buffers, SDL_GPUBuffer *const *storage_buffers);</code>
    /// <summary>
    /// Set storage buffers variables in a custom GPU render state.
    /// <para>The data is copied and will be binded using
    /// <see cref="BindGPUFragmentStorageBuffers(IntPtr, uint, IntPtr, uint)"/>() during draw call execution.</para>
    /// </summary>
    /// <param name="state">the state to modify.</param>
    /// <param name="numStorageBuffers">The number of storage buffers to bind.</param>
    /// <param name="storageBuffers">Storage buffers to bind.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               renderer.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetGPURenderStateStorageBuffers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetGPURenderStateStorageBuffers(
        IntPtr state,
        int numStorageBuffers,
        IntPtr storageBuffers);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetGPURenderStateStorageTextures(SDL_GPURenderState *state, int num_storage_textures, SDL_GPUTexture *const *storage_textures);</code>
    /// <summary>
    /// Set storage textures variables in a custom GPU render state.
    /// <para>The data is copied and will be binded using
    /// <see cref="BindGPUFragmentStorageTextures(IntPtr, uint, IntPtr, uint)"/>() during draw call execution.</para>
    /// </summary>
    /// <param name="state">the state to modify.</param>
    /// <param name="numStorageTextures">The number of storage textures to bind.</param>
    /// <param name="storageTextures">Storage textures to bind.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               renderer.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetGPURenderStateStorageTextures")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetGPURenderStateStorageTextures(
        IntPtr state,
        int numStorageTextures,
        IntPtr storageTextures);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetRenderClipRectFloat(SDL_Renderer *renderer, const SDL_FRect *rect);</code>
    /// <summary>
    /// Set the clip rectangle for rendering on the specified target.
    /// <para>Each render target has its own clip rectangle. This function sets the
    /// cliprect for the current render target.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="rect">an <see cref="FRect"/> structure representing the clip area, relative to
    ///             the viewport, or <c>null</c> to disable clipping.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetRenderClipRectFloat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetRenderClipRectFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool SetRenderClipRectFloat(IntPtr renderer, FRect* rect);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetRenderHDRHeadroom(SDL_Renderer *renderer, float headroom);</code>
    /// <summary>
    /// Set the HDR headroom for render output.
    /// <para>The HDR headroom is used to set the HDR metadata for HDR10 output and for
    /// tone mapping textures that are set to a higher headroom.</para>
    /// <para>By default the HDR headroom comes from the window associated with the
    /// renderer, but this function allows you to override that and set a specific
    /// value.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="headroom">the HDR headroom to use, or 0 to use the window headroom.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetRenderHDRHeadroom"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetRenderHDRHeadroom")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetRenderHDRHeadroom(IntPtr renderer, float headroom);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetRenderLogicalPresentationRect(SDL_Renderer *renderer, const SDL_FRect *rect);</code>
    /// <summary>
    /// Set the final presentation rectangle for rendering.
    /// <para>This function sets the rectangle used when the logical presentation mode is
    /// <see cref="RendererLogicalPresentation.Custom"/>.</para>
    /// <para>The logical size is scaled to fit the rectangle, so if the rectangle has a
    /// different aspect ratio than the logical size, the output will be stretched.
    /// The rectangle is in pixels and may extend past the edges of the output.</para>
    /// <para>Each render target has its own logical presentation state. This function
    /// sets the rectangle for the current render target.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="rect">the presentation rectangle, in pixels, or <c>null</c> to stretch to
    ///             the full output size.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetRenderLogicalPresentationRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool SetRenderLogicalPresentationRect(IntPtr renderer, FRect* rect);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetRenderViewportFloat(SDL_Renderer *renderer, const SDL_FRect *rect);</code>
    /// <summary>
    /// Set the drawing area for rendering on the current target.
    /// <para>Drawing will clip to this area (separately from any clipping done with
    /// <see cref="SetRenderClipRect(IntPtr, IntPtr)"/>), and the top left of the area will become coordinate
    /// (0, 0) for future drawing commands.</para>
    /// <para>The area's width and height must be &gt;= 0.</para>
    /// <para>Each render target has its own viewport. This function sets the viewport
    /// for the current render target.</para>
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="rect">the <see cref="FRect"/> structure representing the drawing area, or <c>null</c>
    ///             to set the viewport to the entire target.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetRenderViewportFloat"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetRenderViewportFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool SetRenderViewportFloat(IntPtr renderer, FRect* rect);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetSoftwareRendererSurface(SDL_Renderer *renderer, SDL_Surface *surface);</code>
    /// <summary>
    /// Associate a software renderer with a surface.
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="surface">the surface where rendering is done.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               renderer.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetSoftwareRendererSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSoftwareRendererSurface(IntPtr renderer, IntPtr surface);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetSoftwareRendererWindow(SDL_Renderer *renderer, SDL_Window *window);</code>
    /// <summary>
    /// Associate a software renderer with a window.
    /// </summary>
    /// <param name="renderer">the rendering context.</param>
    /// <param name="window">the window where rendering is displayed.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               renderer.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetSoftwareRendererWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSoftwareRendererWindow(IntPtr renderer, IntPtr window);
}
#endif
