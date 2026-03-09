using PetLife.Application.DTOs.Matchmaking;

namespace PetLife.Application.Interfaces.Services;

public interface IMatchmakingService
{
    Task<MatchRequestResponseDto> SendMatchRequestAsync(Guid requesterId, SendMatchRequestDto dto);
    Task<MatchRequestResponseDto> AcceptMatchAsync(Guid matchId, Guid currentUserId);
    Task<MatchRequestResponseDto> DeclineMatchAsync(Guid matchId, Guid currentUserId);
    Task<IEnumerable<MatchRequestResponseDto>> GetMyMatchRequestsAsync(Guid userId);
    Task<IEnumerable<PetLife.Application.DTOs.Pet.PetResponseDto>> BrowseAvailablePetsAsync(string? species, double? lat, double? lng, double? radiusKm);
}
