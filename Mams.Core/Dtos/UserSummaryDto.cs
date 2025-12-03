// UserSummaryDto.cs
using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

/// <summary>
/// Minimal user data contract used in authentication responses.
/// </summary>
public sealed record UserSummaryDto
{
    /// <summary>
    /// Unique user identifier.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Email address (normalized).
    /// </summary>
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Display name (e.g., first + last).
    /// </summary>
    [Required, StringLength(100)]
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Current role name.
    /// </summary>
    [Required, StringLength(50)]
    public string RoleName { get; init; } = string.Empty;
}
