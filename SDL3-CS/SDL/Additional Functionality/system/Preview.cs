#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <summary>Reports an OpenHarmony permission decision. Keep the delegate alive while SDL can call it.</summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void RequestOpenHarmonyPermissionCallback(
        IntPtr userdata,
        IntPtr permission,
        [MarshalAs(UnmanagedType.I1)] bool granted);

    public static partial class Props
    {
        public const string GlobalSystemUbuntuTouchAppidString = "SDL.system.ubuntu_touch.appid";
        public const string GlobalSystemUbuntuTouchHookString = "SDL.system.ubuntu_touch.hook";
        public const string GlobalSystemUbuntuTouchAppVersionString = "SDL.system.ubuntu_touch.app_version";
    }

    public enum FormFactor
    {
        Unknown,
        Desktop,
        Laptop,
        Phone,
        Tablet,
        Console,
        Handheld,
        Watch,
        TV,
        Headset,
        Car
    }

    /// <code>extern SDL_DECLSPEC SDL_FormFactor SDLCALL SDL_GetDeviceFormFactor(void);</code>
    /// <summary>
    /// Get the form factor of the current device.
    /// <para>This function guesses what the device may be, but may report inaccurate or
    /// outright wrong results. For example, it may report a laptop as a desktop,
    /// or a car device as a phone.</para>
    /// <para>Depending on the usage, there may be different functions better suited for
    /// each purpose. For example, activating touch controls can be done by
    /// detecting the presence of a touchscreen rather than restricting to phones
    /// and tablets.</para>
    /// </summary>
    /// <returns>the best guess for the form factor of the current device.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="FormFactor"/>
    /// <seealso cref="GetDeviceFormFactorName"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetDeviceFormFactor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial FormFactor GetDeviceFormFactor();

    /// <code>extern SDL_DECLSPEC const char* SDLCALL SDL_GetDeviceFormFactorName(SDL_FormFactor form_factor);</code>
    /// <summary>
    /// Get a short name for the current device.
    /// <para>The name will be in English.</para>
    /// </summary>
    /// <param name="formFactor">the form factor to query.</param>
    /// <returns>a human-readable name for the given form factor, or
    ///          "<see cref="FormFactor.Unknown"/>" if the form factor isn't recognized.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="FormFactor"/>
    /// <seealso cref="GetDeviceFormFactor"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetDeviceFormFactorName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr GetDeviceFormFactorName(FormFactor formFactor);

    /// <code>extern SDL_DECLSPEC const char * SDLCALL SDL_GetOpenHarmonyInternalStoragePath(void);</code>
    /// <summary>
    /// Get the path used for internal storage for this OpenHarmony application.
    /// <para>This path is unique to your application and cannot be written to by other
    /// applications.</para>
    /// <para>Your internal storage path is typically: `/data/storage/el2/base/files`.</para>
    /// </summary>
    /// <returns>the path used for internal storage or <c>null</c> on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetOpenHarmonyInternalStoragePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr GetOpenHarmonyInternalStoragePath();

    /// <code>extern SDL_DECLSPEC int SDLCALL SDL_GetOpenHarmonySDKVersion(void);</code>
    /// <summary>
    /// Query OpenHarmony API level of the current device.
    /// <para>- API level 20: OpenHarmony 6.0.0
    /// - API level 18: OpenHarmony 5.1.0
    /// - API level 16: OpenHarmony 5.0.4
    /// - API level 15: OpenHarmony 5.0.3
    /// - API level 14: OpenHarmony 5.0.2
    /// - API level 13: OpenHarmony 5.0.1
    /// - API level 12: OpenHarmony 5.0.0
    /// - API level 11: OpenHarmony 4.1.0
    /// - API level 10: OpenHarmony 4.0.0
    /// - API level 9: OpenHarmony 3.2.0</para>
    /// </summary>
    /// <returns>the OpenHarmony API level.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetOpenHarmonySDKVersion")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int GetOpenHarmonySDKVersion();

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_IsGooglePlayOnPC(void);</code>
    /// <summary>
    /// Query if the application is running on Google Play Games on PC
    /// </summary>
    /// <returns><c>true</c> if this is Google Play Games on PC, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_IsGooglePlayOnPC")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool IsGooglePlayOnPC();

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_IsPhone(void);</code>
    /// <summary>
    /// Query if the current device is a phone.
    /// <para>If SDL can't determine this, it will return <c>false</c>.</para>
    /// </summary>
    /// <returns><c>true</c> if the device is a phone, <c>false</c> otherwise.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetDeviceFormFactor"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_IsPhone")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool IsPhone();

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_IsUbuntuTouch(void);</code>
    /// <summary>
    /// Detect whether the current platform is Ubuntu Touch.
    /// </summary>
    /// <returns><c>true</c> if the platform is Ubuntu Touch; <c>false</c> otherwise.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_IsUbuntuTouch")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool IsUbuntuTouch();

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_RequestOpenHarmonyPermission(const char *permission, SDL_RequestOpenHarmonyPermissionCallback cb, void *userdata);</code>
    /// <summary>
    /// Request permissions at runtime, asynchronously.
    /// <para>You do not need to call this for built-in functionality of SDL; recording
    /// from a microphone or reading images from a camera, using standard SDL APIs,
    /// will manage permission requests for you.</para>
    /// <para>This function never blocks. Instead, the app-supplied callback will be
    /// called when a decision has been made. This callback may happen on a
    /// different thread, and possibly much later, as it might wait on a user to
    /// respond to a system dialog. If permission has already been granted for a
    /// specific entitlement, the callback will still fire, probably on the current
    /// thread and before this function returns.</para>
    /// <para>If the request submission fails, this function returns <c>false</c> and the
    /// callback will NOT be called, but this should only happen in catastrophic
    /// conditions, like memory running out. Normally there will be a yes or no to
    /// the request through the callback.</para>
    /// <para>For the `permission` parameter, choose a value from here:</para>
    /// <para>https://developer.huawei.com/consumer/en/doc/harmonyos-guides/app-permissions</para>
    /// <para>Strings should be in the form of "ohos.permission.PERMISSION_NAME".</para>
    /// </summary>
    /// <param name="permission">the permission to request.</param>
    /// <param name="cb">the callback to trigger when the request has a response.</param>
    /// <param name="userdata">an app-controlled pointer that is passed to the callback.</param>
    /// <returns><c>true</c> if the request was submitted, <c>false</c> if there was an error
    ///          submitting. The result of the request is only ever reported
    ///          through the callback, not this return value.</returns>
    /// <threadsafety>It is safe to call this function from any thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_RequestOpenHarmonyPermission", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RequestOpenHarmonyPermission(
        string permission,
        RequestOpenHarmonyPermissionCallback cb,
        IntPtr userdata);
}
#endif
