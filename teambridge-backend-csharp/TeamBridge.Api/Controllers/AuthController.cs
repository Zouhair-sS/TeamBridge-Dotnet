using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Auth;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, IUserService userService, ICurrentUser currentUser) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request) =>
        Ok(await authService.LoginAsync(request));

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Refresh(RefreshTokenRequest request) =>
        Ok(await authService.RefreshTokenAsync(request.RefreshToken));

    [HttpPost("logout")]
    [AllowAnonymous]
    public IActionResult Logout() => Ok(new { message = "Déconnexion réussie." });

    [HttpGet("me")]
    public async Task<ActionResult<UserDTO>> Me() => Ok(await userService.FindByIdAsync(currentUser.Id));
}
