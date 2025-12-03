// AuthController.cs
using Mams.Core.Dtos;
using Mams.Service.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace Mams.Api.Controllers;

/// <summary>
/// Handles authentication endpoints (login, logout).
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="AuthController"/> class.
/// </remarks>
/// <param name="authService">Authentication service injected via DI.</param>
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Attempts to sign in a user with email and password.
    /// </summary>
    /// <param name="request">Login request DTO containing email, password, and rememberMe flag.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Authentication result DTO with success or failure details.</returns>
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Missing credentials.");
        }

        AuthResultDto result = await authService.SignInAsync(request.Email, request.Password, request.RememberMe, cancellationToken);

        if (result.InvalidCredentials) return Unauthorized(result);
        if (result.Unauthorized) return Forbid();
        if (result.Success) return Ok(result);

        return Unauthorized(result);
    }

    /// <summary>
    /// Signs out the current user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Action result indicating logout success.</returns>
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await authService.SignOutAsync();
        return Ok("Logged out successfully.");
    }
}
