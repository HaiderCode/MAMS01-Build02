// DepartmentDtos.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

// Base record
public record DepartmentBaseDto
{
    [Required, StringLength(255)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Department Name cannot start with whitespace.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}

// Create DTO
public sealed record DepartmentCreateDto : DepartmentBaseDto
{
}

// Update DTO
public sealed record DepartmentUpdateDto : DepartmentBaseDto
{
    [Required]
    public int Id { get; set; }
}

// Read DTO including associated locations
public sealed record DepartmentReadDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }

    // Navigation: a department has one representative
    public int DepartmentRepresentativeReadDtoId { get; init; }
    public DepartmentRepresentativeReadDto? DepartmentRepresentativeReadDto { get; init; }

    // Navigation: a department can have multiple locations
    public IReadOnlyCollection<LocationReadDto> LocationsReadDto { get; init; } = [];
}