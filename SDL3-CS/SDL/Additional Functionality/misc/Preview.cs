#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC char * SDLCALL SDL_EncodeURL(const char *str, const char *no_encode_chars);</code>
    /// <summary>
    /// Encode a string for use in a URL.
    /// <para>This encodes a string according to RFC3986 section 2, using
    /// "percent-encoding," which is the act of turning a single byte into a
    /// three-character sequence. For example, a space character (ASCII 32, or
    /// 0x20) is converted into the string "%20".</para>
    /// <para>Only certain bytes are encoded. What RFC3986 calls "unreserved characters"
    /// are not: low-ASCII alphanumeric chars, and four others: `=._~`.</para>
    /// <para>While using UTF-8 is encouraged, this function does not care if the string
    /// is well-formed UTF-8; it will treat the string as individual bytes to
    /// encode, with some of those bytes being unreserved characters.</para>
    /// <para>This function's primary use is encoding strings for use as parameters
    /// appended to a URL passed to <see cref="OpenURL"/>(), however, this can _also_ be
    /// useful on some systems for passing a filesystem path with a "file://"
    /// prefix to that function to launch a file manager. In such cases, it would
    /// be better if '/' and '\\' aren't encoded, so one can pass a <c>null</c>-terminated
    /// list of characters to `noEncodeChars` to add to the list of characters
    /// that aren't encoded:</para>
    /// <para>```c
    /// char *encoded = <see cref="EncodeURL"/>(MyFilePath, "/\\");
    /// ```</para>
    /// <para>These characters will be added to the normal "unreserved characters" list
    /// and not encoded. Passing <c>null</c> is valid and adds no characters to the list.</para>
    /// </summary>
    /// <param name="str">the string to encode.</param>
    /// <param name="noEncodeChars">a string of extra characters that are not to be
    ///                        encoded.</param>
    /// <returns>the encoded string or <c>null</c> on failure; call <see cref="GetError"/>() for
    ///          more information. This should be freed with <see cref="Free"/>() when it is
    ///          no longer needed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_EncodeURL", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr EncodeURL(string str, string? noEncodeChars);
}
#endif
