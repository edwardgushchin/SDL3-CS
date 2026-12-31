#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string GPUDeviceCreateFeatureVertexStageStorageWriteBoolean = "SDL.gpu.device.create.feature.vertex_stage_storage_write";
        public const string GPUDeviceCreateShadersWGSLBoolean = "SDL.gpu.device.create.shaders.wgsl";
    }

    public enum GPUOcclusionQueryType
    {
        Binary,
        Precise
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUTextureCopyInfo
    {
        public IntPtr Buffer;
        public uint Offset;
        public uint PixelsPerRow;
        public uint RowsPerLayer;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUShaderCreateInfo2
    {
        public nuint CodeSize;
        public IntPtr Code;
        public IntPtr Entrypoint;
        public GPUShaderFormat Format;
        public GPUShaderStage Stage;
        public uint NumSamplers;
        public uint NumReadOnlyStorageTextures;
        public uint NumReadOnlyStorageBuffers;
        public uint NumReadWriteStorageTextures;
        public uint NumReadWriteStorageBuffers;
        public uint NumUniformBuffers;
        public IntPtr DebugName;
        public uint Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUDepthStencilTargetInfo2
    {
        public IntPtr Texture;
        public float ClearDepth;
        public GPULoadOp LoadOp;
        public GPUStoreOp StoreOp;
        public GPULoadOp StencilLoadOp;
        public GPUStoreOp StencilStoreOp;
        public byte Cycle;
        public byte ClearStencil;
        public byte MipLevel;
        public uint Layer;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUTimestampInfo
    {
        public IntPtr TimestampBuffer;
        public uint PassStartTimestampOffset;
        public uint PassEndTimestampOffset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPURenderPassInfo
    {
        public IntPtr ColorTargetInfos;
        public uint NumColorTargets;
        public IntPtr DepthStencilTargetInfo;
        public IntPtr ReadWriteVertexStorageTextureBindings;
        public uint NumReadWriteVertexStorageTextureBindings;
        public IntPtr ReadWriteVertexStorageBufferBindings;
        public uint NumReadWriteVertexStorageBufferBindings;
        public IntPtr ReadWriteFragmentStorageTextureBindings;
        public uint NumReadWriteFragmentStorageTextureBindings;
        public IntPtr ReadWriteFragmentStorageBufferBindings;
        public uint NumReadWriteFragmentStorageBufferBindings;
        public IntPtr OcclusionBuffer;
        public IntPtr TimestampInfo;
        public uint Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUComputePassInfo
    {
        public IntPtr ReadWriteStorageTextureBindings;
        public uint NumReadWriteStorageTextureBindings;
        public IntPtr ReadWriteStorageBufferBindings;
        public uint NumReadWriteStorageBufferBindings;
        public IntPtr TimestampInfo;
        public uint Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GPUCopyPassInfo
    {
        public IntPtr TimestampInfo;
        public uint Props;
    }

    /// <code>extern SDL_DECLSPEC SDL_GPUComputePass * SDLCALL SDL_BeginGPUComputePass2( SDL_GPUCommandBuffer *command_buffer, const SDL_GPUComputePassInfo *compute_pass_info);</code>
    /// <summary>
    /// Begins a compute pass on a command buffer.
    /// <para>A compute pass is defined by a set of texture subresources and buffers that
    /// may be written to by compute pipelines. These textures and buffers must
    /// have been created with the COMPUTE_STORAGE_WRITE bit or the
    /// COMPUTE_STORAGE_SIMULTANEOUS_READ_WRITE bit. If you do not create a texture
    /// with COMPUTE_STORAGE_SIMULTANEOUS_READ_WRITE, you must not read from the
    /// texture in the compute pass. All operations related to compute pipelines
    /// must take place inside of a compute pass. You must not begin another
    /// compute pass, or a render pass or copy pass before ending the compute pass.</para>
    /// <para>A VERY IMPORTANT NOTE - Reads and writes in compute passes are NOT
    /// implicitly synchronized. This means you may cause data races by both
    /// reading and writing a resource region in a compute pass, or by writing
    /// multiple times to a resource region. If your compute work depends on
    /// reading the completed output from a previous dispatch, you MUST end the
    /// current compute pass and begin a new one before you can safely access the
    /// data. Otherwise you will receive unexpected results. Reading and writing a
    /// texture in the same compute pass is only supported by specific texture
    /// formats. Make sure you check the format support!</para>
    /// </summary>
    /// <param name="commandBuffer">a command buffer.</param>
    /// <param name="computePassInfo">a struct describing the state of the compute pass.</param>
    /// <returns>a compute pass handle.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_BeginGPUComputePass2")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial IntPtr BeginGPUComputePass2(
        IntPtr commandBuffer,
        GPUComputePassInfo* computePassInfo);

    /// <code>extern SDL_DECLSPEC SDL_GPUCopyPass * SDLCALL SDL_BeginGPUCopyPass2( SDL_GPUCommandBuffer *command_buffer, const SDL_GPUCopyPassInfo *copy_pass_info);</code>
    /// <summary>
    /// Begins a copy pass on a command buffer.
    /// <para>All operations related to copying to or from buffers or textures take place
    /// inside a copy pass. You must not begin another copy pass, or a render pass
    /// or compute pass before ending the copy pass.</para>
    /// </summary>
    /// <param name="commandBuffer">a command buffer.</param>
    /// <param name="copyPassInfo">a struct describing the state of the copy pass.</param>
    /// <returns>a copy pass handle.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_BeginGPUCopyPass2")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial IntPtr BeginGPUCopyPass2(IntPtr commandBuffer, GPUCopyPassInfo* copyPassInfo);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_BeginGPUOcclusionQuery( SDL_GPURenderPass *render_pass, SDL_GPUOcclusionQueryType type, Uint32 offset);</code>
    /// <summary>
    /// Begins an occlusion query during a render pass.
    /// <para>Note that occlusion queries should be considered a legacy feature. There
    /// are often much more performant ways to accomplish the task of an occlusion
    /// query, particularly with compute passes.</para>
    /// </summary>
    /// <param name="renderPass">a render pass handle.</param>
    /// <param name="type">the type of occlusion query to perform.</param>
    /// <param name="offset">a location in bytes relative to the start of the render
    ///               pass's occlusion buffer. The result will be stored at this
    ///               location. Must be a multiple of 8.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="EndGPUOcclusionQuery"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_BeginGPUOcclusionQuery")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BeginGPUOcclusionQuery(IntPtr renderPass, GPUOcclusionQueryType type, uint offset);

    /// <code>extern SDL_DECLSPEC SDL_GPURenderPass * SDLCALL SDL_BeginGPURenderPass2( SDL_GPUCommandBuffer *command_buffer, const SDL_GPURenderPassInfo *render_pass_info);</code>
    /// <summary>
    /// Begins a render pass on a command buffer.
    /// <para>A render pass consists of a set of texture subresources (or depth slices in
    /// the 3D texture case) which will be rendered to during the render pass,
    /// along with corresponding clear values and load/store operations. The render
    /// pass can also define storage resources that may be written to in a shader.
    /// All operations related to graphics pipelines must take place inside of a
    /// render pass. A default viewport and scissor state are automatically set
    /// when this is called. You cannot begin another render pass, or begin a
    /// compute pass or copy pass until you have ended the render pass.</para>
    /// <para>Using <see cref="GPULoadOp.Load"/> before any contents have been written to the
    /// texture subresource will result in undefined behavior. <see cref="GPULoadOp.Clear"/>
    /// will set the contents of the texture subresource to a single value before
    /// any rendering is performed. It's fine to do an empty render pass using
    /// <see cref="GPUStoreOp.Store"/> to clear a texture, but in general it's better to
    /// think of clearing not as an independent operation but as something that's
    /// done as the beginning of a render pass.</para>
    /// <para>This function has the following advantages over <see cref="BeginGPURenderPass(IntPtr, IntPtr, uint, IntPtr)"/>: -
    /// Supports storage buffer and storage texture writes - Allows depth layer
    /// higher than 255 - Supports occlusion queries - Supports timestamp queries</para>
    /// <para>If you don't need these features, <see cref="BeginGPURenderPass(IntPtr, IntPtr, uint, IntPtr)"/> will continue to
    /// work just fine.</para>
    /// <para>Note that atomic writes to textures in fragment shaders are not supported
    /// on Apple devices. Use these at your own risk.</para>
    /// </summary>
    /// <param name="commandBuffer">a command buffer.</param>
    /// <param name="renderPassInfo">a struct describing the state of the render pass.</param>
    /// <returns>a render pass handle.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="EndGPURenderPass"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_BeginGPURenderPass2")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial IntPtr BeginGPURenderPass2(
        IntPtr commandBuffer,
        GPURenderPassInfo* renderPassInfo);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_CopyGPUBufferToTexture( SDL_GPUCopyPass *copy_pass, const SDL_GPUTextureCopyInfo *source, const SDL_GPUTextureRegion *destination, bool cycle);</code>
    /// <summary>
    /// Performs a buffer-to-texture copy.
    /// <para>This copy occurs on the GPU timeline. You may assume the copy has finished
    /// in subsequent commands.</para>
    /// <para>**WARNING**: On some older/integrated hardware, Direct3D 12 requires
    /// texture data row pitch to be 256 byte aligned, and offsets to be aligned to
    /// 512 bytes. If they are not, SDL will make a temporary copy of the data that
    /// is properly aligned, but this adds overhead to the transfer process. Apps
    /// can avoid this by aligning their data appropriately, or using a different
    /// GPU backend than Direct3D 12. Note that the WebGPU backend inherits
    /// Direct3D's 256-byte BPR alignment rules, and therefore also presents the
    /// same behaviour.</para>
    /// </summary>
    /// <param name="copyPass">a copy pass handle.</param>
    /// <param name="source">a source buffer with image layout information.</param>
    /// <param name="destination">a destination texture region.</param>
    /// <param name="cycle">if <c>true</c>, cycles the destination texture if it is already
    ///              bound, otherwise overwrites the data.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_CopyGPUBufferToTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial void CopyGPUBufferToTexture(
        IntPtr copyPass,
        GPUTextureCopyInfo* source,
        GPUTextureRegion* destination,
        [MarshalAs(UnmanagedType.I1)] bool cycle);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_CopyGPUTextureToBuffer( SDL_GPUCopyPass *copy_pass, const SDL_GPUTextureRegion *source, const SDL_GPUTextureCopyInfo *destination, bool cycle);</code>
    /// <summary>
    /// Performs a texture-to-buffer copy.
    /// <para>This copy occurs on the GPU timeline. You may assume the copy has finished
    /// in subsequent commands.</para>
    /// </summary>
    /// <param name="copyPass">a copy pass handle.</param>
    /// <param name="source">a source texture region.</param>
    /// <param name="destination">a destination buffer with image layout information.</param>
    /// <param name="cycle">if <c>true</c>, cycles the destination buffer if the destination
    ///              buffer is bound, otherwise overwrites the data.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_CopyGPUTextureToBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial void CopyGPUTextureToBuffer(
        IntPtr copyPass,
        GPUTextureRegion* source,
        GPUTextureCopyInfo* destination,
        [MarshalAs(UnmanagedType.I1)] bool cycle);

    /// <code>extern SDL_DECLSPEC SDL_GPUShader * SDLCALL SDL_CreateGPUShader2( SDL_GPUDevice *device, const SDL_GPUShaderCreateInfo2 *createinfo);</code>
    /// <summary>
    /// Creates a shader to be used when creating a graphics pipeline.
    /// <para>Shader resource bindings must be authored to follow a particular convention
    /// depending on the shader format. See below for details.</para>
    /// <para>---</para>
    /// <para>**SPIR-V (GLSL)**</para>
    /// <para>For vertex shaders, use: - Set 0 for samplers, storage textures, and
    /// storage buffers - Set 1 for uniform data</para>
    /// <para>For fragment shaders, use: - Set 2 for samplers, storage textures, and
    /// storage buffers - Set 3 for uniform data</para>
    /// <para>The first resource in a given set must have a `binding` of 0. Additional
    /// resources must appear at consecutive bindings (1, 2, etc), leaving no gaps
    /// in the set.</para>
    /// <para>All samplers must come first in the binding order, in order of how they are
    /// bound via `<c>SDL_BindGPU</c>*Samplers()`.</para>
    /// <para>All storage textures must come after all samplers in the binding order, in
    /// order of how they are bound via `<c>SDL_Bind</c>*StorageTextures()`.</para>
    /// <para>All storage buffers must come after all storage textures in the binding
    /// order, in order of how they are bound via `<c>SDL_Bind</c>*StorageBuffers()`.</para>
    /// <para>**Example**</para>
    /// <para>If a vertex shader binds 2 samplers, 2 storage textures, 2 storage buffers,
    /// and 2 uniform buffers, its binding layout should look like this:</para>
    /// <para>```glsl
    /// // Any samplers come first in the set, in SDL bind slot order
    /// layout(set = 0, binding = 0) uniform sampler2D samplerBoundToSlot0;
    /// layout(set = 0, binding = 1) uniform sampler2D samplerBoundToSlot1;
    /// // Any readonly storage textures come next in the set, in SDL bind slot order
    /// layout(set = 0, binding = 2) uniform image2D storageTextureBoundToSlot0;
    /// layout(set = 0, binding = 3) uniform image2D storageTextureBoundToSlot1;
    /// // Any readonly storage buffers come next in the set, in SDL bind slot order
    /// layout(set = 0, binding = 4) buffer storageBufferBoundToSlot0 { ... };
    /// layout(set = 0, binding = 5) buffer storageBufferBoundToSlot1 { ... };
    /// // Any read-write storage textures come next in the set, in SDL bind slot order
    /// layout(set = 0, binding = 6) uniform image2D rwStorageTextureBoundToSlot0;
    /// layout(set = 0, binding = 7) uniform image2D rwStorageTextureBoundToSlot1;
    /// // Any read-write storage buffers come next in the set, in SDL bind slot order
    /// layout(set = 0, binding = 8) buffer rwStorageBufferBoundToSlot0 { ... };
    /// layout(set = 0, binding = 9) buffer rwStorageBufferBoundToSlot1 { ... };
    /// // Any uniform buffers are in their own set, in SDL slot order
    /// layout(set = 1, binding = 0) uniform UniformDataBoundToSlot0 { ... };
    /// layout(set = 1, binding = 1) uniform UniformDataBoundToSlot1 { ... };
    /// ```</para>
    /// <para>---</para>
    /// <para>**DXBC / DXIL (HLSL)**</para>
    /// <para>For vertex shaders, use: - `(t[n], space0)` for sampled textures, storage
    /// textures, and storage buffers - `(s[n], space0)` for samplers - `(b[n],
    /// space1)` for uniform data</para>
    /// <para>For fragment (aka "pixel") shaders, use: - `(t[n], space2)` for sampled
    /// textures, storage textures, and storage buffers - `(s[n], space2)` for
    /// samplers - `(b[n], space3)` for uniform data</para>
    /// <para>The first resource in a given register set must have a register index of
    /// `0`. Additional resources must appear at consecutive indices (1, 2, etc),
    /// leaving no gaps in the register set.</para>
    /// <para>All sampled textures must come first in the `t` register set, in order of
    /// how they are bound via `<c>SDL_BindGPU</c>*Samplers()`.</para>
    /// <para>All sampler objects must be in the `s` register set, in the same order as
    /// the textures above.</para>
    /// <para>All storage textures must come after all samplers in the `t` register set,
    /// in order of how they are bound via `<c>SDL_Bind</c>*StorageTextures()`.</para>
    /// <para>All storage buffers must come after all storage textures in the `t`
    /// register set, in order of how they are bound via
    /// `<c>SDL_Bind</c>*StorageBuffers()`.</para>
    /// <para>**Example**</para>
    /// <para>If a pixel shader binds 2 samplers, 2 storage textures, 2 storage buffers,
    /// and 2 uniform buffers, its binding layout should look like this:</para>
    /// <para>```c
    /// // Any samplers and sampled textures come first in their respective register sets, in SDL bind slot order
    /// SamplerState SamplerBoundToSlot0 : register( s0, space2 );
    /// SamplerState SamplerBoundToSlot1 : register( s1, space2 );
    /// Texture2D SampledTextureBoundToSlot0 : register( t0, space2 );
    /// Texture2D SampledTextureBoundToSlot1 : register( t1, space2 );
    /// // Any readonly storage textures come next in the `t` register set, in SDL bind slot order
    /// Texture2D StorageTextureBoundToSlot0 : register( t2, space2 );
    /// Texture2D StorageTextureBoundToSlot1 : register( t3, space2 );
    /// // Any readonly storage buffers come next in the `t` register set, in SDL bind slot order
    /// ByteAddressBuffer StorageBufferBoundToSlot0 : register( t4, space2 );
    /// ByteAddressBuffer StorageBufferBoundToSlot1 : register( t5, space2 );
    /// // Any read-write storage textures come next in the 'u' register set, in SDL bind slot order
    /// RWTexture2D RWStorageTextureBoundToSlot0 : register( u0, space2 );
    /// RWTexture2D RWStorageTextureBoundToSlot1 : register( u1, space2 );
    /// // Any read-write storage buffers come next in the 'u' register set, in SDL bind slot order
    /// RWByteAddressBuffer RWStorageBufferBoundToSlot0 : register( u2, space2);
    /// RWByteAddressBuffer RWStorageBufferBoundToSlot1 : register( u3, space2);
    /// // Any uniform buffers are in the `b` register set *and* in their own space, in SDL slot order
    /// cbuffer UniformDataBoundToSlot0 : register( b0, space3 ) { ... };
    /// cbuffer UniformDataBoundToSlot1 : register( b1, space3 ) { ... };
    /// ```</para>
    /// <para>---</para>
    /// <para>**MSL / Metallib (Metal Shading Language)**</para>
    /// <para>The first resource in a given argument table must have an index of `0`.
    /// Additional resources must appear at consecutive indices (1, 2, etc),
    /// leaving no gaps in the table. (_Except_ in the case of vertex buffers,
    /// which are mentioned below.)</para>
    /// <para>All sampled textures must come first in the `[[texture]]` argument table,
    /// in order of how they are bound via `<c>SDL_BindGPU</c>*Samplers()`.</para>
    /// <para>All sampler objects must be in the `[[sampler]]` argument table, in the
    /// same order as the textures above.</para>
    /// <para>All storage textures must come after all sampled textures in the
    /// `[[texture]]` argument table, in order of how they are bound via
    /// `<c>SDL_BindGPU</c>*StorageTextures()`.</para>
    /// <para>All uniform buffers must come first in the `[[buffer]]` argument table, in
    /// order of their slots in `<c>SDL_PushGPU</c>*UniformData()`.</para>
    /// <para>All storage buffers must come after all uniform buffers in the `[[buffer]]`
    /// argument table, in order of how they are bound via
    /// `<c>SDL_BindGPU</c>*StorageBuffers()`.</para>
    /// <para>In Metal, vertex buffers are also included in the `[[buffer]]` argument
    /// table. To work around this, SDL forces the vertex buffer bound to slot 0 to
    /// be bound at `[[buffer(14)]]`. The vertex buffer in slot 1 will be bound to
    /// `[[buffer(15)]]`, and so on. Rather than manually authoring vertex buffer
    /// indices, use the `[[stage_in]]` attribute which will automatically use the
    /// vertex input information from the <c>SDL_GPUGraphicsPipeline</c>.</para>
    /// <para>**Example**</para>
    /// <para>For a vertex shader with 1 vertex buffer, 2 samplers, 2 storage textures, 2
    /// storage buffers, and 2 uniform buffers, the main function signature should
    /// look something like this:</para>
    /// <para>```c++
    /// vertex VertexOutput ExampleVertexShader(
    ///     // Vertex buffers are their own special thing...
    ///     SomeVertexInput input [[stage_in]], // alternatively, SomeVertexInput input [[buffer(14)]]
    ///     // Any samplers go in the `sampler` table, in SDL bind slot order
    ///     sampler samplerBoundToSlot0 [[sampler(0)]],
    ///     sampler samplerBoundToSlot1 [[sampler(1)]],
    ///     // Any sampled textures come first in the `texture` table, in SDL bind slot order
    ///     texture2d&lt;float&gt; sampledTextureBoundToSlot0 [[texture(0)]],
    ///     texture2d&lt;float&gt; sampledTextureBoundToSlot1 [[texture(1)]],
    ///     // Any readonly storage textures come next in the `texture` table, in SDL bind slot order
    ///     texture2d&lt;float&gt; storageTextureBoundToSlot0 [[texture(2)]],
    ///     texture2d&lt;float&gt; storageTextureBoundToSlot1 [[texture(3)]],
    ///     // Any read-write storage textures come next in the 'texture' table, in SDL bind slot order
    ///     texture2d&lt;float, access::write&gt; rwStorageTextureBoundToSlot0 [[texture(4)]]
    ///     texture2d&lt;float, access::write&gt; rwStorageTextureBoundToSlot1 [[texture(5)]]
    ///     // Any uniform buffers come first in the `buffer` table, in SDL slot order
    ///     constant SomeUniformStruct uniformDataBoundToSlot0 [[buffer(0)]],
    ///     constant SomeUniformStruct uniformDataBoundToSlot1 [[buffer(1)]],
    ///     // Any readonly storage buffers come next in the `buffer` table, in SDL bind slot order
    ///     device SomeBufferStruct&amp; storageBufferBoundToSlot0 [[buffer(2)]],
    ///     device SomeBufferStruct&amp; storageBufferBoundToSlot1 [[buffer(3)]],
    ///     // Any read-write storage textures come next in the 'buffer' table, in SDL bind slot order
    ///     device SomeBufferStruct&amp; rwStorageBufferBoundToSlot0 [[buffer(4)]],
    ///     device SomeBufferStruct&amp; rwStorageBufferBoundToSlot1 [[buffer(5)]]);
    /// ```</para>
    /// <para>---</para>
    /// <para>**WGSL (WebGPU Shading Language)**</para>
    /// <para>For vertex shaders, use: - Group 0 for samplers, storage textures, and
    /// storage buffers - Group 1 for uniform data</para>
    /// <para>For fragment shaders, use: - Group 2 for samplers, storage textures, and
    /// storage buffers - Group 3 for uniform data</para>
    /// <para>The first resource in a given set must have a `binding` of 0. Additional
    /// resources must appear at consecutive bindings (1, 2, etc), leaving no gaps
    /// in the set.</para>
    /// <para>All sampled textures must come first in the binding order, followed by
    /// their associated sampler, in order of how they are bound via
    /// `<c>SDL_BindGPU</c>*Samplers()`.</para>
    /// <para>All storage textures must come after all samplers and sampled textures in
    /// the binding order, in order of how they are bound via
    /// `<c>SDL_Bind</c>*StorageTextures()`.</para>
    /// <para>All storage buffers must come after all storage textures in the binding
    /// order, in order of how they are bound via `<c>SDL_Bind</c>*StorageBuffers()`.</para>
    /// <para>Note that WebGPU has... odd alignment rules. All types must be aligned to a
    /// power of two, but can be any size. Consult the
    /// [WebGPU spec](https://www.w3.org/TR/WGSL/#alignment-and-size)
    /// for more.</para>
    /// <para>Also note that WebGPU does not support atomic functions in the vertex
    /// stage.</para>
    /// <para>**Example**</para>
    /// <para>If a vertex shader binds 2 samplers, 2 readonly storage textures, 2
    /// readonly storage buffers, 2 read-write storage textures, 2 read-write
    /// storage buffers, and 2 uniform buffers, its binding layout should look like
    /// this:</para>
    /// <para>```wgsl
    ///     // Sampled textures come first, followed by the sampler, in SDL slot order.
    ///     \@group(0) \@binding(0) var sampledTextureBoundToSlot0: ...
    ///     \@group(0) \@binding(1) var samplerBoundToSlot0: sampler
    ///     \@group(0) \@binding(2) var sampledTextureBoundToSlot1: ...
    ///     \@group(0) \@binding(3) var samplerBoundToSlot1: sampler
    ///     // Any readonly storage textures come next, in SDL slot order.
    ///     \@group(0) \@binding(4) var storageTextureBoundToSlot0: ...
    ///     \@group(0) \@binding(5) var storageTextureBoundToSlot1: ...
    ///     // Any readonly storage buffers come next, in SDL slot order.
    ///     \@group(0) \@binding(6) var&lt;storage, ...&gt; storageBufferBoundToSlot0: ...
    ///     \@group(0) \@binding(7) var&lt;storage, ...&gt; storageBufferBoundToSlot1: ...
    ///     // Any read-write storage textures come next, in SDL slot order.
    ///     \@group(0) \@binding(8) var rwStorageTextureBoundToSlot0: ...
    ///     \@group(0) \@binding(9) var rwStorageTextureBoundToSlot1: ...
    ///     // any read-write storage buffers come next, in SDL slot order.
    ///     \@group(0) \@binding(10) var&lt;storage, ...&gt; rwStorageBufferBoundToSlot0: ...
    ///     \@group(0) \@binding(11) var&lt;storage, ...&gt; rwStorageBufferBoundToSlot1: ...
    ///     // Any uniform buffers are in their own set, in SDL slot order.
    ///     \@group(1) \@binding(0) var&lt;uniform&gt; uniformBufferBoundToSlot0: ...
    ///     \@group(1) \@binding(1) var&lt;uniform&gt; uniformBufferBoundToSlot1: ...
    /// ```</para>
    /// <para>---</para>
    /// <para>Shader semantics other than system-value semantics do not matter in D3D12.
    /// For ease of use, the SDL implementation assumes that non system-value
    /// semantics will all be `TEXCOORD`. If you are using HLSL as the shader
    /// source language, your vertex semantics should start at `TEXCOORD0` and
    /// increment like so: `TEXCOORD1`, `TEXCOORD2`, etc.</para>
    /// <para>If you wish to change the semantic prefix to something other than
    /// `TEXCOORD` you can use
    /// <c>SDL_PROP_GPU_DEVICE_CREATE_D3D12_SEMANTIC_NAME_STRING</c> with
    /// <see cref="CreateGPUDeviceWithProperties"/>().</para>
    /// <para>There are optional properties that can be provided through `props`. These
    /// are the supported properties:</para>
    /// <para>- `<c>SDL_PROP_GPU_SHADER_CREATE_NAME_STRING</c>`: a name that can be displayed in
    ///   debugging tools.</para>
    /// </summary>
    /// <param name="device">a GPU Context.</param>
    /// <param name="createinfo">a struct describing the state of the shader to create.</param>
    /// <returns>a shader object on success, or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="ReleaseGPUShader"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_CreateGPUShader2")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial IntPtr CreateGPUShader2(IntPtr device, GPUShaderCreateInfo2* createinfo);

    /// <code>extern SDL_DECLSPEC void SDLCALL SDL_EndGPUOcclusionQuery( SDL_GPURenderPass *render_pass, Uint32 offset);</code>
    /// <summary>
    /// Ends an occlusion query.
    /// </summary>
    /// <param name="renderPass">a render pass handle.</param>
    /// <param name="offset">a location in bytes relative to the start of the render
    ///               pass's occlusion buffer. This offset must have been
    ///               previously provided to <see cref="BeginGPUOcclusionQuery"/>.</param>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="BeginGPUOcclusionQuery"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_EndGPUOcclusionQuery")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void EndGPUOcclusionQuery(IntPtr renderPass, uint offset);

    /// <code>extern SDL_DECLSPEC float SDLCALL SDL_GetGPUTimestampFrequency(SDL_GPUDevice *device);</code>
    /// <summary>
    /// Gets GPU timestamp frequency.
    /// <para>Use this to compute wall clock times from timestamps.</para>
    /// </summary>
    /// <param name="device">a GPU context.</param>
    /// <returns>the number of nanoseconds required for a timestamp query to be
    ///          incremented by 1. In other words, nanoseconds per tick. If
    ///          timestamps are not supported by the hardware, 0 will be returned.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetGPUTimestampFrequency")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetGPUTimestampFrequency(IntPtr device);
}
#endif
