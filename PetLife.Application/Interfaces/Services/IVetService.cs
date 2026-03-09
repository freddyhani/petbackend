using PetLife.Application.DTOs.Vet;
using PetLife.Application.DTOs.Pet;

namespace PetLife.Application.Interfaces.Services;

public interface IVetService
{
    Task<IEnumerable<VetProfileResponseDto>> SearchVetsAsync(SearchVetsDto dto);
    Task<VetProfileResponseDto> GetVetProfileAsync(Guid vetId);
    Task<ConsultationResponseDto> StartConsultationAsync(Guid ownerId, StartConsultationDto dto);
    Task<ConsultationResponseDto> EndConsultationAsync(Guid consultationId, Guid vetId);
    Task<MedicalRecordResponseDto> AddMedicalNoteAsync(Guid vetId, AddMedicalNoteDto dto);
    Task<IEnumerable<ConsultationResponseDto>> GetMyConsultationsAsync(Guid userId, string role);
}
