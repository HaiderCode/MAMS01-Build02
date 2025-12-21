// RoleDto.cs

namespace Mams.Core.Dtos;

// Base record
public record RoleBaseDto
{
}

// Read DTO
public sealed record RoleReadDto : RoleBaseDto
{
    public int Id { get; init; }
    public string RoleName { get; init; } = string.Empty;

    // Navigation: include permissions inside each role
    public IReadOnlyCollection<PermissionReadDto> PermissionsReadDto { get; init; } = [];
}
