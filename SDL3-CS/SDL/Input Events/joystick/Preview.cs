#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string JoystickContainerIDString = "SDL.joystick.container_id";
        public const string JoystickSystemGuideButtonBoolean = "SDL.joystick.system_guide_button";
    }

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetJoystickSensorData(SDL_Joystick *joystick, SDL_SensorType type, float *data, int num_values);</code>
    /// <summary>
    /// Get the current state of a joystick sensor.
    /// <para>The number of values and interpretation of the data is sensor dependent.
    /// See the remarks in <see cref="SensorType"/> for details for each type of sensor.</para>
    /// </summary>
    /// <param name="joystick">the joystick to query.</param>
    /// <param name="type">the type of sensor to query.</param>
    /// <param name="data">a pointer filled with the current sensor state.</param>
    /// <param name="numValues">the number of values to write to data.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetJoystickSensorData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool GetJoystickSensorData(
        IntPtr joystick,
        SensorType type,
        float* data,
        int numValues);

    /// <code>extern SDL_DECLSPEC float SDLCALL SDL_GetJoystickSensorDataRate(SDL_Joystick *joystick, SDL_SensorType type);</code>
    /// <summary>
    /// Get the data rate (number of events per second) of a joystick sensor.
    /// </summary>
    /// <param name="joystick">the joystick to query.</param>
    /// <param name="type">the type of sensor to query.</param>
    /// <returns>the data rate, or 0.0f if the data rate is not available.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetJoystickSensorDataRate")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetJoystickSensorDataRate(IntPtr joystick, SensorType type);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_JoystickHasSensor(SDL_Joystick *joystick, SDL_SensorType type);</code>
    /// <summary>
    /// Return whether a joystick has a particular sensor.
    /// <para>Sensors are disabled by default and <see cref="SetJoystickSensorEnabled"/>() is used
    /// to enable them.</para>
    /// </summary>
    /// <param name="joystick">the joystick to query.</param>
    /// <param name="type">the type of sensor to query.</param>
    /// <returns><c>true</c> if the sensor exists, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetJoystickSensorData"/>
    /// <seealso cref="GetJoystickSensorDataRate"/>
    /// <seealso cref="SetJoystickSensorEnabled"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_JoystickHasSensor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool JoystickHasSensor(IntPtr joystick, SensorType type);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_JoystickSensorEnabled(SDL_Joystick *joystick, SDL_SensorType type);</code>
    /// <summary>
    /// Query whether sensor data reporting is enabled for a joystick.
    /// </summary>
    /// <param name="joystick">the joystick to query.</param>
    /// <param name="type">the type of sensor to query.</param>
    /// <returns><c>true</c> if the sensor is enabled, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="SetJoystickSensorEnabled"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_JoystickSensorEnabled")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool JoystickSensorEnabled(IntPtr joystick, SensorType type);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetJoystickSensorEnabled(SDL_Joystick *joystick, SDL_SensorType type, bool enabled);</code>
    /// <summary>
    /// Set whether data reporting for a joystick sensor is enabled.
    /// <para>Sensors are disabled by default and this function is used to enable them.</para>
    /// </summary>
    /// <param name="joystick">the joystick to update.</param>
    /// <param name="type">the type of sensor to enable/disable.</param>
    /// <param name="enabled">whether data reporting should be enabled.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="JoystickHasSensor"/>
    /// <seealso cref="JoystickSensorEnabled"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetJoystickSensorEnabled")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetJoystickSensorEnabled(
        IntPtr joystick,
        SensorType type,
        [MarshalAs(UnmanagedType.I1)] bool enabled);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_TryLockJoysticks(void) SDL_TRY_ACQUIRE(true, SDL_joystick_lock);</code>
    /// <summary>
    /// Locking for atomic access to the joystick API.
    /// <para>The SDL joystick functions are thread-safe, however you can lock the
    /// joysticks while processing to guarantee that the joystick list won't change
    /// and joystick and gamepad events will not be delivered.</para>
    /// </summary>
    /// <returns><c>true</c> if the joysticks were successfully locked, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_TryLockJoysticks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool TryLockJoysticks();
}
#endif
