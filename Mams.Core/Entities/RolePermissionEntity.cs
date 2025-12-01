// RolePermissionEntity.cs
namespace Mams.Core.Entities;

/// <summary>
/// Join entity linking Roles ↔ Permissions (many-to-many).
/// Defines which permissions belong to a role.
/// </summary>
public class RolePermissionEntity
{
    /// <summary>
    /// Foreign key to the role.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Navigation property to the role entity.
    /// </summary>
    public RoleEntity Role { get; set; } = null!;

    /// <summary>
    /// Foreign key to the permission.
    /// </summary>
    public int PermissionId { get; set; }

    /// <summary>
    /// Navigation property to the permission entity.
    /// </summary>
    public PermissionEntity Permission { get; set; } = null!;
}
