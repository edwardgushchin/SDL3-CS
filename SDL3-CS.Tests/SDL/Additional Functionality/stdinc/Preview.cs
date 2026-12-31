#if SDL_PREVIEW

namespace SDL3.Tests;

internal static unsafe partial class PreviewImports
{
    internal static void AlignedAllocZeroImport(IntPtr library)
    {
        Check(library, "SDL_aligned_alloc_zero", "AlignedAllocZero", typeof(IntPtr), typeof(nuint), typeof(nuint));
    }

    internal static void WcstollImport(IntPtr library)
    {
        Check(library, "SDL_wcstoll", "Wcstoll", typeof(long), typeof(IntPtr), typeof(IntPtr), typeof(int));
    }

    internal static void WcstoulImport(IntPtr library)
    {
        Check(library, "SDL_wcstoul", "Wcstoul", typeof(System.Runtime.InteropServices.CULong), typeof(IntPtr), typeof(IntPtr), typeof(int));
    }

    internal static void WcstoullImport(IntPtr library)
    {
        Check(library, "SDL_wcstoull", "Wcstoull", typeof(ulong), typeof(IntPtr), typeof(IntPtr), typeof(int));
    }
}
#endif
