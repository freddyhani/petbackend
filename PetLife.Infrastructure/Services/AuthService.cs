using AutoMapper;
using PetLife.Application.DTOs.Auth;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Application.Interfaces.Services;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;
using BCrypt.Net;

namespace PetLife.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly IEmailService _email;
    private readonly IMapper _mapper;

    public AuthService(IUserRepository users, IJwtService jwt, IEmailService email, IMapper mapper)
    {
        _users = users;
        _jwt = jwt;
        _email = email;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existing = await _users.GetByEmailAsync(dto.Email);
        if (existing != null) throw new InvalidOperationException("Email already registered.");

        if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
            throw new ArgumentException("Invalid role. Must be: PetOwner, Veterinarian, or ShopOwner.");

        var verificationToken = Guid.NewGuid().ToString("N");

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = role,
            EmailVerificationToken = verificationToken
        };

        // Create companion profile entities
        if (role == UserRole.Veterinarian)
            user.VeterinarianProfile = new Veterinarian { UserId = user.Id };
        else if (role == UserRole.ShopOwner)
            user.ShopOwnerProfile = new ShopOwner { UserId = user.Id, ShopName = dto.FirstName + " Shop" };

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        _ = _email.SendVerificationEmailAsync(user.Email, user.FirstName, verificationToken);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is disabled.");

        return await SetRefreshTokenAndRespond(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var user = await _users.GetByRefreshTokenAsync(refreshToken)
            ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token expired.");

        return await SetRefreshTokenAndRespond(user);
    }

    public async Task LogoutAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user == null) return;
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();
    }

    public async Task<bool> VerifyEmailAsync(string token)
    {
        var user = await _users.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
        if (user == null) return false;
        user.IsEmailVerified = true;
        user.EmailVerificationToken = null;
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();
        return true;
    }

    public async Task SendVerificationEmailAsync(string email)
    {
        var user = await _users.GetByEmailAsync(email);
        if (user == null) return;
        var token = Guid.NewGuid().ToString("N");
        user.EmailVerificationToken = token;
        _users.Update(user);
        await _users.SaveChangesAsync();
        await _email.SendVerificationEmailAsync(email, user.FirstName, token);
    }

    private async Task<AuthResponseDto> SetRefreshTokenAndRespond(User user)
    {
        user.RefreshToken = _jwt.GenerateRefreshToken();
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();
        return BuildAuthResponse(user);
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var accessToken = _jwt.GenerateAccessToken(user.Id, user.Email, user.Role.ToString());
        return new AuthResponseDto(
            accessToken,
            user.RefreshToken ?? string.Empty,
            DateTime.UtcNow.AddHours(1),
            _mapper.Map<UserProfileDto>(user)
        );
    }
}
