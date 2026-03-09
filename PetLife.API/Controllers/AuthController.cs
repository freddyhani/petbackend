using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Auth;
using PetLife.Application.DTOs.Common;
using PetLife.Application.Interfaces.Services;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    /// <summary>Register a new user (PetOwner | Veterinarian | ShopOwner)</summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Registration successful. Please verify your email."));
    }

    /// <summary>Login and get JWT + Refresh Token</summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result));
    }

    /// <summary>Exchange refresh token for new access token</summary>
    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh([FromBody] RefreshTokenDto dto)
    {
        var result = await _auth.RefreshTokenAsync(dto.RefreshToken);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result));
    }

    /// <summary>Logout – invalidate refresh token</summary>
    [HttpPost("logout")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<ApiResponse<string>>> Logout()
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value ?? throw new Exception());
        await _auth.LogoutAsync(userId);
        return Ok(ApiResponse<string>.Ok("Logged out."));
    }

    /// <summary>Verify email address with token</summary>
    [HttpGet("verify-email")]
    public async Task<ActionResult<ApiResponse<bool>>> VerifyEmail([FromQuery] string token)
    {
        var result = await _auth.VerifyEmailAsync(token);
        return Ok(ApiResponse<bool>.Ok(result, result ? "Email verified." : "Invalid token."));
    }

    /// <summary>Resend verification email</summary>
    [HttpPost("resend-verification")]
    public async Task<ActionResult<ApiResponse<string>>> ResendVerification([FromBody] string email)
    {
        await _auth.SendVerificationEmailAsync(email);
        return Ok(ApiResponse<string>.Ok("Verification email sent if account exists."));
    }
}
