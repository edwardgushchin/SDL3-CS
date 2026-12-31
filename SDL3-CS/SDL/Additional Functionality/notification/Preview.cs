#if SDL_PREVIEW
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    public static partial class Props
    {
        public const string GlobalNotificationHeaderIconString = "SDL.notification.header_icon";
        public const string NotificationActionsPointer = "SDL.notification.actions";
        public const string NotificationActionCountNumber = "SDL.notification.action_count";
        public const string NotificationImagePointer = "SDL.notification.image";
        public const string NotificationMessageString = "SDL.notification.message";
        public const string NotificationPriorityNumber = "SDL.notification.priority";
        public const string NotificationReplacesNumber = "SDL.notification.replaces";
        public const string NotificationSoundString = "SDL.notification.sound";
        public const string NotificationTransientBoolean = "SDL.notification.transient";
        public const string NotificationTitleString = "SDL.notification.title";
    }

    public enum NotificationPriority
    {
        Low = -1,
        Normal,
        High,
        Critical
    }

    public enum NotificationActionType
    {
        Button = 1
    }

    [StructLayout(LayoutKind.Sequential, Size = 128)]
    public struct NotificationAction
    {
        public NotificationActionType Type;
        public IntPtr ActionId;
        public IntPtr ActionLabel;
    }

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_RemoveNotification(SDL_NotificationID notification);</code>
    /// <summary>
    /// Remove a notification.
    /// </summary>
    /// <param name="notification">the ID of the notification to remove.</param>
    /// <returns>True on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="ShowNotificationWithProperties"/>
    /// <seealso cref="ShowNotification"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_RemoveNotification")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RemoveNotification(uint notification);

    /// <code>extern SDL_DECLSPEC bool SDLCALL SDL_RequestNotificationPermission(void);</code>
    /// <summary>
    /// Requests permission from the system to display notifications.
    /// <para>A return value of `<c>true</c>` only means that the system supports notifications,
    /// and that the request for permission was successfully issued. It does not
    /// reflect any user settings to allow or deny notifications.</para>
    /// </summary>
    /// <returns>True on success or <c>false</c> on failure; call <see cref="GetError"/>() for more
    ///          information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="ShowNotification"/>
    /// <seealso cref="ShowNotificationWithProperties"/>
    /// <seealso cref="NotificationAction"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_RequestNotificationPermission")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RequestNotificationPermission();

    /// <code>extern SDL_DECLSPEC SDL_NotificationID SDLCALL SDL_ShowNotification(const char *title, const char *message, SDL_Surface *image, SDL_NotificationAction *actions, int num_actions);</code>
    /// <summary>
    /// Show a system notification with normal priority.
    /// </summary>
    /// <param name="title">UTF-8 title text, required.</param>
    /// <param name="message">UTF-8 message text, may be <c>null</c>.</param>
    /// <param name="image">The image associated with this notification, may be <c>null</c>.</param>
    /// <param name="actions">An array of actions to attach to the notification, may be
    ///                <c>null</c>.</param>
    /// <param name="numActions">The number of actions in the actions array.</param>
    /// <returns>A non-zero <c>SDL_NotificationID</c> on success or 0 on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="ShowNotificationWithProperties"/>
    /// <seealso cref="NotificationAction"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_ShowNotification", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial uint ShowNotification(
        string? title,
        string? message,
        IntPtr image,
        NotificationAction* actions,
        int numActions);

    /// <code>extern SDL_DECLSPEC SDL_NotificationID SDLCALL SDL_ShowNotificationWithProperties(SDL_PropertiesID props);</code>
    /// <summary>
    /// Show a system notification.
    /// <para>System notifications are small, asynchronous popup windows that notify the
    /// user of some information. How they are displayed is system dependent.</para>
    /// <para>These are the supported properties:</para>
    /// <para>- `<see cref="Props.NotificationTitleString"/>`: the title of the notification, in
    ///   UTF-8 encoding. This property is required.
    /// - `<see cref="Props.NotificationActionsPointer"/>`: An array of pointers to
    ///   `<see cref="NotificationAction"/>` structs that will add actions to the
    ///   notification, usually in the form of buttons or menu items. Note that
    ///   systems may have a limit on the maximum number of actions that a
    ///   notification can have.
    /// - `<c>SDL_PROP_NOTIFICATIONS_ACTION_COUNT_NUMBER</c>`: the number of actions in
    ///   the array of actions, if it exists.
    /// - `<see cref="Props.NotificationImagePointer"/>`: a pointer to an `<see cref="Surface"/>`
    ///   containing an image that will be attached to the notification. In most
    ///   cases, the image is displayed in the form of a large icon or thumbnail
    ///   alongside the message body. Notifications on Apple platforms can be
    ///   expanded to show a larger format image.
    /// - `<see cref="Props.NotificationMessageString"/>`: the message body of the
    ///   notification, in UTF-8 encoding.
    /// - `<see cref="Props.NotificationPriorityNumber"/>`: an `<see cref="NotificationPriority"/>`
    ///   value representing the notification priority.
    /// - `<see cref="Props.NotificationReplacesNumber"/>`: the `<c>SDL_NotificationID</c>` of a
    ///   previously shown notification that this notification should replace.
    /// - `<see cref="Props.NotificationSoundString"/>`: sets a sound to play when the
    ///   notification is shown. This can have the value "default", to play the
    ///   system default notification sound, "silent", to play no sound, or contain
    ///   the path to a file with a custom sound. The paths and formats that can be
    ///   used for custom sounds are system-specific, and can have some
    ///   restrictions, depending on the platform:
    /// - Apple platforms require that the sound file is contained within the app
    ///   bundle. Supported formats are: Linear PCM, MA4 (IMA/ADPCM), uLaw, or
    ///   aLaw, in an .aiff, .wav, or .caf file.
    /// - Windows can only play custom notification sounds when the app is packaged
    ///   inside an MSIX installer. Playback from arbitrary file paths is not
    ///   supported. Supported formats are: .aac, .flac, .m4a, .mp3, .wav, and
    ///   .wma.
    /// - Unix platforms can generally load sounds from any arbitrary path, as long
    ///   as the read permissions are correct. Supported formats are: ogg/opus,
    ///   ogg/vorbis, and wav/pcm. If this property is not set, the system default
    ///   sound will be used.
    /// - `<see cref="Props.NotificationTransientBoolean"/>`: <c>true</c> if the notification
    ///   should not persist in the system notification center after initially
    ///   being shown.</para>
    /// <para>Not all properties are supported by all platforms.</para>
    /// <para>Notifications are available on: - Windows 10 or higher - macOS 10.14 or
    /// higher - iOS 11 or higher - *nix platforms that support the
    /// org.freedesktop.Notifications, or org.freedesktop.portal.Notification
    /// interfaces</para>
    /// </summary>
    /// <param name="props">the properties to be used when creating this notification.</param>
    /// <returns>A non-zero <c>SDL_NotificationID</c> on success or 0 on failure; call
    ///          <see cref="GetError"/>() for more information.</returns>
    /// <since>This function is available since SDL 3.6.0.</since>
    /// <seealso cref="ShowNotification"/>
    /// <seealso cref="NotificationAction"/>
    /// <seealso cref="NotificationPriority"/>
    [LibraryImport(SDLLibrary, EntryPoint = "SDL_ShowNotificationWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint ShowNotificationWithProperties(uint props);
}
#endif
