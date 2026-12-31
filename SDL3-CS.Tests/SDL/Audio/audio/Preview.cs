#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void GetAudioDevicePropertiesImport(IntPtr library)
    {
        Check(library, "SDL_GetAudioDeviceProperties", "GetAudioDeviceProperties", typeof(uint), typeof(uint));
    }
}
#endif
