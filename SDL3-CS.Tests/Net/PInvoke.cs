using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using N = SDL3.Net;

namespace SDL3.Tests.Networking;

internal static unsafe class PInvokeTests
{
    private static void Check(bool ok, [CallerArgumentExpression(nameof(ok))] string? expression = null)
    {
        TestAssert.True(ok, expression!);
    }

    internal static void Run()
    {
        var imports = typeof(N).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(m => m.IsDefined(typeof(LibraryImportAttribute))).ToArray();
        Check(imports.Length == 34);
        foreach (var method in imports)
        {
            var import = method.GetCustomAttribute<LibraryImportAttribute>()!;
            Check(import.LibraryName == "SDL3_net");
            Check(import.EntryPoint == "NET_" + method.Name.Replace("Native", ""));
            Check(method.GetCustomAttribute<UnmanagedCallConvAttribute>()!.CallConvs!.Single() == typeof(CallConvCdecl));
            if (method.ReturnType == typeof(bool))
            {
                Check(method.ReturnParameter.GetCustomAttribute<MarshalAsAttribute>()!.Value == UnmanagedType.I1);
            }
        }

        var resolver = typeof(N).GetMethod(nameof(N.ResolveHostname))!;
        Check(resolver.GetCustomAttribute<LibraryImportAttribute>()!.StringMarshalling == StringMarshalling.Utf8);
        Check(sizeof(N.Status) == 4);
        Check(Marshal.OffsetOf<N.Datagram>(nameof(N.Datagram.Addr)) == 0);
        Check(sizeof(N.Datagram) == 4 * IntPtr.Size);
        Check(Marshal.OffsetOf<N.Datagram>(nameof(N.Datagram.Port)) == IntPtr.Size);
        Check(Marshal.OffsetOf<N.Datagram>(nameof(N.Datagram.Buf)) == 2 * IntPtr.Size);
        Check(Marshal.OffsetOf<N.Datagram>(nameof(N.Datagram.Buflen)) == 3 * IntPtr.Size);
        Check((int)N.Status.Failure == -1);
        Check((int)N.Status.Waiting == 0);
        Check((int)N.Status.Success == 1);
        Check(N.VersionNumber == 3002000);
        Check(N.Version() == N.VersionNumber);
        Check(N.PropServerReuseaddrBoolean == "NET.server.reuseaddr");
        Check(N.PropDatagramSocketReuseaddrBoolean == "NET.datagram_socket.reuseaddr");
        Check(N.PropDatagramSocketAllowBroadcastBoolean == "NET.datagram_socket.allow_broadcast");
        Check(N.Init());
        try
        {
            Check(N.GetAddressString(0) == null);
            Check(N.GetStreamSocketAddress(0) == 0);
            Check(N.WaitUntilInputAvailable(0, 1, 0) == -1);
            Check(N.GetAddressBytes(0, out int length) == 0);
            Check(length == 0);
            N.SimulateAddressResolutionLoss(100);
            var failed = N.ResolveHostname("127.0.0.1");
            try
            {
                Check(failed != 0);
                Check(N.WaitUntilResolved(failed, 0) == N.Status.Waiting);
                Check(N.WaitUntilResolved(failed, 10000) == N.Status.Failure);
                Check(N.GetAddressStatus(failed) == N.Status.Failure);
                Check(N.GetAddressString(failed) == null);
                Check(N.CreateClient(failed, 1234, 0) == 0);
            }
            finally
            {
                N.UnrefAddress(failed);
                N.SimulateAddressResolutionLoss(0);
            }

            var local = N.GetLocalAddresses(out int count);
            try
            {
                Check(local != 0);
                Check(count >= 0);
            }
            finally
            {
                N.FreeLocalAddresses(local);
            }

            Loopback(IPAddress.Loopback);
            Loopback(IPAddress.IPv6Loopback);
        }
        finally
        {
            N.Quit();
        }
    }

    private static void Loopback(IPAddress ip)
    {
        const int timeout = 5000;
        using var reservation = new TcpListener(ip, 0);
        reservation.Start();
        var port = (ushort)((IPEndPoint)reservation.LocalEndpoint).Port;
        reservation.Stop();
        var address = N.ResolveHostname(ip.ToString());
        Check(address != 0);
        nint server = 0;
        nint client = 0;
        nint peer = 0;
        nint udp = 0;
        nint packet = 0;
        try
        {
            N.Status[] validStates = [N.Status.Waiting, N.Status.Success];
            Check(validStates.Contains(N.GetAddressStatus(address)));
            Check(N.WaitUntilResolved(address, timeout) == N.Status.Success);
            Check(IPAddress.Parse(N.GetAddressString(address)!).Equals(ip));
            var bytes = N.GetAddressBytes(address, out int size);
            // NET_GetAddressBytes returns sockaddr_in or sockaddr_in6.
            int offset = ip.AddressFamily == AddressFamily.InterNetwork ? 4 : 8;
            Check(bytes != 0);
            Check(size >= offset + ip.GetAddressBytes().Length);
            Check(new ReadOnlySpan<byte>((void*)bytes, size).Slice(offset, ip.GetAddressBytes().Length)
                .SequenceEqual(ip.GetAddressBytes()));
            var copy = N.RefAddress(address);
            N.UnrefAddress(copy);
            Check(copy == address);

            server = N.CreateServer(address, port, 0);
            Check(server != 0);
            Check(N.AcceptClient(server, out peer));
            Check(peer == 0);
            client = N.CreateClient(address, port, 0);
            Check(client != 0);
            Check(validStates.Contains(N.GetConnectionStatus(client)));
            Check(N.WaitUntilConnected(client, timeout) == N.Status.Success);
            Check(N.WaitUntilInputAvailable((nint)(&server), 1, timeout) == 1);
            Check(N.AcceptClient(server, out peer));
            Check(peer != 0);
            var remote = N.GetStreamSocketAddress(client);
            try
            {
                Check(remote != 0);
                Check(N.CompareAddresses(remote, address) == 0);
            }
            finally
            {
                N.UnrefAddress(remote);
            }

            N.SimulateStreamPacketLoss(client, 0);
            byte sent = 42;
            byte received = 0;
            Check(N.WriteToStreamSocket(client, (nint)(&sent), 1));
            Check(N.WaitUntilStreamSocketDrained(client, timeout) == 0);
            Check(N.GetStreamSocketPendingWrites(client) == 0);
            Check(N.WaitUntilInputAvailable((nint)(&peer), 1, timeout) == 1);
            Check(N.ReadFromStreamSocket(peer, (nint)(&received), 1) == 1);
            Check(received == sent);

            using var udpReservation = new UdpClient(new IPEndPoint(ip, 0));
            port = (ushort)((IPEndPoint)udpReservation.Client.LocalEndPoint!).Port;
            udpReservation.Close();
            udp = N.CreateDatagramSocket(address, port, 0);
            Check(udp != 0);
            N.SimulateDatagramPacketLoss(udp, 0);
            Check(N.ReceiveDatagram(udp, out packet));
            Check(packet == 0);
            Check(N.SendDatagram(udp, address, port, (nint)(&sent), 1));
            Check(N.WaitUntilInputAvailable((nint)(&udp), 1, timeout) == 1);
            Check(N.ReceiveDatagram(udp, out packet));
            Check(packet != 0);
            var data = *(N.Datagram*)packet;
            Check(data.Port == port);
            Check(data.Buflen == 1);
            Check(*(byte*)data.Buf == sent);
            Check(N.CompareAddresses(data.Addr, address) == 0);
        }
        finally
        {
            N.DestroyDatagram(packet);
            N.DestroyDatagramSocket(udp);
            N.DestroyStreamSocket(peer);
            N.DestroyStreamSocket(client);
            N.DestroyServer(server);
            N.UnrefAddress(address);
        }
    }
}
