// UserRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories
{
    /// <summary>
    /// Provides EF Core data access for users.
    /// Normalizes scalar properties when projecting to DTOs.
    /// </summary>
    public class UserRepository(MamsDbContext db) : IUserRepository
    {
        public async Task<UserReadDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            UserEntity? user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

            if (user is null) return null;

            return new UserReadDto
            {
                Id = user.Id,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                ActiveState = user.ActiveState,
                UserConfirmed = user.UserConfirmed,
                Title = user.Title?.Trim(),
                Position = user.Position?.Trim()
            };
        }

        public async Task<UserAuthorizationDto?> GetFullAuthUserAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            UserEntity? user = await db.Users
                .Include(u => u.RoleEntity)
                    .ThenInclude(r => r.RolePermissionEntities)
                        .ThenInclude(rp => rp.PermissionEntity)
                .Include(u => u.UserPermissionEntities)
                    .ThenInclude(up => up.PermissionEntity)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

            if (user is null) return null;

            RoleEntity? role = user.RoleEntity;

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
                ?? new List<PermissionReadDto>();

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
                ?? new List<PermissionReadDto>();

            RoleReadDto roleDto = new RoleReadDto
            {
                Id = role?.Id ?? 0,
                RoleName = (role?.RoleName ?? string.Empty).Trim().ToLowerInvariant(),
                PermissionsReadDto = rolePermissionDtos
            };

            return new UserAuthorizationDto
            {
                Id = user.Id,
                FirstName = user.FirstName ?? string.Empty,
                MiddleName = user.MiddleName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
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
    }
}
