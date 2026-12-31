# Raw PCM input

Stable and Preview must preserve the public `in IntPtr spec` signatures of
`Mixer.LoadRawAudio`, `LoadRawAudioIO`, `LoadRawAudioNoCopy` and `SetTrackRawIOStream`.
Each native call receives the pointer stored in `spec` as a single
`const SDL_AudioSpec *`. An 800-byte buffer of stereo 32-bit float PCM
contains 100 frames. A track can play a stream in that format.
With the ownership flags cleared, callers retain the buffer or stream.
