// UserDataDto.cs
namespace Mams.Core.Dtos;

/// <summary>
/// Expanded user data contract used internally by AuthService.
/// </summary>
public sealed record UserDataDto
{
    public int Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public bool ActiveState { get; init; }
    public bool UserConfirmed { get; init; }
    public string PasswordHash { get; init; } = string.Empty;
    public HashSet<string> Permissions { get; init; } = [];
}
