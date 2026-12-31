#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC char * SDLCALL SDL_GetCachePath(const char *org, const char *app);</code>
    /// <summary>
    /// Get the user-and-app-specific path where cache files can be written.
    /// <para>Some platforms offer a designated space on the filesystem for cached data
    /// (data downloaded or calculated and saved to local files to avoid the
    /// expense of obtaining it again, but can be reproduced if lost).</para>
    /// <para>It's possible that the system will know not to back up these specific files
    /// and/or it will know to clear these files out from time to time. If
    /// available, it might be useful to take advantage of this directory instead
    /// of storing everything in one place.</para>
    /// <para>This function will decide the appropriate location in the native
    /// filesystem, create the directory if necessary, and return a string of the
    /// absolute path to the directory in UTF-8 encoding.</para>
    /// <para>On Windows, the string might look like:</para>
    /// <para>`C:\\Users\\bob\\AppData\\Local\\My Company\\My Program Name\\`</para>
    /// <para>On Linux, the string might look like:</para>
    /// <para>`/home/bob/.cache/My Program Name/`</para>
    /// <para>On macOS, the string might look like:</para>
    /// <para>`/Users/bob/Library/Cache/My Program Name/`</para>
    /// <para>This function may return <c>null</c> if there is no designated cache directory for
    /// a given platform. Best practices in this case is not to treat this as a
    /// fatal error, but instead fall back to <see cref="GetPrefPath"/>() as a safe place to
    /// write files generically, and write cache files somewhere under that path.</para>
    /// <para>Both the org and app strings may become part of a directory name, so please
    /// follow these rules:</para>
    /// <para>- Use the same strings you would pass to <see cref="GetPrefPath"/>!
    /// - Try to use the same org string (_including case-sensitivity_) for all
    ///   your applications that use this function.
    /// - Always use a unique app string for each one, and make sure it never
    ///   changes for an app once you've decided on it.
    /// - Unicode characters are legal, as long as they are UTF-8 encoded, but...
    /// - ...only use letters, numbers, and spaces. Avoid punctuation like "Game
    ///   Name 2: Bad Guy's Revenge!" ... "Game Name 2" is sufficient.</para>
    /// <para>Unlike <see cref="GetPrefPath"/>(), where historical mistakes were made, `org` is
    /// _not_ allowed to be <c>null</c> or "". New apps should specify proper strings here
    /// (even if they need to fall back to <c>null</c> or "" for <see cref="GetPrefPath"/>() to keep
    /// existing app installations working without disruption).</para>
    /// <para>The returned path is guaranteed to end with a path separator ('\\' on
    /// Windows, '/' on most other platforms).</para>
    /// </summary>
    /// <param name="org">the name of your organization.</param>
    /// <param name="app">the name of your application.</param>
    /// <returns>a UTF-8 string of the user's cache directory in platform-dependent
    ///          notation. <c>null</c> if there's a problem (creating directory failed,
    ///          etc.). This should be freed with <see cref="Free"/>() when it is no longer
    ///          needed. Returns <c>null</c> if platform has no separate cache directory,
    ///          but this isn't strictly speaking an error.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetPrefPath"/>
    /// <seealso cref="GetBasePath"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetCachePath", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr GetCachePath(string? org, string app);
}
#endif
