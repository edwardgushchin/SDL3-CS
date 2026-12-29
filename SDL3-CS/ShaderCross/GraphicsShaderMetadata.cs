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
    /// <para>Provides a graphic's shader's metadata.</para>
    /// <para>This information is obtained through reflection APIs. This is for graphics shaders. Compute pipelines use <see cref="ComputePipelineMetadata"/> instead.</para>
    /// </summary>
    /// <seealso cref="ReflectGraphicsSPIRV"/>
    /// <seealso cref="ComputePipelineMetadata"/>
    [StructLayout(LayoutKind.Sequential)]
    public struct GraphicsShaderMetadata
    {
        /// <summary>
        /// Sub-struct containing the resource info of the shader.
        /// </summary>
        public GraphicsShaderResourceInfo ResourceInfo;

        /// <summary>
        /// The number of inputs defined in the shader.
        /// </summary>
        public uint NumInputs;
        
        /// <summary>
        /// The inputs defined in the shader.
        /// </summary>
        public IntPtr Inputs;
        
        /// <summary>
        /// The number of outputs defined in the shader.
        /// </summary>
        public UInt32 NumOutputs;
        
        /// <summary>
        /// The outputs defined in the shader.
        /// </summary>
        public IntPtr Outputs;
    }
}