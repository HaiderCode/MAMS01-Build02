// PermissionDto.cs

namespace Mams.Core.Dtos;

// Base record
public record PermissionBaseDto
{
}

// Read DTO
public sealed record PermissionReadDto : PermissionBaseDto
{
    public int Id { get; init; }
    public string PermissionName { get; init; } = string.Empty;
}
