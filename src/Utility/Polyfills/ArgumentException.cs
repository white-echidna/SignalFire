using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

#pragma warning disable IDE0130

namespace System;

internal static class ArgumentExceptionPolyfill
{
    extension(ArgumentException)
    {

#if !NET8_0_OR_GREATER

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is null,
        /// or an <see cref="ArgumentException"/> if <paramref name="argument"/> is empty
        /// or consists only of white-space characters.
        /// </summary>
        public static void ThrowIfNullOrWhiteSpace(
            [NotNull] string? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (string.IsNullOrWhiteSpace(argument))
            {
                ArgumentNullException.ThrowIfNull(argument, paramName);

                throw new ArgumentException(
                    "The value cannot be an empty string or composed entirely of whitespace.",
                    paramName
                );
            }
        }

#endif

    }
}
