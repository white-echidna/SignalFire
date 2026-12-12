using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Utility;

/// <summary>
/// Provides fail-fast validation helpers for collections.
/// </summary>
internal static class CollectionGuard
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="collection"/> is <see langword="null"/>,
    /// or an <see cref="ArgumentException"/> if it contains no elements.
    /// </summary>
    public static void ThrowIfNullOrEmpty<T>(
        [NotNull] IReadOnlyCollection<T>? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null
    )
    {
        ArgumentNullException.ThrowIfNull(collection, paramName);

        if (collection.Count == 0)
        {
            throw new ArgumentException(
                "The collection must contain at least one element.",
                paramName
            );
        }
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="list"/> is <see langword="null"/>,
    /// or an <see cref="ArgumentException"/> if any element in the list is <see langword="null"/>.
    /// </summary>
    public static void ThrowIfContainsNull<T>(
        [NotNull] IReadOnlyList<T>? list,
        [CallerArgumentExpression(nameof(list))] string? paramName = null
    ) where T : class
    {
        ArgumentNullException.ThrowIfNull(list, paramName);

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] is null)
            {
                throw new ArgumentException(
                    $"The collection cannot contain a null element at index {i}.",
                    paramName
                );
            }
        }
    }
}
