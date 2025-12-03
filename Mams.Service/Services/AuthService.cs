// AuthService.cs
using System.Security.Claims;
using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Service.Interfaces;
using Mams.Data.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace Mams.Service.Services;

/// <summary>
/// Provides service to sign in and sign out users.
/// </summary>
public class AuthService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor, IPasswordHasherService passwordHasher) : IAuthService
{
    public async Task<AuthResultDto> SignInAsync(string email, string password, bool rememberMe = false, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.ToUpperInvariant();
        UserDataDto? user = await userRepository.GetFullUserAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.VerifyHashedPassword(password, user.PasswordHash))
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
                    RoleName = user.RoleName
                }
            };
        }

        // Build claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.RoleName),
            new("ActiveState", user.ActiveState.ToString().ToLowerInvariant()),
            new("UserConfirmed", user.UserConfirmed.ToString().ToLowerInvariant())
        };

        foreach (var perm in user.Permissions)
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
            authProps).ConfigureAwait(false);

        return new AuthResultDto
        {
            Success = true,
            User = new UserSummaryDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
                RoleName = user.RoleName
            }
        };
    }

    public async Task SignOutAsync()
    {
        await httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).ConfigureAwait(false);
    }
}
