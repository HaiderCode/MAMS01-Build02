// UserRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;
using Mams.Core.Helpers;
using Mams.Data.IRepositories;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

/// <summary>
/// Provides EF Core data access for users.
/// </summary>
public class UserRepository(IDbContextFactory<MamsDbContext> contextFactory) : IUserRepository
{
    public async Task<UserReadDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var user = await db.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

        if (user is null) return null;

        return new UserReadDto
        {
            Id = user.Id,
            FirstName = FormatTextHelper.NormalizeRequired(user.FirstName),
            LastName = FormatTextHelper.NormalizeRequired(user.LastName),
            Email = FormatTextHelper.NormalizeRequired(user.Email),
            ActiveState = user.ActiveState,
            UserConfirmed = user.UserConfirmed,
            Title = FormatTextHelper.NormalizeOptional(user.Title),
            Position = FormatTextHelper.NormalizeOptional(user.Position)
        };
    }

    public async Task<UserAuthorizationDto?> GetFullAuthUserAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var user = await db.Users
            .Include(u => u.RoleEntity)
                .ThenInclude(r => r.RolePermissionEntities)
                    .ThenInclude(rp => rp.PermissionEntity)
            .Include(u => u.UserPermissionEntities)
                .ThenInclude(up => up.PermissionEntity)
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

        if (user is null) return null;

        var role = user.RoleEntity;

        List<PermissionReadDto> rolePermissionDtos = role?.RolePermissionEntities
            ?.Select(rp =>
            {
                PermissionEntity? perm = rp.PermissionEntity;
                return new PermissionReadDto
                {
                    Id = perm?.Id ?? 0,
                    PermissionName = (perm?.PermissionName ?? string.Empty).Trim().ToLowerInvariant()
                };
            })
            ?.ToList()
            ?? [];

        List<PermissionReadDto> directPermissionDtos = user.UserPermissionEntities
            ?.Select(up =>
            {
                PermissionEntity? perm = up.PermissionEntity;
                return new PermissionReadDto
                {
                    Id = perm?.Id ?? 0,
                    PermissionName = (perm?.PermissionName ?? string.Empty).Trim().ToLowerInvariant()
                };
            })
            ?.ToList()
            ?? [];

        RoleReadDto roleDto = new()
        {
            Id = role?.Id ?? 0,
            RoleName = (role?.RoleName ?? string.Empty).Trim().ToLowerInvariant(),
            PermissionsReadDto = rolePermissionDtos
        };

        return new UserAuthorizationDto
        {
            Id = user.Id,
            FirstName = FormatTextHelper.NormalizeRequired(user.FirstName),
            MiddleName = FormatTextHelper.NormalizeRequired(user.MiddleName),
            LastName = FormatTextHelper.NormalizeRequired(user.LastName),
            Email = user.Email ?? string.Empty,
            PasswordHash = user.PasswordHash ?? string.Empty,
            ActiveState = user.ActiveState,
            UserConfirmed = user.UserConfirmed,
            RoleId = role?.Id ?? 0,
            Role = roleDto,
            RolePermissionsReadDto = rolePermissionDtos,
            DirectPermissionsReadDto = directPermissionDtos
        };
    }

    public async Task<UserReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entity = await db.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<List<UserReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entities = await db.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return [.. entities.Select(MapToDto)];
    }


    private static UserReadDto MapToDto(UserEntity entity)
    {
        return new UserReadDto
        {
            Id = entity.Id,
            FirstName = FormatTextHelper.ToTitleCase(entity.FirstName),
            LastName = FormatTextHelper.ToTitleCase(entity.LastName),
            Email = FormatTextHelper.NormalizeRequired(entity.Email),
            ActiveState = entity.ActiveState,
            UserConfirmed = entity.UserConfirmed,
        };
    }
}
