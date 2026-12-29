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

public partial class ShaderCross
{
    /// <summary>
    /// A enum of datatypes for variable metadata.
    /// </summary>
    /// <since>This enum is available since SDL_shadercross 3.0.0.</since>
    /// <seealso cref="IOVarMetadata"/>
    public enum IOVarType
    {
        /// <summary>Unknown data type.</summary>
        Unknown,
        /// <summary>Signed 8-bit integer.</summary>
        Int8,
        /// <summary>Unsigned 8-bit integer.</summary>
        UInt8,
        /// <summary>Signed 16-bit integer.</summary>
        Int16,
        /// <summary>Unsigned 16-bit integer.</summary>
        UInt16,
        /// <summary>Signed 32-bit integer.</summary>
        Int32,
        /// <summary>Unsigned 32-bit integer.</summary>
        UInt32,
        /// <summary>Signed 64-bit integer.</summary>
        Int64,
        /// <summary>Unsigned 64-bit integer.</summary>
        UInt64,
        /// <summary>Signed 16-bit floating point.</summary>
        Float16,
        /// <summary>Signed 32-bit floating point.</summary>
        Float32,
        /// <summary>Signed 64-bit floating point.</summary>
        Float64
    }
}