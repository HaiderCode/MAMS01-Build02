// DepartmentEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

[Index(nameof(Name),AllDescending =false, IsUnique = true)]
public class DepartmentEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    // Navigation: a department has one representative
    [Required]
    public int DepartmentRepresentativeEntityId { get; set; }
    public DepartmentRepresentativeEntity? DepartmentRepresentativeEntity { get; set; }

    // Navigation: a department can have multiple locations
    public ICollection<LocationEntity> LocationEntities { get; set; } = [];
}
