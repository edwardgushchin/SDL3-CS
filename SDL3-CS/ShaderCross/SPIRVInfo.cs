#region License
/* Copyright (c) 2024-2026 Eduard Gushchin.
 *
 * This software is provided 'as-is', without any express or implied warranty.
 * In no event will the authors be held liable for any damages arising from
 * the use of this software.
 *
 * Permission is granted to anyone to use this software for any purpose,
 * including commercial applications, and to alter it and redistribute it
 * freely, subject to the following restrictions:
 *
 * 1. The origin of this software must not be misrepresented; you must not
 * claim that you wrote the original software. If you use this software in a
 * product, an acknowledgment in the product documentation would be
 * appreciated but is not required.
 *
 * 2. Altered source versions must be plainly marked as such, and must not be
 * misrepresented as being the original software.
 *
 * 3. This notice may not be removed or altered from any source distribution.
 */
#endregion

using System.Runtime.InteropServices;

namespace SDL3;

public partial class ShaderCross
{
    /// <summary>
    /// Various parameters that can be specified when transpiling from SPIR-V.
    /// </summary>
    /// <since>This struct is available since SDL_shadercross 3.0.0.</since>
    [StructLayout(LayoutKind.Sequential)]
    public struct SPIRVInfo
    {
        /// <summary>
        /// The SPIRV bytecode.
        /// </summary>
        public IntPtr ByteCode;
        
        /// <summary>
        /// The length of the SPIRV bytecode.
        /// </summary>
        public UIntPtr ByteCodeSize;

        public IntPtr Entrypoint;
        
        /// <summary>
        /// The entry point function name for the shader in UTF-8.
        /// </summary>
        public string ManagedEntrypoint
        {
            get => Marshal.PtrToStringUTF8(Entrypoint)!;
            set => Entrypoint = SDL.StringToPointer(value);
        }

        /// <summary>
        /// The shader stage to transpile the shader with.
        /// </summary>
        public ShaderStage ShaderStage;

        /// <summary>
        /// A properties ID for extensions. Should be 0 if no extensions are needed.
        /// </summary>
        public uint Props;
    }
}