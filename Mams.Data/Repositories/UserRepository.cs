// UserRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

using System.Globalization;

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
            var user = await db.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

            if (user is null) return null;

            return new UserReadDto
            {
                Id = user.Id,
                FirstName = NormalizeRequired(user.FirstName),
                LastName = NormalizeRequired(user.LastName),
                Email = NormalizeRequired(user.Email),
                ActiveState = user.ActiveState,
                UserConfirmed = user.UserConfirmed,
                Title = NormalizeOptional(user.Title),
                Position = NormalizeOptional(user.Position)
            };
        }

        public async Task<UserAuthorizationDto?> GetFullAuthUserAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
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
                FirstName = NormalizeRequired(user.FirstName),
                MiddleName = NormalizeRequired(user.MiddleName),
                LastName = NormalizeRequired(user.LastName),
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

        // Normalization helpers
        private static string NormalizeRequired(string? value)
            => CultureInfo.CurrentCulture.TextInfo.ToTitleCase((value ?? string.Empty).Trim());

        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.Trim());
    }
}
