// RolePermissionEntity.cs

namespace Mams.Core.Entities;

/// <summary>
/// Join entity linking Roles ↔ Permissions (many-to-many).
/// Defines which permissions belong to a role.
/// </summary>
public class RolePermissionEntity
{
    public int RoleId { get; set; }
    public RoleEntity? RoleEntity { get; set; }


    public int PermissionId { get; set; }
    public PermissionEntity? PermissionEntity { get; set; }
}
