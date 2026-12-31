#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC SDL_Surface * SDLCALL SDL_LoadJPG(const char *file);</code>
    /// <summary>
    /// Load a JPEG image from a file.
    /// <para>This is designed as a convenience function for loading images from trusted
    /// sources. Crashes or other issues with invalid content should not be
    /// considered security issues. If you want to load arbitrary images you should
    /// use libjpeg or another image loading library designed with security in
    /// mind.</para>
    /// <para>The new surface should be freed with <see cref="DestroySurface"/>(). Not doing so
    /// will result in a memory leak.</para>
    /// </summary>
    /// <param name="file">the JPG file to load.</param>
    /// <returns>a pointer to a new <see cref="Surface"/> structure or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="DestroySurface"/>
    /// <seealso cref="LoadJPGIO"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_LoadJPG", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr LoadJPG(string file);

    /// <code>extern SDL_DECLSPEC SDL_Surface * SDLCALL SDL_LoadJPG_IO(SDL_IOStream *src, bool closeio);</code>
    /// <summary>
    /// Load a JPEG image from a seekable SDL data stream.
    /// <para>This is designed as a convenience function for loading images from trusted
    /// sources. Crashes or other issues with invalid content should not be
    /// considered security issues. If you want to load arbitrary images you should
    /// use libjpeg or another image loading library designed with security in
    /// mind.</para>
    /// <para>The new surface should be freed with <see cref="DestroySurface"/>(). Not doing so
    /// will result in a memory leak.</para>
    /// </summary>
    /// <param name="src">the data stream for the surface.</param>
    /// <param name="closeio">if <c>true</c>, calls <see cref="CloseIO"/>() on `src` before returning, even
    ///                in the case of an error.</param>
    /// <returns>a pointer to a new <see cref="Surface"/> structure or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="DestroySurface"/>
    /// <seealso cref="LoadJPG"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_LoadJPG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr LoadJPGIO(IntPtr src, [MarshalAs(UnmanagedType.I1)] bool closeio);
}
#endif
