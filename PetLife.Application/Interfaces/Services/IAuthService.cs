using PetLife.Application.DTOs.Auth;

namespace PetLife.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(Guid userId);
    Task<bool> VerifyEmailAsync(string token);
    Task SendVerificationEmailAsync(string email);
}
