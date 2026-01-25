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



    public static string? ToTitleCaseOptional(string? input) =>
             string.IsNullOrWhiteSpace(input)
                   ? null
                   : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input
                                                                        .Replace("-", " ")
                                                                        .Replace("_", " "))
                                                                        .Replace(".", " ")
                                                                        .Trim();

    public static string NormalizeRequired(string? input)
        => (input ?? string.Empty).Trim().ToLowerInvariant();

    public static string? NormalizeOptional(string? input)
        => string.IsNullOrWhiteSpace(input)
                ? null
                : input.Trim().ToLowerInvariant();

    public static string AllCapsRequired(string? input) =>
       (input ?? string.Empty).Trim().ToUpperInvariant();

    public static string? AllCapsOptional(string? input)
       => string.IsNullOrWhiteSpace(input)
               ? null
               : input.Trim().ToUpperInvariant();
}