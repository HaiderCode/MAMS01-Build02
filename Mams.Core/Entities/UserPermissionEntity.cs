// UserPermissionEntity.cs
namespace Mams.Core.Entities;

/// <summary>
/// Join entity linking Users ↔ Permissions (many-to-many).
/// Allows direct assignment of permissions to users.
/// </summary>
public class UserPermissionEntity
{
    /// <summary>
    /// Foreign key to the user.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Navigation property to the user entity.
    /// </summary>
    public UserEntity User { get; set; } = null!;

    /// <summary>
    /// Foreign key to the permission.
    /// </summary>
    public int PermissionId { get; set; }

    /// <summary>
    /// Navigation property to the permission entity.
    /// </summary>
    public PermissionEntity Permission { get; set; } = null!;
}
