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
    /// <para>Used to specify HLSL preprocess definitions for compiles.</para>
    /// <para>These are simple name/value pairs, as if the shader started with:</para>
    /// <code>
    /// #define name value
    /// </code>
    /// <para>Specifying a <c>null</c> value defines a symbol with an empty value, like:</para>
    /// <code>
    /// #define name
    /// </code>
    /// <para>So that <c>#ifdef name</c> would be <c>true</c>.</para>
    /// </summary>
    /// <since>This struct is available since SDL_shadercross 3.0.0.</since>
    /// <seealso cref="HLSLInfo"/>
    [StructLayout(LayoutKind.Sequential)]
    public struct HLSLDefine
    {
        public IntPtr Name;
        public IntPtr Value;

        /// <summary>
        /// The define name.
        /// </summary>
        public string ManagedName
        {
            get => Marshal.PtrToStringUTF8(Name)!;
            set => Name = SDL.StringToPointer(value);
        }

        /// <summary>
        /// An optional value for the define. Can be <c>null</c>.
        /// </summary>
        public string? ManagedValue
        {
            get => Marshal.PtrToStringUTF8(Value);
            set => Value = SDL.StringToPointer(value);
        }
    }
}