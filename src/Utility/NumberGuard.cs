using System.Runtime.CompilerServices;

namespace Utility;

/// <summary>
/// Provides fail-fast validation helpers for numeric values.
/// </summary>
internal static class NumberGuard
{
    private const string NotFiniteMessage = "The value must be a finite number (not NaN or Infinity).";

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/>
    /// is <see cref="float.NaN"/> or infinity.
    /// </summary>
    public static void ThrowIfNotFinite(
        float value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null
    )
    {
        if (!float.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(paramName, value, NotFiniteMessage);
        }
    }

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/>
    /// is <see cref="double.NaN"/> or infinity.
    /// </summary>
    public static void ThrowIfNotFinite(
        double value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null
    )
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(paramName, value, NotFiniteMessage);
        }
    }
}
