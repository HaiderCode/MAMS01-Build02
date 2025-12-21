// DashboardEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Dashboard card definition stored in the database.
/// Controlled by admins, filtered by user permissions.
/// </summary>

[Index(nameof(Category), nameof(Action), nameof(OwnerPermission), IsUnique = true)]
[Index(nameof(Label))]
public class DashboardEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Label { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Action { get; set; } = string.Empty;

    public bool Enabled { get; set; }

    [Required, StringLength(100)]
    public string Icon { get; set; } = string.Empty;

    // Route path for navigation.
    [Required, StringLength(200)]
    public string Route { get; set; } = string.Empty;

    // Permission required to view or use this card.
    [Required, StringLength(200)]
    public string OwnerPermission { get; set; } = string.Empty;

    // Admin-controlled ordering inside each category.
    public int DisplayOrder { get; set; }
}
