namespace PetLife.Application.DTOs.Auth;

public record RegisterDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string PhoneNumber,
    string Role  // PetOwner | Veterinarian | ShopOwner
);

public record LoginDto(
    string Email,
    string Password
);

public record RefreshTokenDto(string RefreshToken);

public record VerifyEmailDto(string Token);

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserProfileDto User
);

public record UserProfileDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsEmailVerified
);
