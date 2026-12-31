# Passing raw audio to SDL_mixer

Pass the address of an initialized `SDL.AudioSpec` as `spec`. The four
[raw PCM methods](../../specifications/mixer/raw-pcm.md) keep their
public `in IntPtr` parameter for binary compatibility. Each wrapper
forwards its value to a private Cdecl import in
[PInvoke.cs](../../../SDL3-CS/Mixer/PInvoke.cs). Passing the address of
the pointer would make SDL_mixer read pointer bytes as the sample format.

Keep borrowed PCM memory alive until the no-copy audio object is destroyed.
When `closeio` is false, close the stream after its last use. The
[tests](../../../SDL3-CS.Tests/Mixer/PInvoke.cs) destroy the track before
closing its stream and destroy the audio object before unpinning its buffer.
