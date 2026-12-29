using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL3;

/// <summary>Bindings for SDL_net 3.2.0.</summary>
public static partial class Net
{
    private const string NetLibrary = "SDL3_net";

    public const int MajorVersion = 3;
    public const int MinorVersion = 2;
    public const int MicroVersion = 0;
    public const int VersionNumber = 3002000;

    public const string PropServerReuseaddrBoolean = "NET.server.reuseaddr";
    public const string PropDatagramSocketReuseaddrBoolean = "NET.datagram_socket.reuseaddr";
    public const string PropDatagramSocketAllowBroadcastBoolean = "NET.datagram_socket.allow_broadcast";

    /// <summary>Result of an asynchronous operation.</summary>
    public enum Status
    {
        Failure = -1,
        Waiting = 0,
        Success = 1
    }

    /// <summary>Received packet. Address and payload are valid until <see cref="DestroyDatagram"/>.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Datagram
    {
        public nint Addr;
        public ushort Port;
        public nint Buf;
        public int Buflen;
    }

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_Version(void);</code>
    /// <summary>
    /// This function gets the version of the dynamically linked SDL_net library.
    /// </summary>
    /// <returns>
    /// SDL_net version.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_Version")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int Version();

    /// <code>extern SDL_DECLSPEC bool SDLCALL NET_Init(void);</code>
    /// <summary>
    /// <para>Initialize the SDL_net library.</para>
    /// <para>This must be successfully called once before (almost) any other SDL_net
    /// function can be used.</para>
    /// <para>It is safe to call this multiple times; the library will only initialize
    /// once, and won't deinitialize until <see cref="Quit"/>() has been called a matching
    /// number of times. Extra attempts to init report success.</para>
    /// </summary>
    /// <returns>
    /// <c>true</c> on success, <c>false</c> on error; call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="Quit"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_Init")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool Init();

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_Quit(void);</code>
    /// <summary>
    /// <para>Deinitialize the SDL_net library.</para>
    /// <para>This must be called when done with the library, probably at the end of your
    /// program.</para>
    /// <para>It is safe to call this multiple times; the library will only deinitialize
    /// once, when this function is called the same number of times as <see cref="Init"/> was
    /// successfully called.</para>
    /// <para>Once you have successfully deinitialized the library, it is safe to call
    /// <see cref="Init"/> to reinitialize it for further use.</para>
    /// </summary>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="Init"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_Quit")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void Quit();

    /// <code>extern SDL_DECLSPEC NET_Address * SDLCALL NET_ResolveHostname(const char *host);</code>
    /// <summary>
    /// <para>Resolve a human-readable hostname.</para>
    /// <para>SDL_net doesn't operate on human-readable hostnames (like `www.libsdl.org`
    /// but on computer-readable addresses. This function converts from one to the
    /// other. This process is known as "resolving" an address.</para>
    /// <para>You can also use this to turn IP address strings (like "159.203.69.7") into
    /// <c>NET_Address</c> objects.</para>
    /// <para>Note that resolving an address is an asynchronous operation, since the
    /// library will need to ask a server on the internet to get the information it
    /// needs, and this can take time (and possibly fail later). This function will
    /// not block. It either returns <c>null</c> (catastrophic failure) or an unresolved
    /// <c>NET_Address</c>. Until the address resolves, it can't be used.</para>
    /// <para>If you want to block until the resolution is finished, you can call
    /// <see cref="WaitUntilResolved"/>(). Otherwise, you can do a non-blocking check with
    /// <see cref="GetAddressStatus"/>().</para>
    /// <para>When you are done with the returned <c>NET_Address</c>, call <see cref="UnrefAddress"/>() to
    /// dispose of it. You need to do this even if resolution later fails
    /// asynchronously.</para>
    /// </summary>
    /// <param name="host">
    /// The hostname to resolve.
    /// </param>
    /// <returns>
    /// A new <c>NET_Address</c> on success, <c>null</c> on error; call <see cref="SDL.GetError"/>()
    /// for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WaitUntilResolved"/>
    /// <seealso cref="GetAddressStatus"/>
    /// <seealso cref="RefAddress"/>
    /// <seealso cref="UnrefAddress"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_ResolveHostname", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint ResolveHostname(string host);

    /// <code>extern SDL_DECLSPEC NET_Status SDLCALL NET_WaitUntilResolved(NET_Address *address, Sint32 timeout);</code>
    /// <summary>
    /// <para>Block until an address is resolved.</para>
    /// <para>The <c>NET_Address</c> objects returned by <see cref="ResolveHostname"/> take time to do
    /// their work, so it does so _asynchronously_ instead of making your program
    /// wait an indefinite amount of time.</para>
    /// <para>However, if you want your program to sleep until the address resolution is
    /// complete, you can call this function.</para>
    /// <para>This function takes a timeout value, represented in milliseconds, of how
    /// long to wait for resolution to complete. Specifying a timeout of -1
    /// instructs the library to wait indefinitely, and a timeout of 0 just checks
    /// the current status and returns immediately (and is functionally equivalent
    /// to calling <see cref="GetAddressStatus"/>).</para>
    /// <para>Resolution can fail after some time (DNS server took awhile to reply that
    /// the hostname isn't recognized, etc), so be sure to check the result of this
    /// function instead of assuming it worked!</para>
    /// <para>Once an address is successfully resolved, it can be used to connect to the
    /// host represented by the address.</para>
    /// <para>If you don't want your program to block, you can call <see cref="GetAddressStatus"/>
    /// from time to time until you get a non-zero result.</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> object to wait on.
    /// </param>
    /// <param name="timeout">
    /// Number of milliseconds to wait for resolution to complete.
    /// -1 to wait indefinitely, 0 to check once without waiting.
    /// </param>
    /// <returns>
    /// <see cref="Status.Success"/> if successfully resolved, <see cref="Status.Failure"/> if resolution
    /// failed, <see cref="Status.Waiting"/> if still resolving (this function timed out
    /// without resolution); if <see cref="Status.Failure"/>, call <see cref="SDL.GetError"/>() for
    /// details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread, and several
    /// threads can block on the same address simultaneously.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetAddressStatus"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_WaitUntilResolved")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Status WaitUntilResolved(nint address, int timeout);

    /// <code>extern SDL_DECLSPEC NET_Status SDLCALL NET_GetAddressStatus(NET_Address *address);</code>
    /// <summary>
    /// <para>Check if an address is resolved, without blocking.</para>
    /// <para>The <c>NET_Address</c> objects returned by <see cref="ResolveHostname"/> take time to do
    /// their work, so it does so _asynchronously_ instead of making your program
    /// wait an indefinite amount of time.</para>
    /// <para>This function allows you to check the progress of that work without
    /// blocking.</para>
    /// <para>Resolution can fail after some time (DNS server took awhile to reply that
    /// the hostname isn't recognized, etc), so be sure to check the result of this
    /// function instead of assuming it worked because it's non-zero!</para>
    /// <para>Once an address is successfully resolved, it can be used to connect to the
    /// host represented by the address.</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> to query.
    /// </param>
    /// <returns>
    /// <see cref="Status.Success"/> if successfully resolved, <see cref="Status.Failure"/> if resolution
    /// failed, <see cref="Status.Waiting"/> if still resolving (this function timed out
    /// without resolution); if <see cref="Status.Failure"/>, call <see cref="SDL.GetError"/>() for
    /// details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WaitUntilResolved"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetAddressStatus")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Status GetAddressStatus(nint address);

    [LibraryImport(NetLibrary, EntryPoint = "NET_GetAddressString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial nint GetAddressStringNative(nint address);

    /// <code>extern SDL_DECLSPEC const char * SDLCALL NET_GetAddressString(NET_Address *address);</code>
    /// <summary>
    /// <para>Get a human-readable string from a resolved address.</para>
    /// <para>This returns a string that's "human-readable", in that it's probably a
    /// string of numbers and symbols, like "159.203.69.7" or
    /// "2604:a880:800:a1::71f:3001". It won't be the original hostname (like
    /// "icculus.org"), but it's suitable for writing to a log file, etc.</para>
    /// <para>Do not free or modify the returned string; it belongs to the <c>NET_Address</c>
    /// that was queried, and is valid as long as the object lives. Either make
    /// sure the address has a reference as long as you need this or make a copy of
    /// the string.</para>
    /// <para>This will return <c>null</c> if resolution is still in progress, or if resolution
    /// failed. You can use <see cref="GetAddressStatus"/>() or <see cref="WaitUntilResolved"/>() to
    /// make sure resolution has successfully completed before calling this.</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> to query.
    /// </param>
    /// <returns>
    /// a string, or <c>null</c> on error; call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetAddressStatus"/>
    /// <seealso cref="WaitUntilResolved"/>
    public static string? GetAddressString(nint address) => Marshal.PtrToStringUTF8(GetAddressStringNative(address));

    /// <code>extern SDL_DECLSPEC const void * SDLCALL NET_GetAddressBytes(NET_Address *address, int *num_bytes);</code>
    /// <summary>
    /// <para>Get the protocol-level bytes of a network address from a resolved address.</para>
    /// <para>This data is not human-readable, is protocol-specific, and might not even
    /// be in a specific byte order.</para>
    /// <para>This is only useful for possibly hashing, to map a address to a specific
    /// player in a game, or possibly for handing to a system-level networking API
    /// (which is _not_ recommended; an app does this at their own risk).</para>
    /// <para>Do not store these bytes for future runs of the program; there is no
    /// promise the format won't change.</para>
    /// <para>On return `*numBytes` will hold the number of bytes provided with the
    /// address. Since the data is not <c>null</c>-terminated, this is the only way to
    /// determine its size; as such, this parameter must not be <c>null</c>.</para>
    /// <para>Do not free or modify the returned data; it belongs to the <c>NET_Address</c> that
    /// was queried, and is valid as long as the object lives. Either make sure the
    /// address has a reference as long as you need this or make a copy of the
    /// bytes.</para>
    /// <para>This will return <c>null</c> if resolution is still in progress, or if resolution
    /// failed. You can use <see cref="GetAddressStatus"/>() or <see cref="WaitUntilResolved"/>() to
    /// make sure resolution has successfully completed before calling this.</para>
    /// <para>A human-readable version is available in <see cref="GetAddressString"/>() and isn't
    /// any less efficient to query than the raw bytes.</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> to query.
    /// </param>
    /// <param name="numBytes">
    /// on return, will be set to the number of bytes returned.
    /// </param>
    /// <returns>
    /// a pointer to bytes, or <c>null</c> on error; call <see cref="SDL.GetError"/>() for
    /// details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetAddressString"/>
    /// <seealso cref="GetAddressStatus"/>
    /// <seealso cref="WaitUntilResolved"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetAddressBytes")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint GetAddressBytes(nint address, out int numBytes);

    /// <code>extern SDL_DECLSPEC NET_Address *SDLCALL NET_RefAddress(NET_Address *address);</code>
    /// <summary>
    /// <para>Add a reference to an <c>NET_Address</c>.</para>
    /// <para>Since several pieces of the library might share a single <c>NET_Address</c>,
    /// including a background thread that's working on resolving, these objects
    /// are referenced counted. This allows everything that's using it to declare
    /// they still want it, and drop their reference to the address when they are
    /// done with it. The object's resources are freed when the last reference is
    /// dropped.</para>
    /// <para>This function adds a reference to an <c>NET_Address</c>, increasing its reference
    /// count by one.</para>
    /// <para>The documentation will tell you when the app has to explicitly unref an
    /// address. For example, <see cref="ResolveHostname"/>() creates addresses that are
    /// already referenced, so the caller needs to unref it when done.</para>
    /// <para>Generally you only have to explicit ref an address when you have different
    /// parts of your own app that will be sharing an address. In normal usage, you
    /// only have to unref things you've created once (like you might free()
    /// something), but you are free to add extra refs if it makes sense.</para>
    /// <para>This returns the same address passed as a parameter, which makes it easy to
    /// ref and assign in one step:</para>
    /// <para>```c
    /// myAddr = <see cref="RefAddress"/>(yourAddr);
    /// ```</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> to add a reference to.
    /// </param>
    /// <returns>
    /// the same address that was passed as a parameter.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_RefAddress")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint RefAddress(nint address);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_UnrefAddress(NET_Address *address);</code>
    /// <summary>
    /// <para>Drop a reference to an <c>NET_Address</c>.</para>
    /// <para>Since several pieces of the library might share a single <c>NET_Address</c>,
    /// including a background thread that's working on resolving, these objects
    /// are referenced counted. This allows everything that's using it to declare
    /// they still want it, and drop their reference to the address when they are
    /// done with it. The object's resources are freed when the last reference is
    /// dropped.</para>
    /// <para>This function drops a reference to an <c>NET_Address</c>, decreasing its reference
    /// count by one.</para>
    /// <para>The documentation will tell you when the app has to explicitly unref an
    /// address. For example, <see cref="ResolveHostname"/>() creates addresses that are
    /// already referenced, so the caller needs to unref it when done.</para>
    /// </summary>
    /// <param name="address">
    /// The <c>NET_Address</c> to drop a reference to.
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_UnrefAddress")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UnrefAddress(nint address);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_SimulateAddressResolutionLoss(int percent_loss);</code>
    /// <summary>
    /// <para>Enable simulated address resolution failures.</para>
    /// <para>Often times, testing a networked app on your development machine--which
    /// might have a wired connection to a fast, reliable network service--won't
    /// expose bugs that happen when networks intermittently fail in the real
    /// world, when the wifi is flakey and firewalls get in the way.</para>
    /// <para>This function allows you to tell the library to pretend that some
    /// percentage of address resolutions will fail.</para>
    /// <para>The higher the percentage, the more resolutions will fail and/or take
    /// longer for resolution to complete.</para>
    /// <para>Setting this to zero (the default) will disable the simulation. Setting to
    /// 100 means _everything_ fails unconditionally. At what percent the system
    /// merely borders on unusable is left as an exercise to the app developer.</para>
    /// <para>This is intended for debugging purposes, to simulate real-world conditions
    /// that are various degrees of terrible. You probably should _not_ call this
    /// in production code, where you'll likely see real failures anyhow.</para>
    /// </summary>
    /// <param name="percentLoss">
    /// A number between 0 and 100. Higher means more failures.
    /// Zero to disable.
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_SimulateAddressResolutionLoss")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SimulateAddressResolutionLoss(int percentLoss);

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_CompareAddresses(const NET_Address *a, const NET_Address *b);</code>
    /// <summary>
    /// <para>Compare two <c>NET_Address</c> objects.</para>
    /// <para>This compares two addresses, returning a value that is useful for qsort (or
    /// <c>SDL_qsort</c>).</para>
    /// </summary>
    /// <param name="a">
    /// first address to compare.
    /// </param>
    /// <param name="b">
    /// second address to compare.
    /// </param>
    /// <returns>
    /// a value less than zero if `a` is "less than" `b`, a value greater
    /// than zero if "greater than", zero if equal.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_CompareAddresses")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int CompareAddresses(nint a, nint b);

    /// <code>extern SDL_DECLSPEC NET_Address **SDLCALL NET_GetLocalAddresses(int *num_addresses);</code>
    /// <summary>
    /// <para>Obtain a list of local addresses on the system.</para>
    /// <para>This returns addresses that you can theoretically bind a socket to, to
    /// accept connections from other machines at that address.</para>
    /// <para>You almost never need this function; first, it's hard to tell _what_ is a
    /// good address to bind to, without asking the user (who will likely find it
    /// equally hard to decide). Second, most machines will have lots of _private_
    /// addresses that are accessible on the same LAN, but not public ones that are
    /// accessible from the outside Internet.</para>
    /// <para>Usually it's better to use <see cref="CreateServer"/>() or <see cref="CreateDatagramSocket"/>()
    /// with a <c>null</c> address, to say "bind to all interfaces."</para>
    /// <para>The array of addresses returned from this is guaranteed to be
    /// <c>null</c>-terminated. You can also pass a pointer to an int, which will return
    /// the final count, not counting the <c>null</c> at the end of the array.</para>
    /// <para>Pass the returned array to <see cref="FreeLocalAddresses"/> when you are done with
    /// it. It is safe to keep any addresses you want from this array even after
    /// calling that function, as long as you called <see cref="RefAddress"/>() on them.</para>
    /// </summary>
    /// <param name="numAddresses">
    /// on exit, will be set to the number of addresses
    /// returned. Can be <c>null</c>.
    /// </param>
    /// <returns>
    /// A <c>null</c>-terminated array of <c>NET_Address</c> pointers, one for each
    /// bindable address on the system, or <c>null</c> on error; call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetLocalAddresses")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint GetLocalAddresses(out int numAddresses);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_FreeLocalAddresses(NET_Address **addresses);</code>
    /// <summary>
    /// <para>Free the results from <see cref="GetLocalAddresses"/>.</para>
    /// <para>This will unref all addresses in the array and free the array itself.</para>
    /// <para>Since addresses are reference counted, it is safe to keep any addresses you
    /// want from this array even after calling this function, as long as you
    /// called <see cref="RefAddress"/>() on them first.</para>
    /// <para>It is safe to pass a <c>null</c> in here, it will be ignored.</para>
    /// </summary>
    /// <param name="addresses">
    /// A pointer returned by <see cref="GetLocalAddresses"/>().
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_FreeLocalAddresses")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void FreeLocalAddresses(nint addresses);

    /// <code>extern SDL_DECLSPEC NET_StreamSocket * SDLCALL NET_CreateClient(NET_Address *address, Uint16 port, SDL_PropertiesID props);</code>
    /// <summary>
    /// <para>Begin connecting a socket as a client to a remote server.</para>
    /// <para>Each <c>NET_StreamSocket</c> represents a single connection between systems.
    /// Usually, a client app will have one connection to a server app on a
    /// different computer, and the server app might have many connections from
    /// different clients. Each of these connections communicate over a separate
    /// stream socket.</para>
    /// <para>Connecting is an asynchronous operation; this function does not block, and
    /// will return before the connection is complete. One has to then use
    /// <see cref="WaitUntilConnected"/>() or <see cref="GetConnectionStatus"/>() to see when the
    /// operation has completed, and if it was successful.</para>
    /// <para>Once connected, you can read and write data to the returned socket. Stream
    /// sockets are a mode of _reliable_ transmission, which means data will be
    /// received as a stream of bytes in the order you sent it. If there are
    /// problems in transmission, the system will deal with protocol negotiation
    /// and retransmission as necessary, transparent to your app, but this means
    /// until data is available in the order sent, the remote side will not get any
    /// new data. This is the tradeoff vs datagram sockets, where data can arrive
    /// in any order, or not arrive at all, without waiting, but the sender will
    /// not know.</para>
    /// <para>Stream sockets don't employ any protocol (above the TCP level), so they can
    /// connect to servers that aren't using SDL_net, but if you want to speak any
    /// protocol beyond an abritrary stream of bytes, such as HTTP, you'll have to
    /// implement that yourself on top of the stream socket.</para>
    /// <para>This function will fail if `address` is not finished resolving.</para>
    /// <para>When you are done with this connection (whether it failed to connect or
    /// not), you must dispose of it with <see cref="DestroyStreamSocket"/>().</para>
    /// <para>Unlike BSD sockets or WinSock, you specify the port as a normal integer;
    /// you do not have to byteswap it into "network order," as the library will
    /// handle that for you.</para>
    /// <para>There are currently no extra properties for creating a client, so `props`
    /// should be zero. A future revision of SDL_net may add additional (optional)
    /// properties.</para>
    /// </summary>
    /// <param name="address">
    /// the address of the remote server to connect to.
    /// </param>
    /// <param name="port">
    /// the port on the remote server to connect to.
    /// </param>
    /// <param name="props">
    /// properties of the new client. Specify zero for defaults.
    /// </param>
    /// <returns>
    /// a new <c>NET_StreamSocket</c>, pending connection, or <c>null</c> on error; call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WaitUntilConnected"/>
    /// <seealso cref="GetConnectionStatus"/>
    /// <seealso cref="DestroyStreamSocket"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_CreateClient")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint CreateClient(nint address, ushort port, uint props);

    /// <code>extern SDL_DECLSPEC NET_Status SDLCALL NET_WaitUntilConnected(NET_StreamSocket *sock, Sint32 timeout);</code>
    /// <summary>
    /// <para>Block until a stream socket has connected to a server.</para>
    /// <para>The <c>NET_StreamSocket</c> objects returned by <see cref="CreateClient"/> take time to do
    /// their work, so it does so _asynchronously_ instead of making your program
    /// wait an indefinite amount of time.</para>
    /// <para>However, if you want your program to sleep until the connection is
    /// complete, you can call this function.</para>
    /// <para>This function takes a timeout value, represented in milliseconds, of how
    /// long to wait for resolution to complete. Specifying a timeout of -1
    /// instructs the library to wait indefinitely, and a timeout of 0 just checks
    /// the current status and returns immediately (and is functionally equivalent
    /// to calling <see cref="GetConnectionStatus"/>).</para>
    /// <para>Connections can fail after some time (server took awhile to respond at all,
    /// and then refused the connection outright), so be sure to check the result
    /// of this function instead of assuming it worked!</para>
    /// <para>Once a connection is successfully made, the socket may read data from, or
    /// write data to, the connected server.</para>
    /// <para>If you don't want your program to block, you can call
    /// <see cref="GetConnectionStatus"/>() from time to time until you get a non-zero
    /// result.</para>
    /// </summary>
    /// <param name="sock">
    /// The <c>NET_StreamSocket</c> object to wait on.
    /// </param>
    /// <param name="timeout">
    /// Number of milliseconds to wait for resolution to complete.
    /// -1 to wait indefinitely, 0 to check once without waiting.
    /// </param>
    /// <returns>
    /// <see cref="Status.Success"/> if successfully connected, <see cref="Status.Failure"/> if connection
    /// failed, <see cref="Status.Waiting"/> if still connecting (this function timed out
    /// without resolution); if <see cref="Status.Failure"/>, call <see cref="SDL.GetError"/>() for
    /// details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// socket at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetConnectionStatus"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_WaitUntilConnected")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Status WaitUntilConnected(nint sock, int timeout);

    /// <code>extern SDL_DECLSPEC NET_Server * SDLCALL NET_CreateServer(NET_Address *addr, Uint16 port, SDL_PropertiesID props);</code>
    /// <summary>
    /// <para>Create a server, which listens for connections to accept.</para>
    /// <para>An app that initiates connection to a remote computer is called a "client,"
    /// and the thing the client connects to is called a "server."</para>
    /// <para>Servers listen for and accept connections from clients, which spawns a new
    /// stream socket on the server's end, which it can then send/receive data on.</para>
    /// <para>Use this function to create a server that will accept connections from
    /// other systems.</para>
    /// <para>This function does not block, and is not asynchronous, as the system can
    /// decide immediately if it can create a server or not. If this returns
    /// success, you can immediately start accepting connections.</para>
    /// <para>You can specify an address to listen for connections on; this address must
    /// be local to the system, and probably one returned by
    /// <see cref="GetLocalAddresses"/>(), but almost always you just want to specify <c>null</c>
    /// here, to listen on any address available to the app.</para>
    /// <para>After creating a server, you get stream sockets to talk to incoming client
    /// connections by calling <see cref="AcceptClient"/>().</para>
    /// <para>Stream sockets don't employ any protocol (above the TCP level), so they can
    /// accept connections from clients that aren't using SDL_net, but if you want
    /// to speak any protocol beyond an abritrary stream of bytes, such as HTTP,
    /// you'll have to implement that yourself on top of the stream socket.</para>
    /// <para>Unlike BSD sockets or WinSock, you specify the port as a normal integer;
    /// you do not have to byteswap it into "network order," as the library will
    /// handle that for you.</para>
    /// <para>The caller may supply properties to customize behavior. This is optional,
    /// and a value of zero for `props` will request defaults for all properties.</para>
    /// <para>These are the supported properties:</para>
    /// <para>- `<see cref="PropServerReuseaddrBoolean"/>`: <c>true</c> if the server should be created
    /// even if a previous server has recently used this address. For various
    /// reasons, networks prefer that there be some delay between apps reusing
    /// the same address, but this can be problematic when iterating quickly, for
    /// software development purposes or just restarting a crashed service. This
    /// property defaults to <c>true</c> (although it should be noted that, at the
    /// operating system level, this defaults to <c>false</c>!). If this property is
    /// <c>false</c> and the OS feels that not enough time has elapsed, server creation
    /// will fail and this function will report an error.</para>
    /// </summary>
    /// <param name="addr">
    /// the _local_ address to listen for connections on, or <c>null</c>.
    /// </param>
    /// <param name="port">
    /// the port on the local address to listen for connections on.
    /// </param>
    /// <param name="props">
    /// properties of the new server. Specify zero for defaults.
    /// </param>
    /// <returns>
    /// a new <c>NET_Server</c>, or <c>null</c> on error; call <see cref="SDL.GetError"/>() for
    /// details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetLocalAddresses"/>
    /// <seealso cref="AcceptClient"/>
    /// <seealso cref="DestroyServer"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_CreateServer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint CreateServer(nint addr, ushort port, uint props);

    /// <code>extern SDL_DECLSPEC bool SDLCALL NET_AcceptClient(NET_Server *server, NET_StreamSocket **client_stream);</code>
    /// <summary>
    /// <para>Create a stream socket for the next pending client connection.</para>
    /// <para>When a client connects to a server, their connection will be pending until
    /// the server _accepts_ the connection. Once accepted, the server will be
    /// given a stream socket to communicate with the client, and they can send
    /// data to, and receive data from, each other.</para>
    /// <para>Unlike <see cref="CreateClient"/>, stream sockets returned from this function are
    /// already connected and do not have to wait for the connection to complete,
    /// as server acceptance is the final step of connecting.</para>
    /// <para>This function does not block. If there are no new connections pending, this
    /// function will return <c>true</c> (for success, but `*clientStream` will be set to
    /// <c>null</c>. This is not an error and a common condition the app should expect. In
    /// fact, this function should be called in a loop until this condition occurs,
    /// so all pending connections are accepted in a single batch.</para>
    /// <para>If you want the server to sleep until there's a new connection, you can use
    /// <see cref="WaitUntilInputAvailable"/>().</para>
    /// <para>When done with the newly-accepted client, you can disconnect and dispose of
    /// the stream socket by calling <see cref="DestroyStreamSocket"/>().</para>
    /// </summary>
    /// <param name="server">
    /// the server object to check for pending connections.
    /// </param>
    /// <param name="clientStream">
    /// Will be set to a new stream socket if a connection was
    /// pending, <c>null</c> otherwise.
    /// </param>
    /// <returns>
    /// <c>true</c> on success (even if no new connections were pending), <c>false</c>
    /// on error; call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same server from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// servers at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WaitUntilInputAvailable"/>
    /// <seealso cref="DestroyStreamSocket"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_AcceptClient")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool AcceptClient(nint server, out nint clientStream);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_DestroyServer(NET_Server *server);</code>
    /// <summary>
    /// <para>Dispose of a previously-created server.</para>
    /// <para>This will immediately disconnect any pending client connections that had
    /// not yet been accepted, but will not disconnect any existing accepted
    /// connections (which can still be used and must be destroyed separately).
    /// Further attempts to make new connections to this server will fail on the
    /// client side.</para>
    /// </summary>
    /// <param name="server">
    /// server to destroy.
    /// </param>
    /// <threadsafety>
    /// You should not operate on the same server from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// servers at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="CreateServer"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_DestroyServer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyServer(nint server);

    /// <code>extern SDL_DECLSPEC NET_Address * SDLCALL NET_GetStreamSocketAddress(NET_StreamSocket *sock);</code>
    /// <summary>
    /// <para>Get the remote address of a stream socket.</para>
    /// <para>This reports the address of the remote side of a stream socket, which might
    /// still be pending connnection.</para>
    /// <para>This adds a reference to the address; the caller _must_ call
    /// <see cref="UnrefAddress"/>() when done with it.</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to query.
    /// </param>
    /// <returns>
    /// the socket's remote address, or <c>null</c> on error; call <see cref="SDL.GetError"/>()
    /// for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetStreamSocketAddress")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint GetStreamSocketAddress(nint sock);

    /// <code>extern SDL_DECLSPEC NET_Status SDLCALL NET_GetConnectionStatus(NET_StreamSocket *sock);</code>
    /// <summary>
    /// <para>Check if a stream socket is connected, without blocking.</para>
    /// <para>The <c>NET_StreamSocket</c> objects returned by <see cref="CreateClient"/> take time to do
    /// negotiate a connection to a server, so it does so _asynchronously_ instead
    /// of making your program wait an indefinite amount of time.</para>
    /// <para>This function allows you to check the progress of that work without
    /// blocking.</para>
    /// <para>Connection can fail after some time (server took a while to respond, and
    /// then rejected the connection), so be sure to check the result of this
    /// function instead of assuming it worked because it's non-zero!</para>
    /// <para>Once a connection is successfully made, the stream socket can be used to
    /// send and receive data with the server.</para>
    /// <para>Note that if the connection succeeds, but later the connection is dropped,
    /// this will still report the connection as successful, as it only deals with
    /// the initial asynchronous work of getting connected; you'll know the
    /// connection dropped later when your reads and writes report failures.</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to query.
    /// </param>
    /// <returns>
    /// <see cref="Status.Success"/> if successfully connected, <see cref="Status.Failure"/> if connection
    /// failed, <see cref="Status.Waiting"/> if still connecting; if <see cref="Status.Failure"/>, call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WaitUntilConnected"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetConnectionStatus")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Status GetConnectionStatus(nint sock);

    /// <code>extern SDL_DECLSPEC bool SDLCALL NET_WriteToStreamSocket(NET_StreamSocket *sock, const void *buf, int buflen);</code>
    /// <summary>
    /// <para>Send bytes over a stream socket to a remote system.</para>
    /// <para>Stream sockets are _reliable_, which means data sent over them will arrive
    /// in the order it was transmitted, and the system will retransmit data as
    /// necessary to ensure its delivery. Which is to say, short of catastrophic
    /// failure, data will arrive, possibly with severe delays. Also, "catastrophic
    /// failure" isn't an uncommon event.</para>
    /// <para>(This is opposed to Datagram sockets, which send chunks of data that might
    /// arrive in any order, or not arrive at all, but you never wait for missing
    /// chunks to show up.)</para>
    /// <para>Stream sockets are _bidirectional_; you can read and write from the same
    /// stream, and the other end of the connection can, too.</para>
    /// <para>This call never blocks; if it can't send the data immediately, the library
    /// will queue it for later transmission. You can use
    /// <see cref="GetStreamSocketPendingWrites"/>() to see how much is still queued for
    /// later transmission, or <see cref="WaitUntilStreamSocketDrained"/>() to block until
    /// all pending data has been sent.</para>
    /// <para>If the connection has failed (remote side dropped us, or one of a million
    /// other networking failures occurred), this function will report failure by
    /// returning <c>false</c>. Stream sockets only report failure for unrecoverable
    /// conditions; once a stream socket fails, you should assume it is no longer
    /// usable and should destroy it with <see cref="DestroyStreamSocket"/>().</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to send data through.
    /// </param>
    /// <param name="buf">
    /// a pointer to the data to send.
    /// </param>
    /// <param name="buflen">
    /// the size of the data to send, in bytes.
    /// </param>
    /// <returns>
    /// <c>true</c> if data sent or queued for transmission, <c>false</c> on failure;
    /// call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetStreamSocketPendingWrites"/>
    /// <seealso cref="WaitUntilStreamSocketDrained"/>
    /// <seealso cref="ReadFromStreamSocket"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_WriteToStreamSocket")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteToStreamSocket(nint sock, nint buf, int buflen);

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_GetStreamSocketPendingWrites(NET_StreamSocket *sock);</code>
    /// <summary>
    /// <para>Query bytes still pending transmission on a stream socket.</para>
    /// <para>If <see cref="WriteToStreamSocket"/>() couldn't send all its data immediately, it
    /// will queue it to be sent later. This function lets the app see how much of
    /// that queue is still pending to be sent.</para>
    /// <para>The library will try to send more queued data before reporting what's left,
    /// but it will not block to do so.</para>
    /// <para>If the connection has failed (remote side dropped us, or one of a million
    /// other networking failures occurred), this function will report failure by
    /// returning -1. Stream sockets only report failure for unrecoverable
    /// conditions; once a stream socket fails, you should assume it is no longer
    /// usable and should destroy it with <see cref="DestroyStreamSocket"/>().</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to query.
    /// </param>
    /// <returns>
    /// number of bytes still pending transmission, -1 on failure; call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WriteToStreamSocket"/>
    /// <seealso cref="WaitUntilStreamSocketDrained"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_GetStreamSocketPendingWrites")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int GetStreamSocketPendingWrites(nint sock);

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_WaitUntilStreamSocketDrained(NET_StreamSocket *sock, Sint32 timeout);</code>
    /// <summary>
    /// <para>Block until all of a stream socket's pending data is sent.</para>
    /// <para>If <see cref="WriteToStreamSocket"/>() couldn't send all its data immediately, it
    /// will queue it to be sent later. This function lets the app sleep until all
    /// the data is transmitted.</para>
    /// <para>This function takes a timeout value, represented in milliseconds, of how
    /// long to wait for transmission to complete. Specifying a timeout of -1
    /// instructs the library to wait indefinitely, and a timeout of 0 just checks
    /// the current status and returns immediately (and is functionally equivalent
    /// to calling <see cref="GetStreamSocketPendingWrites"/>).</para>
    /// <para>If you don't want your program to block, you can call
    /// <see cref="GetStreamSocketPendingWrites"/> from time to time until you get a result
    /// &lt;= 0.</para>
    /// <para>If the connection has failed (remote side dropped us, or one of a million
    /// other networking failures occurred), this function will report failure by
    /// returning -1. Stream sockets only report failure for unrecoverable
    /// conditions; once a stream socket fails, you should assume it is no longer
    /// usable and should destroy it with <see cref="DestroyStreamSocket"/>().</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to wait on.
    /// </param>
    /// <param name="timeout">
    /// Number of milliseconds to wait for draining to complete. -1
    /// to wait indefinitely, 0 to check once without waiting.
    /// </param>
    /// <returns>
    /// number of bytes still pending transmission, -1 on failure; call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WriteToStreamSocket"/>
    /// <seealso cref="GetStreamSocketPendingWrites"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_WaitUntilStreamSocketDrained")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int WaitUntilStreamSocketDrained(nint sock, int timeout);

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_ReadFromStreamSocket(NET_StreamSocket *sock, void *buf, int buflen);</code>
    /// <summary>
    /// <para>Receive bytes that a remote system sent to a stream socket.</para>
    /// <para>Stream sockets are _reliable_, which means data sent over them will arrive
    /// in the order it was transmitted, and the system will retransmit data as
    /// necessary to ensure its delivery. Which is to say, short of catastrophic
    /// failure, data will arrive, possibly with severe delays. Also, "catastrophic
    /// failure" isn't an uncommon event.</para>
    /// <para>(This is opposed to Datagram sockets, which send chunks of data that might
    /// arrive in any order, or not arrive at all, but you never wait for missing
    /// chunks to show up.)</para>
    /// <para>Stream sockets are _bidirectional_; you can read and write from the same
    /// stream, and the other end of the connection can, too.</para>
    /// <para>This function returns data that has arrived for the stream socket that
    /// hasn't been read yet. Data is provided in the order it was sent on the
    /// remote side. This function may return less data than requested, depending
    /// on what is available at the time, and also the app isn't required to read
    /// all available data at once.</para>
    /// <para>This call never blocks; if no new data is available at the time of the
    /// call, it returns 0 immediately. The caller can try again later.</para>
    /// <para>If the connection has failed (remote side dropped us, or one of a million
    /// other networking failures occurred), this function will report failure by
    /// returning -1. Stream sockets only report failure for unrecoverable
    /// conditions; once a stream socket fails, you should assume it is no longer
    /// usable and should destroy it with <see cref="DestroyStreamSocket"/>().</para>
    /// </summary>
    /// <param name="sock">
    /// the stream socket to receive data from.
    /// </param>
    /// <param name="buf">
    /// a pointer to a buffer where received data will be collected.
    /// </param>
    /// <param name="buflen">
    /// the size of the buffer pointed to by `buf`, in bytes. This is
    /// the maximum that will be read from the stream socket.
    /// </param>
    /// <returns>
    /// number of bytes read from the stream socket (which can be less
    /// than `buflen` or zero if none available), -1 on failure; call
    /// <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="WriteToStreamSocket"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_ReadFromStreamSocket")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int ReadFromStreamSocket(nint sock, nint buf, int buflen);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_SimulateStreamPacketLoss(NET_StreamSocket *sock, int percent_loss);</code>
    /// <summary>
    /// <para>Enable simulated stream socket failures.</para>
    /// <para>Often times, testing a networked app on your development machine--which
    /// might have a wired connection to a fast, reliable network service--won't
    /// expose bugs that happen when networks intermittently fail in the real
    /// world, when the wifi is flakey and firewalls get in the way.</para>
    /// <para>This function allows you to tell the library to pretend that some
    /// percentage of stream socket data transmission will fail.</para>
    /// <para>Since stream sockets are reliable, failure in this case pretends that
    /// packets are getting lost on the network, making the stream retransmit to
    /// deal with it. To simulate this, the library will introduce some amount of
    /// delay before it sends or receives data on the socket. The higher the
    /// percentage, the more delay is introduced for bytes to make their way to
    /// their final destination. The library may also decide to drop connections at
    /// random, to simulate disasterous network conditions.</para>
    /// <para>Setting this to zero (the default) will disable the simulation. Setting to
    /// 100 means _everything_ fails unconditionally and no further data will get
    /// through (and perhaps your sockets eventually fail). At what percent the
    /// system merely borders on unusable is left as an exercise to the app
    /// developer.</para>
    /// <para>This is intended for debugging purposes, to simulate real-world conditions
    /// that are various degrees of terrible. You probably should _not_ call this
    /// in production code, where you'll likely see real failures anyhow.</para>
    /// </summary>
    /// <param name="sock">
    /// The socket to set a failure rate on.
    /// </param>
    /// <param name="percentLoss">
    /// A number between 0 and 100. Higher means more failures.
    /// Zero to disable.
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_SimulateStreamPacketLoss")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SimulateStreamPacketLoss(nint sock, int percentLoss);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_DestroyStreamSocket(NET_StreamSocket *sock);</code>
    /// <summary>
    /// <para>Dispose of a previously-created stream socket.</para>
    /// <para>This will immediately disconnect the other side of the connection, if
    /// necessary. Further attempts to read or write the socket on the remote end
    /// will fail.</para>
    /// <para>This will _abandon_ any data queued for sending that hasn't made it to the
    /// socket. If you need this data to arrive, you should wait for it to transmit
    /// before destroying the socket with <see cref="GetStreamSocketPendingWrites"/>() or
    /// <see cref="WaitUntilStreamSocketDrained"/>(). Any data that has arrived from the
    /// remote end of the connection that hasn't been read yet is lost.</para>
    /// </summary>
    /// <param name="sock">
    /// stream socket to destroy.
    /// </param>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="CreateClient"/>
    /// <seealso cref="AcceptClient"/>
    /// <seealso cref="GetStreamSocketPendingWrites"/>
    /// <seealso cref="WaitUntilStreamSocketDrained"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_DestroyStreamSocket")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyStreamSocket(nint sock);

    /// <code>extern SDL_DECLSPEC NET_DatagramSocket * SDLCALL NET_CreateDatagramSocket(NET_Address *addr, Uint16 port, SDL_PropertiesID props);</code>
    /// <summary>
    /// <para>Create and bind a new datagram socket.</para>
    /// <para>Datagram sockets follow different rules than stream sockets. They are not a
    /// reliable stream of bytes but rather packets, they are not limited to
    /// talking to a single other remote system, they do not maintain a single
    /// "connection" that can be dropped, and they are more nimble about network
    /// failures at the expense of being more complex to use. What makes sense for
    /// your app depends entirely on what your app is trying to accomplish.</para>
    /// <para>Generally the idea of a datagram socket is that you send data one chunk
    /// ("packet") at a time to any address you want, and it arrives whenever it
    /// gets there, even if later packets get there first, and maybe it doesn't get
    /// there at all, and you don't know when anything of this happens by default.</para>
    /// <para>This function creates a new datagram socket.</para>
    /// <para>This function does not block, and is not asynchronous, as the system can
    /// decide immediately if it can create a socket or not. If this returns
    /// success, you can immediately start talking to the network.</para>
    /// <para>You can specify an address to listen for connections on; this address must
    /// be local to the system, and probably one returned by
    /// <see cref="GetLocalAddresses"/>(), but almost always you just want to specify <c>null</c>
    /// here, to listen on any address available to the app.</para>
    /// <para>If you need to bind to a specific port (like a server), you should specify
    /// it in the `port` argument; datagram servers should do this, so they can be
    /// reached at a well-known port. If you only plan to initiate communications
    /// (like a client), you should specify 0 and let the system pick an unused
    /// port. Only one process can bind to a specific port at a time, so if you
    /// aren't acting as a server, you should choose 0. Datagram sockets can send
    /// individual packets to any port, so this just declares where data will
    /// arrive for your socket.</para>
    /// <para>Datagram sockets don't employ any protocol (above the UDP level), so they
    /// can talk to apps that aren't using SDL_net, but if you want to speak any
    /// protocol beyond arbitrary packets of bytes, such as WebRTC, you'll have to
    /// implement that yourself on top of the stream socket.</para>
    /// <para>Unlike BSD sockets or WinSock, you specify the port as a normal integer;
    /// you do not have to byteswap it into "network order," as the library will
    /// handle that for you.</para>
    /// <para>The caller may supply properties to customize behavior. This is optional,
    /// and a value of zero for `props` will request defaults for all properties.</para>
    /// <para>These are the supported properties:</para>
    /// <para>- `<see cref="PropDatagramSocketReuseaddrBoolean"/>`: <c>true</c> if the socket should
    /// be created even if a previous socket has recently used this address. For
    /// various reasons, networks prefer that there be some delay between apps
    /// reusing the same address, but this can be problematic when iterating
    /// quickly, for software development purposes or just restarting a crashed
    /// service. This property defaults to <c>true</c> (although it should be noted
    /// that, at the operating system level, this defaults to <c>false</c>!). If this
    /// property is <c>false</c> and the OS feels that not enough time has elapsed,
    /// socket creation will fail and this function will report an error.
    /// - `<see cref="PropDatagramSocketAllowBroadcastBoolean"/>`: <c>true</c> if the socket
    /// should allow broadcasting. At the lower level, this will set
    /// `SO_BROADCAST` for IPv4 sockets, to allow sending to the subnet's
    /// broadcast address at the OS level. For IPv6, it'll join the all-nodes
    /// link-local multicast group, ff02::1, allowing sending and receiving
    /// there, more or less simulating the usual IPv4 broadcast semantics. Other
    /// protocols take similar approaches. If you do not intend to send or
    /// receive broadcast packets on this socket, set this property to <c>false</c>, or
    /// omit it, as it defaults to <c>false</c>. Note: IPv4 will still be able to
    /// receive broadcast packets without this option, but IPv6 will not. Also
    /// see notes about sending to a broadcast address in <see cref="SendDatagram"/>().</para>
    /// </summary>
    /// <param name="addr">
    /// the local address to listen for connections on, or <c>null</c> to
    /// listen on all available local addresses.
    /// </param>
    /// <param name="port">
    /// the port on the local address to listen for connections on, or
    /// zero for the system to decide.
    /// </param>
    /// <param name="props">
    /// properties of the new socket. Specify zero for defaults.
    /// </param>
    /// <returns>
    /// a new <c>NET_DatagramSocket</c>, or <c>null</c> on error; call <see cref="SDL.GetError"/>()
    /// for details.
    /// </returns>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="GetLocalAddresses"/>
    /// <seealso cref="DestroyDatagramSocket"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_CreateDatagramSocket")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint CreateDatagramSocket(nint addr, ushort port, uint props);

    /// <code>extern SDL_DECLSPEC bool SDLCALL NET_SendDatagram(NET_DatagramSocket *sock, NET_Address *address, Uint16 port, const void *buf, int buflen);</code>
    /// <summary>
    /// <para>Send a new packet over a datagram socket to a remote system.</para>
    /// <para>Datagram sockets send packets of data. They either arrive as complete
    /// packets or they don't arrive at all, as opposed to stream sockets, where
    /// individual bytes might trickle in as they attempt to reliably deliver a
    /// stream of data.</para>
    /// <para>Datagram packets might arrive in a different order than you sent them, or
    /// they may just be lost while travelling across the network. You have to plan
    /// for this. As an added confusion, since SDL_net might send the same packet
    /// on multiple interfaces, you might get duplicate packets, possibly from
    /// different network addresses. You have to plan for this, too.</para>
    /// <para>You can send to any address and port on the network, but there has to be a
    /// datagram socket waiting for the data on the other side for the packet not
    /// to be lost.</para>
    /// <para>General wisdom is that you shouldn't send a packet larger than 1500 bytes
    /// over the Internet, as bad routers might fragment or lose larger ones, but
    /// this limit is not hardcoded into SDL_net and in good conditions you might
    /// be able to send significantly more.</para>
    /// <para>This call never blocks; if it can't send the data immediately, the library
    /// will queue it for later transmission. There is no query to see what is
    /// still queued, as datagram transmission is unreliable, so you should never
    /// assume anything about queued data.</para>
    /// <para>If there's a fatal error, this function will return <c>false</c>. Datagram sockets
    /// generally won't report failures, because there is no state like a
    /// "connection" to fail at this level, but may report failure for
    /// unrecoverable system-level conditions; once a datagram socket fails, you
    /// should assume it is no longer usable and should destroy it with
    /// <see cref="DestroyDatagramSocket"/>().</para>
    /// <para>Sending to a <c>null</c> address is treated as a request to broadcast a packet.
    /// Note that this will report failure immediately if the socket was not
    /// created with broadcast permission. Broadcast packets are (more or less)
    /// sent to every machine on the LAN, unconditionally.</para>
    /// <para>**WARNING**: It is possible to build a game where everyone is playing on
    /// the same LAN, and every player is simply broadcasting packets. This is
    /// absolutely the wrong thing to do, however. Broadcast packets go to every
    /// device on the LAN, whether they want them or not. The game DOOM, in its
    /// heyday, was capable of
    /// [bringing entire networks to their knees](https://doomwiki.org/wiki/Doom_in_workplaces)
    /// , as many players on the same network would all be broadcasting
    /// relentlessly.</para>
    /// <para>In practice, broadcasting sparingly can be useful for certain
    /// functionality: a LAN-only client broadcasting a few packets to ask for
    /// available servers, and running servers replying directly to that client
    /// without broadcasting at all, is reasonable and safe. Once clients and
    /// servers have found each other, they can communicate directly without any
    /// broadcasting at all. For peer-to-peer games, once connection is
    /// established, it's better to either send unique packets to each known
    /// player, or use a multicasting (which works like broadcast, but only routes
    /// packets to devices that are explicitly listening for it).</para>
    /// <para>With IPv6, which doesn't support broadcasts, broadcasting is faked with
    /// multicast to the all-nodes link-local multicast group, ff02::1, either on a
    /// specific interface or letting the OS choose the default. Other protocols
    /// might fake broadcast operations in similar ways in the future.</para>
    /// </summary>
    /// <param name="sock">
    /// the datagram socket to send data through.
    /// </param>
    /// <param name="address">
    /// the <c>NET_Address</c> object address. May be <c>null</c> to broadcast.
    /// </param>
    /// <param name="port">
    /// the address port.
    /// </param>
    /// <param name="buf">
    /// a pointer to the data to send as a single packet.
    /// </param>
    /// <param name="buflen">
    /// the size of the data to send, in bytes.
    /// </param>
    /// <returns>
    /// <c>true</c> if data sent or queued for transmission, <c>false</c> on failure;
    /// call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="ReceiveDatagram"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_SendDatagram")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SendDatagram(nint sock, nint address, ushort port, nint buf, int buflen);

    /// <code>extern SDL_DECLSPEC bool SDLCALL NET_ReceiveDatagram(NET_DatagramSocket *sock, NET_Datagram **dgram);</code>
    /// <summary>
    /// <para>Receive a new packet that a remote system sent to a datagram socket.</para>
    /// <para>Datagram sockets send packets of data. They either arrive as complete
    /// packets or they don't arrive at all, so you'll never receive half a packet.</para>
    /// <para>This call never blocks; if no new data is available at the time of the
    /// call, it returns <c>true</c> immediately. The caller can try again later.</para>
    /// <para>On a successful call to this function, it returns <c>true</c>, even if no new
    /// packets are available, so you should check for a successful return and a
    /// non-<c>null</c> value in `*dgram` to decide if a new packet is available.</para>
    /// <para>You must pass received packets to <see cref="DestroyDatagram"/> when you are done
    /// with them. If you want to save the sender's address past this time, it is
    /// safe to call <see cref="RefAddress"/>() on the address and hold onto the pointer, so
    /// long as you call <see cref="UnrefAddress"/>() on it when you are done with it.</para>
    /// <para>Since datagrams can arrive from any address or port on the network without
    /// prior warning, this information is available in the <see cref="Datagram"/> object
    /// that is provided by this function, and this is the only way to know who to
    /// reply to. Even if you aren't acting as a "server," packets can still arrive
    /// at your socket if someone sends one.</para>
    /// <para>If there's a fatal error, this function will return <c>false</c>. Datagram sockets
    /// generally won't report failures, because there is no state like a
    /// "connection" to fail at this level, but may report failure for
    /// unrecoverable system-level conditions; once a datagram socket fails, you
    /// should assume it is no longer usable and should destroy it with
    /// <see cref="DestroyDatagramSocket"/>().</para>
    /// </summary>
    /// <param name="sock">
    /// the datagram socket to send data through.
    /// </param>
    /// <param name="dgram">
    /// a pointer to the datagram packet pointer.
    /// </param>
    /// <returns>
    /// <c>true</c> if data sent or queued for transmission, <c>false</c> on failure;
    /// call <see cref="SDL.GetError"/>() for details.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="SendDatagram"/>
    /// <seealso cref="DestroyDatagram"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_ReceiveDatagram")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReceiveDatagram(nint sock, out nint dgram);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_DestroyDatagram(NET_Datagram *dgram);</code>
    /// <summary>
    /// <para>Dispose of a datagram packet previously received.</para>
    /// <para>You must pass packets received through <see cref="ReceiveDatagram"/> to this function
    /// when you are done with them. This will free resources used by this packet
    /// and unref its <c>NET_Address</c>.</para>
    /// <para>If you want to save the sender's address from the packet past this time, it
    /// is safe to call <see cref="RefAddress"/>() on the address and hold onto its pointer,
    /// so long as you call <see cref="UnrefAddress"/>() on it when you are done with it.</para>
    /// <para>Once you call this function, the datagram pointer becomes invalid and
    /// should not be used again by the app.</para>
    /// </summary>
    /// <param name="dgram">
    /// the datagram packet to destroy.
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_DestroyDatagram")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyDatagram(nint dgram);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_SimulateDatagramPacketLoss(NET_DatagramSocket *sock, int percent_loss);</code>
    /// <summary>
    /// <para>Enable simulated datagram socket failures.</para>
    /// <para>Often times, testing a networked app on your development machine--which
    /// might have a wired connection to a fast, reliable network service--won't
    /// expose bugs that happen when networks intermittently fail in the real
    /// world, when the wifi is flakey and firewalls get in the way.</para>
    /// <para>This function allows you to tell the library to pretend that some
    /// percentage of datagram socket data transmission will fail.</para>
    /// <para>The library will randomly lose packets (both incoming and outgoing) at an
    /// average matching `percentLoss`. Setting this to zero (the default) will
    /// disable the simulation. Setting to 100 means _everything_ fails
    /// unconditionally and no further data will get through. At what percent the
    /// system merely borders on unusable is left as an exercise to the app
    /// developer.</para>
    /// <para>This is intended for debugging purposes, to simulate real-world conditions
    /// that are various degrees of terrible. You probably should _not_ call this
    /// in production code, where you'll likely see real failures anyhow.</para>
    /// </summary>
    /// <param name="sock">
    /// The socket to set a failure rate on.
    /// </param>
    /// <param name="percentLoss">
    /// A number between 0 and 100. Higher means more failures.
    /// Zero to disable.
    /// </param>
    /// <threadsafety>
    /// It is safe to call this function from any thread.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    [LibraryImport(NetLibrary, EntryPoint = "NET_SimulateDatagramPacketLoss")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SimulateDatagramPacketLoss(nint sock, int percentLoss);

    /// <code>extern SDL_DECLSPEC void SDLCALL NET_DestroyDatagramSocket(NET_DatagramSocket *sock);</code>
    /// <summary>
    /// <para>Dispose of a previously-created datagram socket.</para>
    /// <para>This will _abandon_ any data queued for sending that hasn't made it to the
    /// socket. If you need this data to arrive, you should wait for confirmation
    /// from the remote computer in some form that you devise yourself. Queued data
    /// is not guaranteed to arrive even if the library made efforts to transmit it
    /// here.</para>
    /// <para>Any data that has arrived from the remote end of the connection that hasn't
    /// been read yet is lost.</para>
    /// </summary>
    /// <param name="sock">
    /// datagram socket to destroy.
    /// </param>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="CreateDatagramSocket"/>
    /// <seealso cref="SendDatagram"/>
    /// <seealso cref="ReceiveDatagram"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_DestroyDatagramSocket")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyDatagramSocket(nint sock);

    /// <code>extern SDL_DECLSPEC int SDLCALL NET_WaitUntilInputAvailable(void **vsockets, int numsockets, Sint32 timeout);</code>
    /// <summary>
    /// <para>Block on multiple sockets until at least one has data available.</para>
    /// <para>This is a complex function that most apps won't need, but it could be used
    /// to implement a more efficient server or i/o thread in some cases.</para>
    /// <para>This allows you to give it a list of objects and wait for new input to
    /// become available on any of them. The calling thread is put to sleep until
    /// such a time.</para>
    /// <para>The following things can be specified in the `vsockets` array, cast to
    /// `void *`:</para>
    /// <para>- <c>NET_Server</c> (reports new input when a connection is ready to be accepted
    /// with <see cref="AcceptClient"/>())
    /// - <c>NET_StreamSocket</c> (reports new input when the remote end has sent more
    /// bytes of data to be read with <see cref="ReadFromStreamSocket"/>, or if the socket
    /// finished making its initial connection).
    /// - <c>NET_DatagramSocket</c> (reports new input when a new packet arrives that can
    /// be read with <see cref="ReceiveDatagram"/>).</para>
    /// <para>This function takes a timeout value, represented in milliseconds, of how
    /// long to wait for resolution to complete. Specifying a timeout of -1
    /// instructs the library to wait indefinitely, and a timeout of 0 just checks
    /// the current status and returns immediately.</para>
    /// <para>This returns the number of items that have new input, but it does not tell
    /// you which ones; since access to them is non-blocking, you can just try to
    /// read from each of them and see which are ready. If nothing is ready and the
    /// timeout is reached, this returns zero. On error, this returns -1.</para>
    /// </summary>
    /// <param name="vsockets">
    /// an array of pointers to various objects that can be waited
    /// on, each cast to a void pointer.
    /// </param>
    /// <param name="numsockets">
    /// the number of pointers in the `vsockets` array.
    /// </param>
    /// <param name="timeout">
    /// Number of milliseconds to wait for new input to become
    /// available. -1 to wait indefinitely, 0 to check once without
    /// waiting.
    /// </param>
    /// <returns>
    /// the number of items that have new input, or -1 on error.
    /// </returns>
    /// <threadsafety>
    /// You should not operate on the same socket from multiple
    /// threads at the same time without supplying a serialization
    /// mechanism. However, different threads may access different
    /// sockets at the same time without problems.
    /// </threadsafety>
    /// <since>
    /// This function is available since SDL_net 3.0.0.
    /// </since>
    /// <seealso cref="CreateDatagramSocket"/>
    /// <seealso cref="SendDatagram"/>
    /// <seealso cref="ReceiveDatagram"/>
    [LibraryImport(NetLibrary, EntryPoint = "NET_WaitUntilInputAvailable")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int WaitUntilInputAvailable(nint vsockets, int numsockets, int timeout);
}
