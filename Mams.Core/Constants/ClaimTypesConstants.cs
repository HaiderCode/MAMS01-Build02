// ClaimTypesConstants.cs
namespace Mams.Core.Constants;

/// <summary>
/// Centralized claim type keys used across the system.
/// Avoids magic strings in policies and controllers.
/// </summary>
public static class ClaimTypesConstants
{
    /// <summary>
    /// Claim type key for permissions.
    /// </summary>
    public const string Permission = "permission";
}
