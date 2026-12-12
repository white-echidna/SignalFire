#if !NET8_0_OR_GREATER

using Microsoft.CodeAnalysis;

#pragma warning disable IDE0130
#pragma warning disable CS0436

namespace System.Runtime.CompilerServices;

/// <summary>
/// Reserved for use by a compiler for tracking C# 11+ ref safety rules metadata.
/// Shadows any broken public proxy type leaked by <c>Il2CppInterop</c>.
/// </summary>
[CompilerGenerated]
[Embedded]
[AttributeUsage(
    AttributeTargets.Module,
    AllowMultiple = false,
    Inherited = false)]
internal sealed class RefSafetyRulesAttribute(int version) : Attribute
{
    public readonly int Version = version;
}

#endif
