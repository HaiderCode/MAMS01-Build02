// ServiceTicketEntity.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

public class ServiceTicketEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Type { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(100)]
    public string Stage { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    [StringLength(500)]
    public string? ResolutionNotes { get; set; }


    // Navigation properties
    public int? CreatedUserId { get; set; }
    public int? AssignedUserOne { get; set; }
    public int? AssignedUserTwo { get; set; }
    public int? RelatedAssetId { get; set; }
}
