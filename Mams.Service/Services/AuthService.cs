// AuthService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Data.Repositories;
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
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.RoleName),
            new("ActiveState", user.ActiveState.ToString().ToLowerInvariant()),
            new("UserConfirmed", user.UserConfirmed.ToString().ToLowerInvariant())
        };

        // Merge role-based and direct permissions, then deduplicate
        var allPermissions = user.RolePermissionsReadDto
            .Select(p => p.PermissionName)
            .Concat(user.DirectPermissionsReadDto
            .Select(p => p.PermissionName))
            .Distinct();

        foreach (var permName in allPermissions)
        {
            claims.Add(new Claim(ClaimTypesConstants.Permission, permName));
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
            authProps).ConfigureAwait(false);

        return new AuthResultDto
        {
            Success = true,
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

    public async Task SignOutAsync()
    {
        await httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).ConfigureAwait(false);
    }
}
