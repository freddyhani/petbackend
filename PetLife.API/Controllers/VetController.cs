using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Common;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.DTOs.Vet;
using PetLife.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/vets")]
public class VetController : ControllerBase
{
    private readonly IVetService _vets;
    public VetController(IVetService vets) => _vets = vets;
    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub") ?? throw new Exception());
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? "";

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<VetProfileResponseDto>>>> Search(
        [FromQuery] string? specialization, [FromQuery] double? lat, [FromQuery] double? lng, [FromQuery] double? radius)
    {
        var result = await _vets.SearchVetsAsync(new SearchVetsDto(specialization, lat, lng, radius));
        return Ok(ApiResponse<IEnumerable<VetProfileResponseDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<VetProfileResponseDto>>> GetProfile(Guid id)
    {
        var result = await _vets.GetVetProfileAsync(id);
        return Ok(ApiResponse<VetProfileResponseDto>.Ok(result));
    }

    [HttpPost("consultations/start")]
    [Authorize(Roles = "PetOwner")]
    public async Task<ActionResult<ApiResponse<ConsultationResponseDto>>> StartConsultation([FromBody] StartConsultationDto dto)
    {
        var result = await _vets.StartConsultationAsync(CurrentUserId, dto);
        return Ok(ApiResponse<ConsultationResponseDto>.Ok(result, "Consultation started."));
    }

    [HttpPost("consultations/{id:guid}/end")]
    [Authorize(Roles = "Veterinarian")]
    public async Task<ActionResult<ApiResponse<ConsultationResponseDto>>> EndConsultation(Guid id)
    {
        var result = await _vets.EndConsultationAsync(id, CurrentUserId);
        return Ok(ApiResponse<ConsultationResponseDto>.Ok(result, "Consultation ended."));
    }

    [HttpPost("medical-notes")]
    [Authorize(Roles = "Veterinarian")]
    public async Task<ActionResult<ApiResponse<MedicalRecordResponseDto>>> AddNote([FromBody] AddMedicalNoteDto dto)
    {
        var result = await _vets.AddMedicalNoteAsync(CurrentUserId, dto);
        return Ok(ApiResponse<MedicalRecordResponseDto>.Ok(result));
    }

    [HttpGet("consultations/my")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<IEnumerable<ConsultationResponseDto>>>> GetMyConsultations()
    {
        var result = await _vets.GetMyConsultationsAsync(CurrentUserId, CurrentRole);
        return Ok(ApiResponse<IEnumerable<ConsultationResponseDto>>.Ok(result));
    }
}
