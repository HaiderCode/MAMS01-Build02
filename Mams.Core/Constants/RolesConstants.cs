// RolesConstants.cs

namespace Mams.Core.Constants;

/// <summary>
/// System roles. Roles are broad categories of authority.
/// </summary>
public static class RolesConstants
{
    // Administrator role with full access
    public const string Admin = "admin";

    // Super user role with elevated privileges
    public const string Superuser = "superuser";

    // Standard user role
    public const string User = "user";

    // Returns all system roles
    public static IReadOnlyList<string> GetAll() =>
        [
            Admin,
            Superuser,
            User,
        ];
}
