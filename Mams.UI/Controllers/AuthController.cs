// AuthController.cs
using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Service.Interfaces;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace Mams.UI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Redirect("/login?error=missing");

        var result = await authService.SignInAsync(request.Email, request.Password, request.RememberMe, cancellationToken);

        if (result.InvalidCredentials) return Redirect("/login?error=invalid");
        if (result.Unauthorized) return Redirect("/login?error=unauthorized");

        if (result.Success)
        {
            // cookie issuance already handled in AuthService
            return Redirect("/"); // <-- go to home after login
        }

        return Redirect("/login?error=unknown");
    }


    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // Redirect back to login with query flag
        return Redirect("/login?loggedOut=true");
    }

}
