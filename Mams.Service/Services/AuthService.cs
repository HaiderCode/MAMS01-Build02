// AuthService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Provides service to sign in and sign out users.
/// </summary>
public class AuthService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor, IPasswordHasherService passwordHasher) : IAuthService
{
    /// <summary>
    /// Attempts to sign in a user with the provided credentials and issues a cookie.
    /// </summary>
    public async Task<AuthResultDto> SignInAsync(string email, string password, bool rememberMe = false, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.ToUpperInvariant();
        var user = await userRepository.GetFullAuthUserAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.VerifyHashedPassword(password, user.PasswordHash))
        {
            return new AuthResultDto
            {
                Success = false,
                InvalidCredentials = true
            };
        }

        if (!user.ActiveState || !user.UserConfirmed)
        {
            return new AuthResultDto
            {
                Success = false,
                Unauthorized = true,
                User = new UserReadDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    ActiveState = user.ActiveState,
                    UserConfirmed = user.UserConfirmed,
                }
            };
        }

        // Build claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim().ToLowerInvariant()),
            new(ClaimTypes.Email, user.Email.Trim().ToLowerInvariant()),
            new(ClaimTypesConstants.ActiveState, user.ActiveState.ToString().Trim().ToLowerInvariant()),
            new(ClaimTypesConstants.UserConfirmed, user.UserConfirmed.ToString().Trim().ToLowerInvariant())
        };

        if (user.Role is not null)
        {
            claims.Add(new Claim(ClaimTypes.Role, user.Role.RoleName.Trim().ToLowerInvariant()));
        }

        // Merge role-based and direct permissions, then deduplicate
        var rolePerms = user.RolePermissionsReadDto ?? [];
        var directPerms = user.DirectPermissionsReadDto ?? [];

        var allPermissions = rolePerms.Select(p => p.PermissionName)
            .Concat(directPerms.Select(p => p.PermissionName))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct();

        foreach (var permName in allPermissions)
        {
            claims.Add(new Claim(ClaimTypesConstants.Permission, permName.Trim().ToLowerInvariant()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProps = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(rememberMe ? 1440 : 60)
        };

        // Sign in the user
        await httpContextAccessor.HttpContext!.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProps);

        return new AuthResultDto
        {
            Success = true,
            Unauthorized = false,
            User = new UserReadDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ActiveState = user.ActiveState,
                UserConfirmed = user.UserConfirmed,
                RoleId = user.RoleId,
                Role = user.Role ?? null,
            }
        };
    }

    /// <summary>
    /// Signs out the current user.
    /// </summary>
    public async Task SignOutAsync()
    {
        await httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
