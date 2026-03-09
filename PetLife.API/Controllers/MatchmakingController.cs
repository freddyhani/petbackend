using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Common;
using PetLife.Application.DTOs.Matchmaking;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/matchmaking")]
[Authorize]
public class MatchmakingController : ControllerBase
{
    private readonly IMatchmakingService _match;
    public MatchmakingController(IMatchmakingService match) => _match = match;
    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub") ?? throw new Exception());

    [HttpGet("browse")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<PetResponseDto>>>> Browse(
        [FromQuery] string? species, [FromQuery] double? lat, [FromQuery] double? lng, [FromQuery] double? radius)
    {
        var result = await _match.BrowseAvailablePetsAsync(species, lat, lng, radius);
        return Ok(ApiResponse<IEnumerable<PetResponseDto>>.Ok(result));
    }

    [HttpGet("my-requests")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MatchRequestResponseDto>>>> GetMyRequests()
    {
        var result = await _match.GetMyMatchRequestsAsync(CurrentUserId);
        return Ok(ApiResponse<IEnumerable<MatchRequestResponseDto>>.Ok(result));
    }

    [HttpPost("request")]
    public async Task<ActionResult<ApiResponse<MatchRequestResponseDto>>> SendRequest([FromBody] SendMatchRequestDto dto)
    {
        var result = await _match.SendMatchRequestAsync(CurrentUserId, dto);
        return Ok(ApiResponse<MatchRequestResponseDto>.Ok(result, "Match request sent."));
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<ActionResult<ApiResponse<MatchRequestResponseDto>>> Accept(Guid id)
    {
        var result = await _match.AcceptMatchAsync(id, CurrentUserId);
        return Ok(ApiResponse<MatchRequestResponseDto>.Ok(result));
    }

    [HttpPost("{id:guid}/decline")]
    public async Task<ActionResult<ApiResponse<MatchRequestResponseDto>>> Decline(Guid id)
    {
        var result = await _match.DeclineMatchAsync(id, CurrentUserId);
        return Ok(ApiResponse<MatchRequestResponseDto>.Ok(result));
    }
}
