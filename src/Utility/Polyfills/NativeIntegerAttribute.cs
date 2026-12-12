#nullable disable

using Microsoft.CodeAnalysis;

#pragma warning disable IDE0130
#pragma warning disable CS0436

namespace System.Runtime.CompilerServices;

/// <summary>
/// Reserved for use by a compiler for tracking <c>nint</c>/<c>nuint</c> metadata.
/// Shadows the broken public proxy type leaked by <c>Il2CppInterop</c>.
/// </summary>
[CompilerGenerated]
[Embedded]
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Property |
    AttributeTargets.Field |
    AttributeTargets.Event |
    AttributeTargets.Parameter |
    AttributeTargets.ReturnValue |
    AttributeTargets.GenericParameter,
    AllowMultiple = false,
    Inherited = false)]
internal sealed class NativeIntegerAttribute(bool[] flags) : Attribute
{
    public readonly bool[] TransformFlags = flags;

    public NativeIntegerAttribute()
        : this([true])
    {
    }
}
