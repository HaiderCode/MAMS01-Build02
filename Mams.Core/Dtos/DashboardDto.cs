// DashboardDto.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

// Base DTO
public record DashboardBaseDto
{
    [Required, StringLength(200)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Category cannot start with whitespace.")]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Label cannot start with whitespace.")]
    public string Label { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Action cannot start with whitespace.")]
    public string Action { get; set; } = string.Empty;

    public bool Enabled { get; set; }

    [Required, StringLength(100)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Icon cannot start with whitespace.")]
    public string Icon { get; set; } = string.Empty;

    // Route path for navigation.
    // Must start with '/' and contain only letters, numbers, dashes, underscores, or slashes.
    [Required, StringLength(200)]
    [RegularExpression(@"^\/[a-zA-Z0-9\/\-_]*$", ErrorMessage = "Route must start with '/' and contain only letters, numbers, dashes, underscores, or slashes.")]
    public string Route { get; set; } = string.Empty;

    // Permission required to view or use this card.
    [Required, StringLength(200), Display(Name = "Owner Permission")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Owner Permission cannot start with whitespace.")]
    public string OwnerPermission { get; set; } = string.Empty;

    // Admin-controlled ordering inside each category.
    [Range(1, 999, ErrorMessage = "Display order must be between 1 and 999.")]
    public int DisplayOrder { get; set; } = 1;
}

// Create Dto
public sealed record DashboardCreateDto : DashboardBaseDto
{
}

// Update Dto
public sealed record DashboardUpdateDto : DashboardBaseDto
{
    [Required]
    public int Id { get; set; }
}

// Read Dto
public sealed record DashboardReadDto
{
    public int Id { get; init; }
    public string Category { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public bool Enabled { get; init; }
    public string Icon { get; init; } = string.Empty;
    public string Route { get; init; } = string.Empty;
    public string OwnerPermission { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
}