// IAuthService.cs

using Mams.Core.Dtos;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for authentication service.
/// </summary>
public interface IAuthService
{
    // Attempts to sign in a user with the given credentials.
    Task<AuthResultDto> SignInAsync(string email, string password, bool rememberMe = false, CancellationToken cancellationToken = default);

    // Signs out the current user.
    Task SignOutAsync();
}
