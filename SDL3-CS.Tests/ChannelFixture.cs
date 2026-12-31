namespace SDL3.Tests;

// Exercise a future binding without exporting it from the wrapper.
internal static class ChannelFixture
{
#if SDL_PREVIEW
    public const int Notification = 1;

    /// <code>SDL_ShowNotification</code>
    /// <summary>Test the Preview API boundary.</summary>
    /// <since>This function is available since SDL 3.6.0.</since>
    public static int ShowNotification() => Notification;
#endif
}
