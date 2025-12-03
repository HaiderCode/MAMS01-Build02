// DashboardDto.cs
using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

/// <summary>
/// Data transfer object representing a dashboard card.
/// Used to expose dashboard information without leaking EF entities.
/// </summary>
public sealed record DashboardDto
{
    /// <summary>
    /// Primary key identifier for the dashboard card.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Category grouping for the card.
    /// </summary>
    [Required, StringLength(200)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Display label for the card.
    /// </summary>
    [Required, StringLength(200)]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Action identifier (used for routing or command execution).
    /// </summary>
    [Required, StringLength(50)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the card is enabled.
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Icon CSS class for the card.
    /// </summary>
    [Required, StringLength(100)]
    public string Icon { get; set; } = "bi bi-window";

    /// <summary>
    /// Route path for navigation.
    /// Must start with '/' and contain only letters, numbers, dashes, underscores, or slashes.
    /// </summary>
    [Required, StringLength(200)]
    [RegularExpression(@"^\/[a-zA-Z0-9\/\-_]*$",
        ErrorMessage = "Route must start with '/' and contain only letters, numbers, dashes, underscores, or slashes.")]
    public string Route { get; set; } = string.Empty;

    /// <summary>
    /// Permission required to view or use this card.
    /// </summary>
    [Required, StringLength(200)]
    public string OwnerPermission { get; set; } = string.Empty;

    /// <summary>
    /// Admin-controlled ordering inside each category.
    /// </summary>
    [Range(1, 999, ErrorMessage = "Display order must be between 1 and 999.")]
    public int DisplayOrder { get; set; } = 0;
}
