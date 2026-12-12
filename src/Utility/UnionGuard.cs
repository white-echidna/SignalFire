using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Utility;

/// <summary>
/// Provides fail-fast validation helpers for union types.
/// </summary>
internal static class UnionGuard
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <see langword="null"/>
    /// or an uninitialized (<see langword="default"/>) union whose underlying value is <see langword="null"/>.
    /// </summary>
    public static void ThrowIfDefault<T>(
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null
    ) where T : IUnion
    {
        if (value is null || value.Value is null)
        {
            throw new ArgumentNullException(
                paramName,
                "Union value cannot be default (uninitialized)."
            );
        }
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="list"/> is <see langword="null"/>,
    /// or an <see cref="ArgumentException"/> if any element is <see langword="null"/> or an uninitialized union.
    /// </summary>
    public static void ThrowIfContainsDefault<T>(
        [NotNull] IReadOnlyList<T>? list,
        [CallerArgumentExpression(nameof(list))] string? paramName = null
    ) where T : IUnion
    {
        ArgumentNullException.ThrowIfNull(list, paramName);

        for (int i = 0; i < list.Count; i++)
        {
            T item = list[i];
            if (item is null || item.Value is null)
            {
                throw new ArgumentException(
                    $"The collection cannot contain a default (uninitialized) union element at index {i}.",
                    paramName
                );
            }
        }
    }
}
