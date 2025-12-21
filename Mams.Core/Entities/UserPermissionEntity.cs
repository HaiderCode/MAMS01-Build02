// UserPermissionEntity.cs

namespace Mams.Core.Entities;

/// <summary>
/// Join entity linking Users ↔ Permissions (many-to-many).
/// Allows direct assignment of permissions to users.
/// </summary>
public class UserPermissionEntity
{
    public int UserEntityId { get; set; }
    public UserEntity? UserEntity { get; set; }


    public int PermissionEntityId { get; set; }
    public PermissionEntity? PermissionEntity { get; set; }
}
