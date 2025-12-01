// AuthResultDto.cs
namespace Mams.Core.Dtos;

/// <summary>
/// Standardized authentication result returned by the API.
/// </summary>
public sealed record AuthResultDto
{
    /// <summary>
    /// True if authentication succeeded.
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// True if credentials were invalid (email/password mismatch).
    /// </summary>
    public bool InvalidCredentials { get; init; }

    /// <summary>
    /// True if authenticated but not authorized for the requested resource.
    /// </summary>
    public bool Unauthorized { get; init; }

    /// <summary>
    /// Minimal user summary returned on success (never an EF entity).
    /// </summary>
    public UserSummaryDto? User { get; init; }
}
