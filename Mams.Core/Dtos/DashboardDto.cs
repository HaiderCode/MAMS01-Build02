// DashboardDto.cs
namespace Mams.Core.Dtos;

/// <summary>
/// Data transfer object representing a dashboard card.
/// Used to expose dashboard information without leaking EF entities.
/// </summary>
public sealed record DashboardDto
{
    /// <summary>
    /// Unique identifier of the dashboard card.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Display label shown on the dashboard card.
    /// </summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>
    /// Category grouping for the dashboard card.
    /// </summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>
    /// Display order within its category.
    /// </summary>
    public int DisplayOrder { get; init; }

    /// <summary>
    /// Whether the card is enabled and visible to users.
    /// </summary>
    public bool Enabled { get; init; }

    /// <summary>
    /// Permission required to view or manage this card.
    /// </summary>
    public string OwnerPermission { get; init; } = string.Empty;
}
