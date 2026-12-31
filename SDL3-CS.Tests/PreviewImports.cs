#if SDL_PREVIEW
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Api = SDL3.SDL;

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void Run()
    {
        var library = NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, "SDL3.dll"));
        try
        {
            BeginGPUComputePass2Import(library);
            BeginGPUCopyPass2Import(library);
            BeginGPUOcclusionQueryImport(library);
            BeginGPURenderPass2Import(library);
            CopyGPUBufferToTextureImport(library);
            CopyGPUTextureToBufferImport(library);
            CreateGPUShader2Import(library);
            EndGPUOcclusionQueryImport(library);
            GetGPUTimestampFrequencyImport(library);
            CreateGPUXRSessionImport(library);
            CreateGPUXRSwapchainImport(library);
            DestroyGPUXRSwapchainImport(library);
            GetGPUXRSwapchainFormatsImport(library);
            OpenXRGetXrGetInstanceProcAddrImport(library);
            OpenXRLoadLibraryImport(library);
            OpenXRUnloadLibraryImport(library);
            CreateTrayWithPropertiesImport(library);
            GetTrayIconRectImport(library);
            GetTrayVisibleImport(library);
            SetTrayMenuOpenCallbackImport(library);
            SetTrayVisibleImport(library);
            ShowTrayMenuImport(library);
            EncodeURLImport(library);
            GDKResumeRendererImport(library);
            GDKSuspendRendererImport(library);
            GetRenderClipRectFloatImport(library);
            GetRenderHDRHeadroomImport(library);
            GetRenderViewportFloatImport(library);
            LoadTextureImport(library);
            LoadTextureIOImport(library);
            SetGPURenderStateSamplerBindingsImport(library);
            SetGPURenderStateStorageBuffersImport(library);
            SetGPURenderStateStorageTexturesImport(library);
            SetRenderClipRectFloatImport(library);
            SetRenderHDRHeadroomImport(library);
            SetRenderLogicalPresentationRectImport(library);
            SetRenderViewportFloatImport(library);
            SetSoftwareRendererSurfaceImport(library);
            SetSoftwareRendererWindowImport(library);
            GamepadHasCapSenseImport(library);
            GetGamepadCapSenseImport(library);
            GetAudioDevicePropertiesImport(library);
            GetCachePathImport(library);
            GetCurrentThreadNameImport(library);
            GetDeviceFormFactorImport(library);
            GetDeviceFormFactorNameImport(library);
            GetOpenHarmonyInternalStoragePathImport(library);
            GetOpenHarmonySDKVersionImport(library);
            IsGooglePlayOnPCImport(library);
            IsPhoneImport(library);
            IsUbuntuTouchImport(library);
            RequestOpenHarmonyPermissionImport(library);
            GetJoystickSensorDataImport(library);
            GetJoystickSensorDataRateImport(library);
            JoystickHasSensorImport(library);
            JoystickSensorEnabledImport(library);
            SetJoystickSensorEnabledImport(library);
            TryLockJoysticksImport(library);
            GetNumPropertiesImport(library);
            HasSVE2Import(library);
            LoadJPGImport(library);
            LoadJPGIOImport(library);
            RemoveNotificationImport(library);
            RequestNotificationPermissionImport(library);
            ShowNotificationImport(library);
            ShowNotificationWithPropertiesImport(library);
            SetWindowMousePassthroughImport(library);
            VulkanGetPixelFormatFromVkFormatImport(library);
            VulkanGetVkFormatFromPixelFormatImport(library);
            WGPUCreateSurfaceImport(library);
            WGPUDestroySurfaceImport(library);
            AlignedAllocZeroImport(library);
            WcstollImport(library);
            WcstoulImport(library);
            WcstoullImport(library);
            TestAssert.Equal(24, sizeof(Api.GPUTextureCopyInfo), "Texture copy");
            TestAssert.Equal(72, sizeof(Api.GPUShaderCreateInfo2), "Shader");
            TestAssert.Equal(40, sizeof(Api.GPUDepthStencilTargetInfo2), "Depth target");
            TestAssert.Equal(16, sizeof(Api.GPUTimestampInfo), "Timestamps");
            TestAssert.Equal(112, sizeof(Api.GPURenderPassInfo), "Render pass");
            TestAssert.Equal(48, sizeof(Api.GPUComputePassInfo), "Compute pass");
            TestAssert.Equal(16, sizeof(Api.GPUCopyPassInfo), "Copy pass");
            TestAssert.Equal(128, sizeof(Api.NotificationAction), "Action stride");
            TestAssert.Equal(0x65cu, (uint)Api.EventType.GamepadCapSenseTouch, "CapSense event");
            TestAssert.Equal(0x1500u, (uint)Api.EventType.NotificationActionInvoked, "Notification event");
            TestAssert.Equal(24, sizeof(Api.GamepadCapSenseEvent), "CapSense event size");
            TestAssert.Equal(32, sizeof(Api.NotificationEvent), "Notification event size");
            TestAssert.Equal(32, sizeof(Api.HoldFingerEvent), "Hold event size");
            TestAssert.Equal(64u, (uint)Api.GPUShaderFormat.WGSL, "WGSL shader bit");
            TestAssert.Equal(18, (int)Api.GamepadType.Count, "Gamepad type count");
            TestAssert.Equal(40, sizeof(Api.PinchFingerEvent), "Pinch event size");
            TestAssert.Equal(24, Marshal.OffsetOf<Api.PinchFingerEvent>("SpanX").ToInt32(), "Pinch span offset");
            TestAssert.Equal(128, sizeof(Api.Event), "Event stride");
            TestAssert.Equal(3005002, Api.GetVersion(), "Wrong native SDL");
            TestAssert.Equal(false, Api.HasSVE2(), "Windows x64 has no SVE2");
            TestAssert.Equal(0, Api.GetNumProperties(0), "Invalid properties");
            TestAssert.Equal(IntPtr.Zero, Api.LoadJPG("missing-preview.jpg"), "Missing JPEG");
            TestAssert.Equal(Api.Props.JoystickContainerIDString, Api.Props.GamepadContainerIDString, "Gamepad container");
            TestAssert.Equal(Api.Props.JoystickSystemGuideButtonBoolean, Api.Props.GamepadSystemGuideButtonBoolean, "Guide button");
            TestAssert.Equal(0u, Api.ShowNotification(null!, "test", IntPtr.Zero, null, 0), "Missing title");
            TestAssert.Equal(0u, Api.ShowNotificationWithProperties(0), "Missing notification properties");
            TestAssert.Equal(true, Api.TryLockJoysticks(), "Joystick lock");
            Api.UnlockJoysticks();
            _ = Api.GetCurrentThreadName();
            _ = Api.IsPhone();
            _ = Api.IsGooglePlayOnPC();
            _ = Api.IsUbuntuTouch();
            var factor = Api.GetDeviceFormFactor();
            TestAssert.Equal(false, Api.GetDeviceFormFactorName(factor) == IntPtr.Zero, "Form factor");
            var props = Api.CreateProperties();
            try
            {
                TestAssert.Equal(true, Api.SetStringProperty(props, Api.Props.NotificationTitleString, "Title"), "Property");
                TestAssert.Equal(1, Api.GetNumProperties(props), "Property count");
            }
            finally
            {
                Api.DestroyProperties(props);
            }

            var encoded = Api.EncodeURL("a b/c", "/");
            try
            {
                TestAssert.Equal("a%20b/c", Marshal.PtrToStringUTF8(encoded)!, "Escaped URL");
            }
            finally
            {
                Api.Free(encoded);
            }

            fixed (char* digits = "42!")
            {
                IntPtr end;
                TestAssert.Equal(42L, Api.Wcstoll((IntPtr)digits, (IntPtr)(&end), 10), "Signed");
                TestAssert.Equal((IntPtr)(digits + 2), end, "First unparsed character");
                TestAssert.Equal(42UL, Api.Wcstoull((IntPtr)digits, IntPtr.Zero, 10), "Unsigned");
                TestAssert.Equal((nuint)42, Api.Wcstoul((IntPtr)digits, IntPtr.Zero, 10).Value, "Unsigned long");
            }

            CheckRenderer();
            var buffer = Api.AlignedAllocZero(32, 64);
            TestAssert.Equal(false, buffer == IntPtr.Zero, "Allocation failed");
            try
            {
                TestAssert.Equal(0L, buffer.ToInt64() % 32, "Alignment");
                TestAssert.Equal(false, new ReadOnlySpan<byte>((void*)buffer, 64).ContainsAnyExcept((byte)0), "Zero fill");
            }
            finally
            {
                Api.AlignedFree(buffer);
            }
            Console.WriteLine("SDL 3.5.2 imports and ABI passed.");
        }
        finally
        {
            NativeLibrary.Free(library);
        }
    }

    private static void CheckRenderer()
    {
        var format = Api.PixelFormat.ABGR8888;
        var vk = Api.VulkanGetVkFormatFromPixelFormat(format);
        TestAssert.Equal(format, Api.VulkanGetPixelFormatFromVkFormat(vk), "Vulkan round trip");
        var surface = Api.CreateSurface(32, 32, format);
        try
        {
            var alternate = Api.CreateSurface(16, 24, format);
            var renderer = Api.CreateSoftwareRenderer(surface);
            try
            {
                TestAssert.Equal(true, Api.SetSoftwareRendererSurface(renderer, alternate), "Switch surface");
                TestAssert.Equal(true, Api.GetRenderOutputSize(renderer, out var w, out var h), "Read alternate size");
                TestAssert.Equal((16, 24), (w, h), "Alternate surface dimensions");
                TestAssert.Equal(true, Api.SetSoftwareRendererSurface(renderer, surface), "Restore surface");
                TestAssert.Equal(true, Api.GetRenderOutputSize(renderer, out w, out h), "Read restored size");
                TestAssert.Equal((32, 32), (w, h), "Original surface dimensions");

                float initial;
                float current;
                TestAssert.Equal(true, Api.GetRenderHDRHeadroom(renderer, &initial), "Read default HDR");
                TestAssert.Equal(true, Api.SetRenderHDRHeadroom(renderer, 2f), "Override HDR");
                TestAssert.Equal(true, Api.GetRenderHDRHeadroom(renderer, &current), "Read override");
                // SDL skips HDR property updates for a renderer without a window.
                TestAssert.Equal(1f, initial, "Software SDR default");
                TestAssert.Equal(initial, current, "Windowless output remains SDR");
                TestAssert.Equal(false, Api.SetRenderHDRHeadroom(renderer, 0.5f), "Invalid HDR");
                TestAssert.Equal(true, Api.GetRenderHDRHeadroom(renderer, &current), "Read after rejection");
                TestAssert.Equal(initial, current, "Preserve SDR output");
                TestAssert.Equal(true, Api.SetRenderHDRHeadroom(renderer, 0f), "Reset HDR");
                TestAssert.Equal(true, Api.GetRenderHDRHeadroom(renderer, &current), "Read reset HDR");
                TestAssert.Equal(initial, current, "Restore default");

                CheckImageStream(Api.LoadJPGIO, Api.DestroySurface);
                CheckImageStream((io, close) => Api.LoadTextureIO(renderer, io, close), Api.DestroyTexture);

                var rect = new Api.FRect { X = 1.5f, Y = 2, W = 12, H = 14 };
                Api.FRect actual;
                TestAssert.Equal(true, Api.SetRenderViewportFloat(renderer, &rect), "Set viewport");
                TestAssert.Equal(true, Api.GetRenderViewportFloat(renderer, &actual), "Read viewport");
                TestAssert.Equal(rect.X, actual.X, "Fractional x");
                TestAssert.Equal(true, Api.SetRenderClipRectFloat(renderer, &rect), "Set clip");
                TestAssert.Equal(true, Api.GetRenderClipRectFloat(renderer, &actual), "Read clip");
                TestAssert.Equal(rect.W, actual.W, "Clip width");
                TestAssert.Equal(true, Api.SetRenderClipRectFloat(renderer, null), "Reset clip");
                TestAssert.Equal(true, Api.SetRenderViewportFloat(renderer, null), "Reset viewport");
                TestAssert.Equal(true, Api.SetRenderLogicalPresentationRect(renderer, &rect), "Presentation");
                TestAssert.Equal(IntPtr.Zero, Api.LoadTexture(renderer, "missing-preview.png"), "Missing texture");
            }
            finally
            {
                Api.DestroyRenderer(renderer);
                Api.DestroySurface(alternate);
            }
        }
        finally
        {
            Api.DestroySurface(surface);
        }
    }

    private static void CheckImageStream(Func<IntPtr, bool, IntPtr> load, Action<IntPtr> destroy)
    {
        // One gray pixel in a baseline JPEG with single-symbol Huffman tables.
        var jpeg = Convert.FromBase64String(
            "/9j/2wBDAAEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQH/" +
            "wAALCAABAAEBAREA/8QAJgABAAAAAAAAAAAAAAAAAAAAABABAAAAAAAAAAAAAAAAAAAAAP/aAAgBAQAAPwA//9k=");
        foreach (var valid in new[] { true, false })
        {
            byte[] data = valid ? jpeg : [0, 1, 2, 3];
            fixed (byte* bytes = data)
            {
                foreach (var close in new[] { false, true })
                {
                    var io = Api.IOFromConstMem((IntPtr)bytes, (nuint)data.Length);
                    var props = Api.GetIOProperties(io);
                    TestAssert.Equal(true, Api.SetBooleanProperty(props, "open", true), "Mark stream");
                    var image = load(io, close);
                    try
                    {
                        TestAssert.Equal(valid, image != IntPtr.Zero, "Decode image");
                        TestAssert.Equal(!close, Api.HasProperty(props, "open"), "Stream ownership");
                    }
                    finally
                    {
                        if (image != IntPtr.Zero)
                        {
                            destroy(image);
                        }
                        if (!close)
                        {
                            TestAssert.Equal(true, Api.CloseIO(io), "Caller closes stream");
                        }
                    }
                }
            }
        }
    }

    private static void Check(IntPtr library, string entry, string name, Type result, params Type[] types)
    {
        var method = typeof(Api).GetMethod(name)!;
        var import = method.GetCustomAttribute<LibraryImportAttribute>()!;
        TestAssert.Equal(entry, import.EntryPoint!, name);
        TestAssert.Equal("SDL3", import.LibraryName, name);
        TestAssert.Equal(typeof(CallConvCdecl), method.GetCustomAttribute<UnmanagedCallConvAttribute>()!.CallConvs!.Single(), name);
        TestAssert.Equal(result, method.ReturnType, name);
        var parameters = method.GetParameters();
        TestAssert.Equal(true, types.SequenceEqual(parameters.Select(p => p.ParameterType)), name);
        foreach (var parameter in parameters.Append(method.ReturnParameter))
        {
            if (parameter.ParameterType == typeof(bool))
            {
                TestAssert.Equal(UnmanagedType.I1, parameter.GetCustomAttribute<MarshalAsAttribute>()!.Value, name);
            }
            if (parameter.ParameterType == typeof(string))
            {
                TestAssert.Equal(StringMarshalling.Utf8, import.StringMarshalling, name);
            }
        }
        TestAssert.Equal(true, NativeLibrary.TryGetExport(library, entry, out _), entry);
    }
}
#endif
