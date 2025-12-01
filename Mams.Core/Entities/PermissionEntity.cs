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
    /// <summary>
    /// Primary key identifier for the permission.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Name of the permission (must be unique).
    /// </summary>
    [Required, MaxLength(50)]
    public string PermissionName { get; set; } = null!;

    /// <summary>
    /// Collection of role-permission links for this permission.
    /// </summary>
    public ICollection<RolePermissionEntity> RolePermissions { get; set; } = [];

    /// <summary>
    /// Collection of user-permission links for this permission.
    /// </summary>
    public ICollection<UserPermissionEntity> UserPermissions { get; set; } = [];
}
