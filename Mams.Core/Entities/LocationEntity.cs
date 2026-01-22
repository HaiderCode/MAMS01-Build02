// LocationEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a physical location in the hospital/building.
/// </summary>
[Index(nameof(Building), nameof(Wing), nameof(Block), nameof(Floor), nameof(Room), IsUnique = true)]
public class LocationEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Building { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Wing { get; set; }

    [StringLength(25)]
    public string? Block { get; set; }

    [Required, StringLength(50)]
    public string Floor { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Room { get; set; } = string.Empty;

    // Relation: a location can have one department
    public int? DepartmentEntityId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public DepartmentEntity? DepartmentEntity { get; set; }


    // Relation: a location can have many medical assets
    public ICollection<MedicalAssetEntity> MedicalAssetEntities { get; set; } = [];
}
