#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void BeginGPUComputePass2Import(IntPtr library)
    {
        Check(
            library, "SDL_BeginGPUComputePass2", "BeginGPUComputePass2",
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUComputePassInfo*));
    }

    internal static void BeginGPUCopyPass2Import(IntPtr library)
    {
        Check(
            library, "SDL_BeginGPUCopyPass2", "BeginGPUCopyPass2",
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUCopyPassInfo*));
    }

    internal static void BeginGPUOcclusionQueryImport(IntPtr library)
    {
        Check(
            library, "SDL_BeginGPUOcclusionQuery", "BeginGPUOcclusionQuery",
            typeof(void),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUOcclusionQueryType),
            typeof(uint));
    }

    internal static void BeginGPURenderPass2Import(IntPtr library)
    {
        Check(
            library, "SDL_BeginGPURenderPass2", "BeginGPURenderPass2",
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPURenderPassInfo*));
    }

    internal static void CopyGPUBufferToTextureImport(IntPtr library)
    {
        Check(
            library, "SDL_CopyGPUBufferToTexture", "CopyGPUBufferToTexture",
            typeof(void),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUTextureCopyInfo*),
            typeof(global::SDL3.SDL.GPUTextureRegion*),
            typeof(bool));
    }

    internal static void CopyGPUTextureToBufferImport(IntPtr library)
    {
        Check(
            library, "SDL_CopyGPUTextureToBuffer", "CopyGPUTextureToBuffer",
            typeof(void),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUTextureRegion*),
            typeof(global::SDL3.SDL.GPUTextureCopyInfo*),
            typeof(bool));
    }

    internal static void CreateGPUShader2Import(IntPtr library)
    {
        Check(
            library, "SDL_CreateGPUShader2", "CreateGPUShader2",
            typeof(IntPtr),
            typeof(IntPtr),
            typeof(global::SDL3.SDL.GPUShaderCreateInfo2*));
    }

    internal static void EndGPUOcclusionQueryImport(IntPtr library)
    {
        Check(
            library, "SDL_EndGPUOcclusionQuery", "EndGPUOcclusionQuery",
            typeof(void),
            typeof(IntPtr),
            typeof(uint));
    }

    internal static void GetGPUTimestampFrequencyImport(IntPtr library)
    {
        Check(library, "SDL_GetGPUTimestampFrequency", "GetGPUTimestampFrequency", typeof(float), typeof(IntPtr));
    }
}
#endif
