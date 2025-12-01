// LoginRequestDto.cs
namespace Mams.Core.Dtos;

/// <summary>
/// Authentication request payload sent from UI to API.
/// </summary>
public sealed record LoginRequestDto
{
    /// <summary>
    /// User email address (normalized by the API).
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// User password in plaintext (hashed and verified by the API).
    /// </summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Whether the session should persist beyond the current browser session.
    /// </summary>
    public bool RememberMe { get; init; }
}
