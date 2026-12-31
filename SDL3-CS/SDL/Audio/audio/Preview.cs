#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string AudioDeviceContainerIDString = "SDL.audio.device.container_id";
        public const string AudioDeviceUniqueIDString = "SDL.audio.device.unique_id";
    }

    /// <code>extern SDL_DECLSPEC SDL_PropertiesID SDLCALL SDL_GetAudioDeviceProperties(SDL_AudioDeviceID devid);</code>
    /// <summary>
    /// Get the properties associated with an audio device.
    /// <para>This can be used with both logical and physical devices. Note that while
    /// apps can hang any data they want here, physical device IDs are global; it
    /// would be better to assign data to one's own logical device so it doesn't
    /// interfere with other parts of the program that might be using the same
    /// physical device ID.</para>
    /// <para>Properties provided by SDL for physical devices will also be made available
    /// on their associated logical devices, unless otherwise noted.</para>
    /// <para>The application can hang any data it wants here, but the following
    /// properties are understood by SDL:</para>
    /// <para>- `<see cref="Props.AudioDeviceContainerIDString"/>`: a string identifying the
    ///   container for this audio device, if available. This can be compared with
    ///   <see cref="Props.GamepadContainerIDString"/> to find associated controllers.
    /// - `<see cref="Props.AudioDeviceUniqueIDString"/>`: This identifier can be used to
    ///   locate a specific device. In optimal conditions, this identifier will not
    ///   change between runs of an app, hardware disconnection, and system
    ///   reboots. However, depending on the hardware, operating system, and other
    ///   circumstances, a device's identifier may change, so if the app cannot
    ///   find a device with a previously queried identifier, the user should be
    ///   prompted to choose a new device (possibly the same device, now with a new
    ///   identifier). Device identifier strings have no specific format, the
    ///   format may change in the future without warning, and are likely different
    ///   between different operating systems on the same hardware. If the system
    ///   cannot reasonably provide a unique identifier, this property will not be
    ///   set. Note that property is useful for finding specific hardware again on
    ///   a later run of the app, but often times it's better to just open the
    ///   default device (<see cref="AudioDeviceDefaultPlayback"/> or
    ///   <see cref="AudioDeviceDefaultRecording"/>), and let the user set this up
    ///   globally on their platform.</para>
    /// </summary>
    /// <param name="devid">the audio device instance id to query.</param>
    /// <returns>a valid property ID on success or 0 on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetAudioDeviceProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint GetAudioDeviceProperties(uint devid);
}
#endif
