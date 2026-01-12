// FormatTextHelper.cs

using System.Globalization;

namespace Mams.Core.Helpers;

/// <summary>
/// Helper methods for formatting and normalizing text.
/// </summary>
public static class FormatTextHelper
{
    public static string ToTitleCase(string? input) =>
             string.IsNullOrWhiteSpace(input)
                   ? string.Empty
                   : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input
                                                                        .Replace("-", " ")
                                                                        .Replace("_", " "))
                                                                        .Replace(".", " ")
                                                                        .Trim();

    public static string NormalizeRequired(string? value)
        => (value ?? string.Empty).Trim().ToLowerInvariant();

    public static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
}