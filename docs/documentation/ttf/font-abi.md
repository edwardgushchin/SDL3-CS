# SDL_ttf font bindings

`TTF.TagToString(0x4379726C, out string script, 4)` sets `script` to `"Cyrl"`.
Use a limit of at least four bytes for a complete tag.

[The wrapper](../../../SDL3-CS/TTF/PInvoke.cs) passes a pointer to five
zeroed bytes on the stack. [SDL_ttf 3.2.2](https://github.com/libsdl-org/SDL_ttf/blob/a1ce3670aec736ecbf0936c43f2f0cc53aa61e5b/src/SDL_ttf.c)
writes at most four tag bytes and appends a terminator only for sizes above
four. The extra zero keeps the UTF-8 read within the buffer even at size four.

[The binding test](../../../SDL3-CS.Tests/TTF/PInvoke.cs) checks the native
signature and calls SDL_ttf with byte limits from zero through five, the
maximum native size and an embedded zero. Run the managed suite with the
matching SDL and SDL_ttf libraries installed beside the test executable.

[Font ABI contract](../../specifications/ttf/font-abi.md)

## Font handles and integer widths

`GetFontWeight` passes the value of the caller's handle to SDL_ttf.
`MeasureString` receives a `size_t` byte count in a `UIntPtr` and widens
it to the existing `ulong` output. `RenderGlyphBlended` checks that the
code point fits in a `uint` before passing it to SDL_ttf. Larger values
throw `OverflowException` so they cannot select a different glyph.
