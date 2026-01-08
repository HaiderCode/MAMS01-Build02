// RoleEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a role (e.g., Admin, Superuser, User).
/// Roles group permissions and can be assigned to users.
/// </summary>
[Index(nameof(RoleName), IsUnique = true)]
public class RoleEntity
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<UserEntity> UserEntities { get; set; } = [];

    public ICollection<RolePermissionEntity> RolePermissionEntities { get; set; } = [];
}
