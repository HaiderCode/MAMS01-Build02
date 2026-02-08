// ServiceTicketSto.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

// Base Record
public record ServiceTicketBaseDto
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Type { get; set; } = string.Empty;

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required, StringLength(100)]
    public string Stage { get; set; } = string.Empty;

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? ResolutionNotes { get; set; }


    // Navigation properties
    public int? CreatedUserId { get; set; }
    public int? AssignedUserOne { get; set; }
    public int? AssignedUserTwo { get; set; }
    public int? RelatedAssetId { get; set; }
}

// Create DTO
public sealed record ServiceTicketCreateDto : ServiceTicketBaseDto
{
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Update DTO
public sealed record ServiceTicketUpdateDto : ServiceTicketBaseDto
{
    [Required]
    public int Id { get; set; }

    public DateTime? LastUpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

// Read DTO including associated users and asset
public sealed record ServiceTicketReadDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Stage { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? LastUpdatedAt { get; init; }
    public DateTime? ResolvedAt { get; init; }
    public string? ResolutionNotes { get; init; }

    // Navigation properties
    public int? CreatedUserId { get; init; }
    public int? AssignedUserOne { get; init; }
    public int? AssignedUserTwo { get; init; }
    public int? RelatedAssetId { get; init; }
}