#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <code>extern SDL_DECLSPEC SDL_MALLOC void * SDLCALL SDL_aligned_alloc_zero(size_t alignment, size_t size);</code>
    /// <summary>
    /// Allocate zero-initialized memory aligned to a specific alignment.
    /// <para>The memory returned by this function must be freed with <see cref="AlignedFree"/>(),
    /// _not_ <see cref="Free"/>().</para>
    /// <para>If `alignment` is less than the size of `void *`, it will be increased to
    /// match that.</para>
    /// <para>The returned memory address will be a multiple of the alignment value, and
    /// the size of the memory allocated will be a multiple of the alignment value.</para>
    /// </summary>
    /// <param name="alignment">the alignment of the memory.</param>
    /// <param name="size">the size to allocate.</param>
    /// <returns>a pointer to the aligned memory, or <c>null</c> if allocation failed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="AlignedFree"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_aligned_alloc_zero")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr AlignedAllocZero(nuint alignment, nuint size);

    /// <code>extern SDL_DECLSPEC long long SDLCALL SDL_wcstoll(const wchar_t *str, wchar_t **endp, int base);</code>
    /// <summary>
    /// Parse a `long long` from a wide string.
    /// <para>If `str` starts with whitespace, then those whitespace characters are
    /// skipped before attempting to parse the number.</para>
    /// <para>If the parsed number does not fit inside a `long long`, the result is
    /// clamped to the minimum and maximum representable `long long` values.</para>
    /// </summary>
    /// <param name="str">The <c>null</c>-terminated wide string to read. Must not be <c>null</c>.</param>
    /// <param name="endp">If not <c>null</c>, the address of the first invalid wide character
    ///             (i.e. the next character after the parsed number) will be
    ///             written to this pointer.</param>
    /// <param name="radix">The base of the integer to read. Supported values are 0 and 2
    ///             to 36 inclusive. If 0, the base will be inferred from the
    ///             number's prefix (0x for hexadecimal, 0 for octal, decimal
    ///             otherwise).</param>
    /// <returns>the parsed `long long`, or 0 if no number could be parsed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_wcstoll")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long Wcstoll(IntPtr str, IntPtr endp, int radix);

    /// <code>extern SDL_DECLSPEC unsigned long SDLCALL SDL_wcstoul(const wchar_t *str, wchar_t **endp, int base);</code>
    /// <summary>
    /// Parse an `unsigned long` from a wide string.
    /// <para>If `str` starts with whitespace, then those whitespace characters are
    /// skipped before attempting to parse the number.</para>
    /// <para>If the parsed number does not fit inside an `unsigned long`, the result is
    /// clamped to the minimum and maximum representable `unsigned long` values.</para>
    /// </summary>
    /// <param name="str">The <c>null</c>-terminated wide string to read. Must not be <c>null</c>.</param>
    /// <param name="endp">If not <c>null</c>, the address of the first invalid wide character
    ///             (i.e. the next character after the parsed number) will be
    ///             written to this pointer.</param>
    /// <param name="radix">The base of the integer to read. Supported values are 0 and 2
    ///             to 36 inclusive. If 0, the base will be inferred from the
    ///             number's prefix (0x for hexadecimal, 0 for octal, decimal
    ///             otherwise).</param>
    /// <returns>the parsed `unsigned long`, or 0 if no number could be parsed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_wcstoul")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial CULong Wcstoul(IntPtr str, IntPtr endp, int radix);

    /// <code>extern SDL_DECLSPEC unsigned long long SDLCALL SDL_wcstoull(const wchar_t *str, wchar_t **endp, int base);</code>
    /// <summary>
    /// Parse an `unsigned long long` from a wide string.
    /// <para>If `str` starts with whitespace, then those whitespace characters are
    /// skipped before attempting to parse the number.</para>
    /// <para>If the parsed number does not fit inside an `unsigned long long`, the
    /// result is clamped to the minimum and maximum representable `unsigned long
    /// long` values.</para>
    /// </summary>
    /// <param name="str">The <c>null</c>-terminated wide string to read. Must not be <c>null</c>.</param>
    /// <param name="endp">If not <c>null</c>, the address of the first invalid wide character
    ///             (i.e. the next character after the parsed number) will be
    ///             written to this pointer.</param>
    /// <param name="radix">The base of the integer to read. Supported values are 0 and 2
    ///             to 36 inclusive. If 0, the base will be inferred from the
    ///             number's prefix (0x for hexadecimal, 0 for octal, decimal
    ///             otherwise).</param>
    /// <returns>the parsed `unsigned long long`, or 0 if no number could be
    ///          parsed.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_wcstoull")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ulong Wcstoull(IntPtr str, IntPtr endp, int radix);
}
#endif
