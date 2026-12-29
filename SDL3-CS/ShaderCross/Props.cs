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

namespace SDL3;

public static partial class ShaderCross
{
    public static class Props
    {
        /// <summary>
        /// <para>A boolean property used when compiling HLSL code to provide debug info.</para>
        /// <para>When <c>true</c>, allows debug info to be emitted when relevant. Should only be used with debugging tools like Renderdoc. Defaults to <c>false</c>.</para>
        /// </summary>
        /// <since>This macro is available since SDL_shadercross 3.0.0.</since>
        /// <seealso cref="CompileDXBCFromHLSL"/>
        /// <seealso cref="CompileDXILFromHLSL"/>
        /// <seealso cref="CompileSPIRVFromHLSL(ref HLSLInfo, out UIntPtr)"/>
        public const string ShaderDebugEnableBoolean = "SDL_shadercross.spirv.debug.enable";
        /// <summary>
        /// <para>A string property used when compiling HLSL code to provide a debug name.</para>
        /// <para>When set, this provides a UTF-8 name to be used with the shader. This string can be used with debugging tools like Renderdoc to identify a shader.</para>
        /// </summary>
        /// <since>This macro is available since SDL_shadercross 3.0.0.</since>
        /// <seealso cref="CompileDXBCFromHLSL"/>
        /// <seealso cref="CompileDXILFromHLSL"/>
        /// <seealso cref="CompileSPIRVFromHLSL(ref HLSLInfo, out UIntPtr)"/>
        public const string ShaderDebugNameString = "SDL_shadercross.spirv.debug.name";
        /// <summary>
        /// <para>A boolean property used when compiling HLSL code to cull unused bindings.</para>
        /// <para>When <c>true</c>, indicates that the compiler should cull unused shader resources. This behavior is disabled by default.</para>
        /// </summary>
        /// <since>This macro is available since SDL_shadercross 3.0.0.</since>
        /// <seealso cref="CompileDXBCFromHLSL"/>
        /// <seealso cref="CompileDXILFromHLSL"/>
        /// <seealso cref="CompileSPIRVFromHLSL(ref HLSLInfo, out UIntPtr)"/>
        public const string ShaderCullUnusedBindingsBoolean = "SDL_shadercross.spirv.cull_unused_bindings";
        
        public const string SPIRVPSSLCompatibilityBoolean = "SDL_shadercross.spirv.pssl.compatibility";
        public const string SPIRVMSLVersionString = "SDL_shadercross.spirv.msl.version";
        /// <summary>
        /// <para>A boolean property to avoid a roundtrip when targeting D3D12 bytecode.</para>
        /// <para>When <c>true</c>, the SPIRV roundtrip is skipped. Do not use this property if your shader uses Structured Buffers. This behavior is disabled by default.</para>
        /// </summary>
        /// <since>This macro is available since SDL_shadercross 3.0.0.</since>
        /// <seealso cref="CompileDXBCFromHLSL"/>
        /// <seealso cref="CompileDXILFromHLSL"/>
        public const string HLSLSkipSPIRVRoundtripBoolean = "SDL_shadercross.hlsl.skip_spirv_roundtrip";
    }
}
