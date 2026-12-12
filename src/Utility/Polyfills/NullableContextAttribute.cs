using Microsoft.CodeAnalysis;

#pragma warning disable IDE0130
#pragma warning disable CS0436

namespace System.Runtime.CompilerServices;

/// <summary>
/// Reserved for use by a compiler for tracking metadata.
/// Shadows the broken public proxy type leaked by <c>Il2CppInterop</c>.
/// </summary>
[CompilerGenerated]
[Embedded]
[AttributeUsage(
    AttributeTargets.Module |
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Interface |
    AttributeTargets.Delegate,
    AllowMultiple = false,
    Inherited = false)]
internal sealed class NullableContextAttribute(byte flag) : Attribute
{
    public readonly byte Flag = flag;
}
