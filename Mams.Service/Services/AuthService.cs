// AuthService.cs
using System.Security.Claims;

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Entities;
using Mams.Data;
using Mams.Service.Interfaces;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Mams.Service.Services;

/// <summary>
/// Provides service to sign in and sign out users.
/// </summary>
public class AuthService(MamsDbContext db, IHttpContextAccessor httpContextAccessor, IPasswordHasherService passwordHasher) : IAuthService
{
    public async Task<AuthResultDto> SignInAsync(string email, string password, bool rememberMe = false, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.ToUpperInvariant();

        UserEntity? user = await db.Users
            .Include(u => u.Role)
                .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.EmailNormalized == normalizedEmail, cancellationToken);

        if (user == null || !passwordHasher.VerifyHashedPassword(password, user.PasswordHash))
        {
            return new AuthResultDto { Success = false, InvalidCredentials = true };
        }

        if (!user.ActiveState || !user.UserConfirmed)
        {
            return new AuthResultDto
            {
                Success = false,
                Unauthorized = true,
                User = new UserSummaryDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
                    RoleName = user.Role.RoleName
                }
            };
        }

        // Build claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.RoleName),
            new("ActiveState", user.ActiveState.ToString().ToLowerInvariant()),
            new("UserConfirmed", user.UserConfirmed.ToString().ToLowerInvariant())
        };

        var allPermissions = user.UserPermissions
            .Select(up => up.Permission.PermissionName)
            .Concat(user.Role.RolePermissions.Select(rp => rp.Permission.PermissionName))
            .Where(p => p != null)
            .ToHashSet();

        foreach (var perm in allPermissions)
        {
            claims.Add(new Claim(ClaimTypesConstants.Permission, perm));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProps = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(rememberMe ? 1440 : 60)
        };

        await httpContextAccessor.HttpContext!.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProps);

        return new AuthResultDto
        {
            Success = true,
            User = new UserSummaryDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
                RoleName = user.Role.RoleName
            }
        };
    }

    public async Task SignOutAsync()
    {
        await httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
