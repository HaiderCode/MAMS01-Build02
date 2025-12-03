// UserRepository.cs
using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

/// <summary>
/// Provides EF Core data access for users.
/// </summary>
public class UserRepository(MamsDbContext db) : IUserRepository
{
    public async Task<UserSummaryDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        UserEntity? user = await db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken)
            .ConfigureAwait(false);

        if (user is null) return null;

        return new UserSummaryDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
            RoleName = user.Role.RoleName
        };
    }

    public async Task<UserDataDto?> GetFullUserAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        UserEntity? user = await db.Users
            .Include(u => u.Role)
                .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken)
            .ConfigureAwait(false);

        if (user is null) return null;

        return new UserDataDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            RoleName = user.Role.RoleName,
            ActiveState = user.ActiveState,
            UserConfirmed = user.UserConfirmed,
            PasswordHash = user.PasswordHash,
            Permissions = user.UserPermissions.Select(up => up.Permission.PermissionName)
                .Concat(user.Role.RolePermissions.Select(rp => rp.Permission.PermissionName))
                .Where(p => p != null)
                .ToHashSet()
        };
    }
}
