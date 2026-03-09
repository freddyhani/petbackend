namespace PetLife.Application.DTOs.Admin;

public record AdminUserDto(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive,
    bool IsEmailVerified,
    DateTime CreatedAt
);

public record VerifyVetDto(bool IsApproved, string? RejectionReason);
public record VerifyShopDto(bool IsApproved, string? RejectionReason);

public record SystemAnalyticsDto(
    int TotalUsers,
    int TotalPets,
    int TotalOrders,
    int TotalConsultations,
    decimal TotalRevenue,
    int PendingVetVerifications,
    int PendingShopVerifications
);
