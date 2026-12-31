#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC const char * SDLCALL SDL_GetCurrentThreadName(void);</code>
    /// <summary>
    /// Get the thread name for the current thread.
    /// <para>Thread names are always available for threads started through
    /// <see cref="CreateThread"/>() or <see cref="CreateThreadWithProperties"/>(). For other threads,
    /// SDL will query the OS if possible. This is not possible on every platform,
    /// and will return <c>null</c> in these cases.</para>
    /// <para>On supported platforms, and for SDL-created threads, this might still
    /// return <c>null</c> if there was an error, or the system is out of memory, etc.</para>
    /// <para>The returned string is owned by SDL and guaranteed to live until the
    /// calling thread terminates. If it needs to be passed to another thread that
    /// might outlive the caller's thread, you should make a copy of the string.</para>
    /// </summary>
    /// <returns>the name of the current thread, or <c>null</c> if not available.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetCurrentThreadName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr GetCurrentThreadName();
}
#endif
