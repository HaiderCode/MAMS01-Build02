// RoleEntity.cs
using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a role (e.g., Admin, SuperUser, User).
/// Roles group permissions and can be assigned to users.
/// </summary>
[Index(nameof(RoleName), IsUnique = true)]
public class RoleEntity
{
    /// <summary>
    /// Primary key identifier for the role.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Name of the role (must be unique).
    /// </summary>
    [Required, MaxLength(50)]
    public string RoleName { get; set; } = null!;

    /// <summary>
    /// Collection of users assigned to this role.
    /// </summary>
    public ICollection<UserEntity> Users { get; set; } = [];

    /// <summary>
    /// Collection of permissions associated with this role.
    /// </summary>
    public ICollection<RolePermissionEntity> RolePermissions { get; set; } = [];
}
