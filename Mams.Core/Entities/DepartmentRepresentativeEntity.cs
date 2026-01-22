// DepartmentRepresentativeEntity.cs

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a hospital employee responsible for medical assets.
/// </summary>

[Index(nameof(FullName), AllDescending = false, IsUnique = true)]
public class DepartmentRepresentativeEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Position { get; set; }

    [StringLength(255)]
    public string? DepartmentRole { get; set; }


    // Relation: representative may be responsible for multiple departments
    public ICollection<DepartmentEntity> DepartmentEntities { get; set; } = [];
}
