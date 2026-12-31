#if SDL_PREVIEW
using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GamepadCapSenseEvent
    {
        public EventType Type;
        public uint Reserved;
        public ulong Timestamp;
        public uint Which;
        public byte CapSense;
        public byte Down;
        public byte Padding1;
        public byte Padding2;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct NotificationEvent
    {
        public EventType Type;
        public uint Reserved;
        public ulong Timestamp;
        public uint Which;
        public IntPtr ActionId;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct HoldFingerEvent
    {
        public EventType Type;
        public uint Reserved;
        public ulong Timestamp;
        public ulong Which;
        public uint WindowID;
        public uint Fingers;
    }
}
#endif
