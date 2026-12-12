using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Utility;

internal static class UnityGuard
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if the specified Unity object is null
    /// or has been destroyed natively.
    /// </summary>
    public static void ThrowIfNull(
        [NotNull] UnityEngine.Object? argument,
        [CallerArgumentExpression(nameof(argument))] string? paramName = null
    )
    {
        if (argument == null)
        {
            throw new ArgumentNullException(paramName);
        }
    }
}
