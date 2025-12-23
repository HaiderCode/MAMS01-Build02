// DepartmentEntity.cs
using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

public class DepartmentEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public ICollection<LocationEntity> LocationEntities { get; set; } = [];

    [Required]
    public int DepartmentRepresentativeEntityId { get; set; }
    public DepartmentRepresentativeEntity? DepartmentRepresentativeEntity { get; set; }
}
