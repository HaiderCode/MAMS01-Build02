// PermissionEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a granular permission (e.g., Users.Approve, Documents.Upload).
/// Permissions can be assigned directly to users or via roles.
/// </summary>
[Index(nameof(PermissionName), IsUnique = true)]
public class PermissionEntity
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string PermissionName { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<RolePermissionEntity> RolePermissionEntities { get; set; } = [];

    public ICollection<UserPermissionEntity> UserPermissionEntities { get; set; } = [];
}
