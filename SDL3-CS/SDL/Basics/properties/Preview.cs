#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC int SDLCALL SDL_GetNumProperties(SDL_PropertiesID props);</code>
    /// <summary>
    /// Get the current number of items in a group of properties.
    /// <para>For an invalid <c>SDL_PropertiesID</c>, this returns zero and does not set an
    /// error message.</para>
    /// </summary>
    /// <param name="props">the properties to query.</param>
    /// <returns>the number of property items available.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetNumProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int GetNumProperties(uint props);
}
#endif
