// AuthResultDto.cs
namespace Mams.Core.Dtos;

// Standardized authentication result
public sealed record AuthResultDto
{

    // True if authentication succeeded.
    public bool Success { get; init; }

    // True if credentials were invalid (email/password mismatch).
    public bool InvalidCredentials { get; init; }

    // True if authenticated but not authorized for the requested resource.
    public bool Unauthorized { get; init; }

    // Minimal user summary returned on success (never an EF entity).
    public UserSummaryDto? User { get; init; }
}
