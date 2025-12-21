// LocationEntity.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a physical location in the hospital/building.
/// </summary>
public class LocationEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Building { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Block { get; set; }

    [Required, StringLength(50)]
    public string Floor { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Room { get; set; } = string.Empty;

    // Navigation: a location can host one department
    [Required]
    public int DepartmentEntityId { get; set; }
    public DepartmentEntity? DepartmentEntity { get; set; }

    // Navigation: a location can have many medical assets
    public ICollection<MedicalAssetEntity> MedicalAssetEntities { get; set; } = [];
}
