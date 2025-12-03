// LoginRequestDto.cs
using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

/// <summary>
/// Authentication request payload sent from UI to API.
/// </summary>
public sealed record LoginRequestDto
{
    /// <summary>
    /// User email address (normalized by the API).
    /// </summary>
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// User password in plaintext (hashed and verified by the API).
    /// </summary>
    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Whether the session should persist beyond the current browser session.
    /// </summary>
    public bool RememberMe { get; init; }
}
