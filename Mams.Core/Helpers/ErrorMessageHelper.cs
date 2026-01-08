// ErrorMessageHelper.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Helpers;

public static class ErrorMessageHelper
{
    /// <summary>
    /// Converts an exception into a safe, user‑friendly message.
    /// Business exceptions are shown directly; technical exceptions are hidden.
    /// </summary>
    public static string GetFriendlyMessage(Exception ex)
    {
        if (ex is UnauthorizedAccessException ||
            ex is ValidationException ||
            ex is ArgumentException ||
            ex is InvalidOperationException)
        {
            // Business errors: safe to show
            return ex.Message;
        }

        if (ex.InnerException != null)
        {
            // Technical errors: hide details
            return "An unexpected error occurred. Contact your administrator for more details.";
        }

        // Fallback for any other exception
        return "An unexpected error occurred. Contact your administrator for more details.";
    }
}