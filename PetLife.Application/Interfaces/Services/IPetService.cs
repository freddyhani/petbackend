using PetLife.Application.DTOs.Pet;

namespace PetLife.Application.Interfaces.Services;

public interface IPetService
{
    Task<PetResponseDto> CreatePetAsync(Guid ownerId, CreatePetDto dto);
    Task<PetResponseDto> UpdatePetAsync(Guid petId, Guid ownerId, UpdatePetDto dto);
    Task DeletePetAsync(Guid petId, Guid ownerId);
    Task<PetResponseDto> GetPetByIdAsync(Guid petId);
    Task<IEnumerable<PetResponseDto>> GetMyPetsAsync(Guid ownerId);
    Task<string> UploadPetImageAsync(Guid petId, Guid ownerId, Stream imageStream, string fileName);
    Task<IEnumerable<PetResponseDto>> GetAdoptionListingsAsync(ListPetsForAdoptionDto filter);
    Task<IEnumerable<MedicalRecordResponseDto>> GetMedicalHistoryAsync(Guid petId, Guid requesterId);
}
