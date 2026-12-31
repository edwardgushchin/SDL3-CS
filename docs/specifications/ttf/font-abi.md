# SDL_ttf font and text ABI

On both release channels, `TTF.TagToString(uint, out string, nuint)` passes a
writable byte buffer to SDL_ttf. Return up to four bytes as UTF-8, stopping
at the first zero byte or the caller's byte limit. A zero limit yields an
empty string. Large limits must not increase the allocation.

[Implementation and checks](../../documentation/ttf/font-abi.md)

Keep the public signatures of `GetFontWeight`, `MeasureString` and
`RenderGlyphBlended`. Pass the font handle by value. Read the measured
byte count as native-sized unsigned data before widening to `ulong`.
Pass the glyph as `Uint32` and reject larger values with `OverflowException`
before entering SDL_ttf.
