using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Common;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/pets")]
[Authorize]
public class PetsController : ControllerBase
{
    private readonly IPetService _pets;
    public PetsController(IPetService pets) => _pets = pets;

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub") ?? throw new Exception("Unauthorized"));

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<PetResponseDto>>>> GetAdoptionListings(
        [FromQuery] string? species, [FromQuery] string? breed,
        [FromQuery] double? lat, [FromQuery] double? lng, [FromQuery] double? radius)
    {
        var result = await _pets.GetAdoptionListingsAsync(new ListPetsForAdoptionDto(species, breed, lat, lng, radius));
        return Ok(ApiResponse<IEnumerable<PetResponseDto>>.Ok(result));
    }

    [HttpGet("my")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PetResponseDto>>>> GetMyPets()
    {
        var result = await _pets.GetMyPetsAsync(CurrentUserId);
        return Ok(ApiResponse<IEnumerable<PetResponseDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PetResponseDto>>> GetPet(Guid id)
    {
        var result = await _pets.GetPetByIdAsync(id);
        return Ok(ApiResponse<PetResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PetResponseDto>>> CreatePet([FromBody] CreatePetDto dto)
    {
        var result = await _pets.CreatePetAsync(CurrentUserId, dto);
        return CreatedAtAction(nameof(GetPet), new { id = result.Id }, ApiResponse<PetResponseDto>.Ok(result));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PetResponseDto>>> UpdatePet(Guid id, [FromBody] UpdatePetDto dto)
    {
        var result = await _pets.UpdatePetAsync(id, CurrentUserId, dto);
        return Ok(ApiResponse<PetResponseDto>.Ok(result));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<string>>> DeletePet(Guid id)
    {
        await _pets.DeletePetAsync(id, CurrentUserId);
        return Ok(ApiResponse<string>.Ok("Pet deleted."));
    }

    [HttpPost("{id:guid}/image")]
    public async Task<ActionResult<ApiResponse<string>>> UploadImage(Guid id, IFormFile image)
    {
        using var stream = image.OpenReadStream();
        var url = await _pets.UploadPetImageAsync(id, CurrentUserId, stream, image.FileName);
        return Ok(ApiResponse<string>.Ok(url, "Image uploaded."));
    }

    [HttpGet("{id:guid}/medical-history")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MedicalRecordResponseDto>>>> GetMedicalHistory(Guid id)
    {
        var result = await _pets.GetMedicalHistoryAsync(id, CurrentUserId);
        return Ok(ApiResponse<IEnumerable<MedicalRecordResponseDto>>.Ok(result));
    }
}
