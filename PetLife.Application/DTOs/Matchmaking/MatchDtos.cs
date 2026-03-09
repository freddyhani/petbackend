namespace PetLife.Application.DTOs.Matchmaking;

public record SendMatchRequestDto(
    Guid RequesterPetId,
    Guid TargetPetId,
    string? Message
);

public record MatchRequestResponseDto(
    Guid Id,
    Guid RequesterPetId,
    string RequesterPetName,
    string RequesterOwnerName,
    Guid TargetPetId,
    string TargetPetName,
    string Status,
    string? Message,
    DateTime CreatedAt
);
