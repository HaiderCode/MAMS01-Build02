// ClaimTypesConstants.cs

namespace Mams.Core.Constants;

/// <summary>
/// Centralized claim type keys used across the system.
/// Avoids magic strings in policies and controllers.
/// </summary>
public static class ClaimTypesConstants
{
    public const string Permission = "permission";
}
