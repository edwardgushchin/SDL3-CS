#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <summary>Reports tray menu visibility changes. Keep the delegate alive while SDL can call it.</summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void TrayMenuOpenCallback(
        IntPtr userdata,
        IntPtr menu,
        [MarshalAs(UnmanagedType.I1)] bool open);

    public static partial class Props
    {
        public const string TrayCreateIconPointer = "SDL.tray.create.icon";
        public const string TrayCreateTooltipString = "SDL.tray.create.tooltip";
        public const string TrayCreateUserdataPointer = "SDL.tray.create.userdata";
        public const string TrayCreateActivateCallbackPointer = "SDL.tray.create.activate_callback";
        public const string TrayCreateContextMenuCallbackPointer = "SDL.tray.create.context_menu_callback";
        public const string TrayCreateSecondaryActivateCallbackPointer = "SDL.tray.create.secondary_activate_callback";
    }

    /// <code>extern SDL_DECLSPEC SDL_Tray * SDLCALL SDL_CreateTrayWithProperties(SDL_PropertiesID props);</code>
    /// <summary>
    /// Create an icon to be placed in the operating system's tray, or equivalent.
    /// <para>Many platforms advise not using a system tray unless persistence is a
    /// necessary feature. Avoid needlessly creating a tray icon, as the user may
    /// feel like it clutters their interface.</para>
    /// <para>You should set the <c>SDL_PROP_APP_METADATA_IDENTIFIER_STRING</c> property to
    /// ensure correct behaviour on some platforms like Linux. Some desktop
    /// environments also show <c>SDL_PROP_APP_METADATA_NAME_STRING</c> as the name of the
    /// tray icon.</para>
    /// <para>These are the supported properties:</para>
    /// <para>- `<see cref="Props.TrayCreateIconPointer"/>`: an <see cref="Surface"/> to be used as the
    ///   tray icon. May be <c>null</c>. If you add alternate images to the icon with
    ///   <see cref="AddSurfaceAlternateImage"/>(), SDL will use the size closest to the one
    ///   requested by the system.
    /// - `<see cref="Props.TrayCreateTooltipString"/>`: a tooltip to be displayed when the
    ///   mouse hovers the icon in UTF-8 encoding. Not supported on all platforms.
    ///   May be <c>null</c>.
    /// - `<see cref="Props.TrayCreateUserdataPointer"/>`: an optional pointer to associate
    ///   with the tray, which will be passed to activate callbacks. May be <c>null</c>.
    /// - `<see cref="Props.TrayCreateActivateCallbackPointer"/>`: an
    ///   <c>SDL_TrayActivateCallback</c> to be invoked when the tray icon is activated,
    ///   usually by a left click or by selecting it with the keyboard. If this is
    ///   set, the tray menu is not shown on activation. May be <c>null</c>.
    /// - `<see cref="Props.TrayCreateContextMenuCallbackPointer"/>`: an
    ///   <c>SDL_TrayActivateCallback</c> to be invoked when the context menu for the tray
    ///   icon is requested, usually by a right click. If this is set, the tray
    ///   menu is not shown on this request. May be <c>null</c>. On Linux, the desktop
    ///   environment usually shows the tray menu itself and doesn't make this
    ///   request when a tray menu is set.
    /// - `<see cref="Props.TrayCreateSecondaryActivateCallbackPointer"/>`: an
    ///   <c>SDL_TrayActivateCallback</c> to be invoked when the tray icon gets a
    ///   secondary activation, usually by a middle click. May be <c>null</c>.</para>
    /// <para>When a tray menu is set and there is no callback for an activation or
    /// context menu request, the tray menu will be shown. You can use
    /// <see cref="SetTrayMenuOpenCallback"/>() to be notified when a menu is opened.</para>
    /// </summary>
    /// <param name="props">the properties to use.</param>
    /// <returns>The newly created system tray icon.</returns>
    /// <threadsafety>This function should only be called on the main thread.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="DestroyTray"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_CreateTrayWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr CreateTrayWithProperties(uint props);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetTrayIconRect(SDL_Tray *tray, SDL_Rect *rect);</code>
    /// <summary>
    /// Get the area of a tray icon in global screen coordinates.
    /// <para>This can be used to position a window next to the tray icon.</para>
    /// <para>This is not supported on Linux, where the desktop environment doesn't
    /// report where the tray icon is. The area may also not be available if the
    /// tray icon is hidden.</para>
    /// </summary>
    /// <param name="tray">the tray icon to query.</param>
    /// <param name="rect">a pointer filled in with the tray icon area.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               tray.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetTrayIconRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool GetTrayIconRect(IntPtr tray, Rect* rect);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_GetTrayVisible(SDL_Tray *tray);</code>
    /// <summary>
    /// Get whether a tray icon is visible.
    /// </summary>
    /// <param name="tray">the tray icon to query.</param>
    /// <returns><c>true</c> if the tray icon is visible, <c>false</c> if it is hidden or on
    ///          failure; call <see cref="GetError"/>() for more information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               tray.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="SetTrayVisible"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_GetTrayVisible")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetTrayVisible(IntPtr tray);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetTrayMenuOpenCallback(SDL_TrayMenu *menu, SDL_TrayMenuOpenCallback callback, void *userdata);</code>
    /// <summary>
    /// Sets a callback to be invoked when the menu is opened or closed.
    /// <para>The callback is invoked before the menu is displayed, so it can be used to
    /// update the menu contents, and again after the menu has closed. This works
    /// for both tray menus and submenus.</para>
    /// <para>This is not supported on Linux, where the desktop environment doesn't
    /// reliably report when a menu is opened and closed.</para>
    /// </summary>
    /// <param name="menu">the menu to be updated.</param>
    /// <param name="callback">a callback to be invoked when the menu is opened or closed.</param>
    /// <param name="userdata">an optional pointer to pass extra data to the callback when
    ///                 it will be invoked.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               tray.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetTrayMenuOpenCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetTrayMenuOpenCallback(
        IntPtr menu,
        TrayMenuOpenCallback? callback,
        IntPtr userdata);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_SetTrayVisible(SDL_Tray *tray, bool visible);</code>
    /// <summary>
    /// Show or hide a tray icon.
    /// <para>Tray icons are visible when they are created.</para>
    /// </summary>
    /// <param name="tray">the tray icon to be updated.</param>
    /// <param name="visible"><c>true</c> to show the tray icon, <c>false</c> to hide it.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               tray.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="GetTrayVisible"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_SetTrayVisible")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetTrayVisible(IntPtr tray, [MarshalAs(UnmanagedType.I1)] bool visible);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_ShowTrayMenu(SDL_Tray *tray, const SDL_FPoint *position);</code>
    /// <summary>
    /// Show the tray menu.
    /// <para>This can be used to show the tray menu from an activate callback, for
    /// example to decide whether to show the menu based on application state.</para>
    /// <para>On Windows, the menu is shown at the given position, or at the mouse
    /// position if it's <c>null</c>. To show the menu where the tray icon was activated,
    /// pass the position given to the activate callback. On macOS, the menu is
    /// always shown below the tray icon.</para>
    /// <para>This is not supported on Linux, where the desktop environment decides when
    /// to show the tray menu.</para>
    /// </summary>
    /// <param name="tray">the tray icon whose menu should be shown.</param>
    /// <param name="position">the position to show the menu in global screen coordinates,
    ///                 or <c>null</c> to use the default position.</param>
    /// <returns><c>true</c> on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <threadsafety>This function should be called on the thread that created the
    ///               tray.</threadsafety>
    /// <since>This function is available since SDL 3.6.0.</since>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_ShowTrayMenu")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe partial bool ShowTrayMenu(IntPtr tray, FPoint* position);
}
#endif
