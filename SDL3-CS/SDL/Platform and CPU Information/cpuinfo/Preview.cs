#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_HasSVE2(void);</code>
    /// <summary>
    /// Determine whether the CPU has SVE2 (Scalable Vector Extension 2).
    /// <para>This is only relevant on ARM64 Linux. On other platforms it always returns
    /// <c>false</c>.</para>
    /// </summary>
    /// <returns><c>true</c> if the CPU has SVE2, <c>false</c> otherwise.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_HasSVE2")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool HasSVE2();
}
#endif
