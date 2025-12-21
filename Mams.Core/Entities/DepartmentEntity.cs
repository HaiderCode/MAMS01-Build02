// DepartmentEntity.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a hospital or organizational department.
/// </summary>
public class DepartmentEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    // Navigation: a department can have many locations
    public ICollection<LocationEntity> LocationEntities { get; set; } = [];

    // Navigation: a department can have one representative
    [Required]
    public int DepartmentRepresentativeEntityId { get; set; }
    public DepartmentRepresentativeEntity? DepartmentRepresentativeEntity { get; set; }

}
