// RolesConstants.cs
namespace MAMS.Core.Constants;

/// <summary>
/// System roles. Roles are broad categories of authority.
/// </summary>
public static class RolesConstants
{
    /// <summary>Administrator role with full access.</summary>
    public const string Admin = "admin";

    /// <summary>Super user role with elevated privileges.</summary>
    public const string SuperUser = "superUser";

    /// <summary>Standard user role.</summary>
    public const string User = "user";

    /// <summary>Returns all system roles.</summary>
    public static IReadOnlyList<string> GetAll() =>
    [
        Admin,
        SuperUser,
        User,
    ];
}
