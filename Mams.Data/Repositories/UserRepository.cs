// UserRepository.cs

using Mams.Core.Dtos;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

/// <summary>
/// Provides EF Core data access for users.
/// </summary>
public class UserRepository(MamsDbContext db) : IUserRepository
{

    // Retrieves a user summary (basic profile info) by normalized email.
    public async Task<UserReadDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken)
            .ConfigureAwait(false);

        if (user is null) return null;

        return new UserReadDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            ActiveState = user.ActiveState,
            UserConfirmed = user.UserConfirmed,
            Title = user.Title,
            Position = user.Position
        };
    }

    // Retrieves full user data (including role and permissions) by normalized email.
    public async Task<UserAuthorizationDto?> GetFullAuthUserAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .Include(u => u.RoleEntity)
                .ThenInclude(r => r.RolePermissionEntities)
                    .ThenInclude(rp => rp.PermissionEntity)
            .Include(u => u.UserPermissionEntities)
                .ThenInclude(up => up.PermissionEntity)
            .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken)
            .ConfigureAwait(false);

        if (user is null) return null;

        return new UserAuthorizationDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            MiddleName = user.MiddleName,
            LastName = user.LastName,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            ActiveState = user.ActiveState,
            UserConfirmed = user.UserConfirmed,
            RoleId = user.RoleEntity.Id,
            Role = new RoleReadDto
            {
                Id = user.RoleEntity.Id,
                RoleName = user.RoleEntity.RoleName,
                PermissionsReadDto = [.. user.RoleEntity.RolePermissionEntities
                    .Select(rp => new PermissionReadDto
                    {
                        Id = rp.PermissionEntity!.Id,
                        PermissionName = rp.PermissionEntity.PermissionName
                    })]
            },

            RolePermissionsReadDto = [.. user.RoleEntity.RolePermissionEntities
                .Select(rp => new PermissionReadDto
                {
                    Id = rp.PermissionEntity!.Id,
                    PermissionName = rp.PermissionEntity.PermissionName
                })],

            DirectPermissionsReadDto = [.. user.UserPermissionEntities
                .Select(up => new PermissionReadDto
                {
                    Id = up.PermissionEntity!.Id,
                    PermissionName = up.PermissionEntity.PermissionName
                })]
        };
    }
}
