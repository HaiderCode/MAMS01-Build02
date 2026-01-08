// DepartmentRepresentativeDto.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

// Base record
public record DepartmentRepresentativeBaseDto
{
    [Required, StringLength(255), Display(Name = "Full Name")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Full name cannot start with whitespace.")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Position { get; set; }

    [StringLength(255)]
    public string? DepartmentRole { get; set; }
}

// Create DTO
public sealed record DepartmentRepresentativeCreateDto : DepartmentRepresentativeBaseDto
{
}

// Update DTO
public sealed record DepartmentRepresentativeUpdateDto : DepartmentRepresentativeBaseDto
{
    [Required]
    public int Id { get; set; }
}

// Read DTO including associated departments
public sealed record DepartmentRepresentativeReadDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? Position { get; init; }
    public string? DepartmentRole { get; init; }
    public IReadOnlyCollection<DepartmentReadDto> Departments { get; init; } = [];
}
