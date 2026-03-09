using AutoMapper;
using PetLife.Application.DTOs.Matchmaking;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Application.Interfaces.Services;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;

namespace PetLife.Infrastructure.Services;

public class MatchmakingService : IMatchmakingService
{
    private readonly IGenericRepository<MatchRequest> _matches;
    private readonly IPetRepository _pets;
    private readonly IMapper _mapper;

    public MatchmakingService(IGenericRepository<MatchRequest> matches, IPetRepository pets, IMapper mapper)
    {
        _matches = matches;
        _pets = pets;
        _mapper = mapper;
    }

    public async Task<MatchRequestResponseDto> SendMatchRequestAsync(Guid requesterId, SendMatchRequestDto dto)
    {
        var requesterPet = await _pets.GetByIdAsync(dto.RequesterPetId)
            ?? throw new KeyNotFoundException("Requester pet not found.");
        if (requesterPet.OwnerId != requesterId) throw new UnauthorizedAccessException();

        var targetPet = await _pets.GetByIdAsync(dto.TargetPetId)
            ?? throw new KeyNotFoundException("Target pet not found.");

        var request = new MatchRequest
        {
            RequesterId = requesterId,
            TargetOwnerId = targetPet.OwnerId,
            RequesterPetId = dto.RequesterPetId,
            TargetPetId = dto.TargetPetId,
            Message = dto.Message
        };
        await _matches.AddAsync(request);
        await _matches.SaveChangesAsync();
        return _mapper.Map<MatchRequestResponseDto>(request);
    }

    public async Task<MatchRequestResponseDto> AcceptMatchAsync(Guid matchId, Guid currentUserId)
    {
        var match = await _matches.GetByIdAsync(matchId) ?? throw new KeyNotFoundException();
        if (match.TargetOwnerId != currentUserId) throw new UnauthorizedAccessException();
        match.Status = MatchStatus.Accepted;
        match.UpdatedAt = DateTime.UtcNow;
        _matches.Update(match);
        await _matches.SaveChangesAsync();
        return _mapper.Map<MatchRequestResponseDto>(match);
    }

    public async Task<MatchRequestResponseDto> DeclineMatchAsync(Guid matchId, Guid currentUserId)
    {
        var match = await _matches.GetByIdAsync(matchId) ?? throw new KeyNotFoundException();
        if (match.TargetOwnerId != currentUserId) throw new UnauthorizedAccessException();
        match.Status = MatchStatus.Declined;
        _matches.Update(match);
        await _matches.SaveChangesAsync();
        return _mapper.Map<MatchRequestResponseDto>(match);
    }

    public async Task<IEnumerable<MatchRequestResponseDto>> GetMyMatchRequestsAsync(Guid userId)
    {
        var sent = await _matches.FindAsync(m => m.RequesterId == userId);
        var received = await _matches.FindAsync(m => m.TargetOwnerId == userId);
        var all = sent.Concat(received).OrderByDescending(m => m.CreatedAt);
        return _mapper.Map<IEnumerable<MatchRequestResponseDto>>(all);
    }

    public async Task<IEnumerable<PetResponseDto>> BrowseAvailablePetsAsync(string? species, double? lat, double? lng, double? radiusKm)
    {
        var pets = await _pets.FilterPetsAsync(species, null, lat, lng, radiusKm);
        return _mapper.Map<IEnumerable<PetResponseDto>>(pets);
    }
}
