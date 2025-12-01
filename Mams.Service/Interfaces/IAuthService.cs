// IAuthService.cs
using Mams.Core.Dtos;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for authentication service.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Attempts to sign in a user with the given credentials.
    /// </summary>
    Task<AuthResultDto> SignInAsync(string email, string password, bool rememberMe = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Signs out the current user.
    /// </summary>
    Task SignOutAsync();
}
