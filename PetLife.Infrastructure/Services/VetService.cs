using AutoMapper;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.DTOs.Vet;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Application.Interfaces.Services;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;

namespace PetLife.Infrastructure.Services;

public class VetService : IVetService
{
    private readonly IVetRepository _vets;
    private readonly IConsultationRepository _consultations;
    private readonly IGenericRepository<MedicalRecord> _medicalRecords;
    private readonly IEmailService _email;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public VetService(IVetRepository vets, IConsultationRepository consultations,
        IGenericRepository<MedicalRecord> medicalRecords, IEmailService email,
        IUserRepository users, IMapper mapper)
    {
        _vets = vets;
        _consultations = consultations;
        _medicalRecords = medicalRecords;
        _email = email;
        _users = users;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VetProfileResponseDto>> SearchVetsAsync(SearchVetsDto dto)
    {
        var vets = await _vets.SearchVetsAsync(dto.Specialization, dto.Latitude, dto.Longitude, dto.RadiusKm);
        return _mapper.Map<IEnumerable<VetProfileResponseDto>>(vets);
    }

    public async Task<VetProfileResponseDto> GetVetProfileAsync(Guid vetId)
    {
        var vet = await _vets.GetWithReviewsAsync(vetId)
            ?? throw new KeyNotFoundException("Veterinarian not found.");
        return _mapper.Map<VetProfileResponseDto>(vet);
    }

    public async Task<ConsultationResponseDto> StartConsultationAsync(Guid ownerId, StartConsultationDto dto)
    {
        var vet = await _vets.GetByIdAsync(dto.VeterinarianId)
            ?? throw new KeyNotFoundException("Veterinarian not found.");

        var consultation = new Consultation
        {
            VeterinarianId = dto.VeterinarianId,
            PetOwnerId = ownerId,
            PetId = dto.PetId,
            Status = ConsultationStatus.Active,
            StartedAt = DateTime.UtcNow,
            Fee = vet.ConsultationFee
        };

        await _consultations.AddAsync(consultation);
        await _consultations.SaveChangesAsync();

        var owner = await _users.GetByIdAsync(ownerId);
        if (owner != null)
            _ = _email.SendConsultationNotificationAsync(owner.Email, owner.FirstName, vet.User?.FullName() ?? "Vet");

        return _mapper.Map<ConsultationResponseDto>(consultation);
    }

    public async Task<ConsultationResponseDto> EndConsultationAsync(Guid consultationId, Guid vetId)
    {
        var consultation = await _consultations.GetByIdAsync(consultationId)
            ?? throw new KeyNotFoundException("Consultation not found.");

        if (consultation.VeterinarianId != vetId) throw new UnauthorizedAccessException();

        consultation.Status = ConsultationStatus.Completed;
        consultation.EndedAt = DateTime.UtcNow;
        consultation.UpdatedAt = DateTime.UtcNow;
        _consultations.Update(consultation);
        await _consultations.SaveChangesAsync();
        return _mapper.Map<ConsultationResponseDto>(consultation);
    }

    public async Task<MedicalRecordResponseDto> AddMedicalNoteAsync(Guid vetId, AddMedicalNoteDto dto)
    {
        var vet = await _vets.GetByUserIdAsync(vetId)
            ?? throw new KeyNotFoundException("Veterinarian profile not found.");

        var record = new MedicalRecord
        {
            PetId = dto.PetId,
            VeterinarianId = vet.Id,
            ConsultationId = dto.ConsultationId,
            Title = dto.Title,
            Notes = dto.Notes,
            Diagnosis = dto.Diagnosis,
            Prescription = dto.Prescription
        };

        await _medicalRecords.AddAsync(record);
        await _medicalRecords.SaveChangesAsync();
        return _mapper.Map<MedicalRecordResponseDto>(record);
    }

    public async Task<IEnumerable<ConsultationResponseDto>> GetMyConsultationsAsync(Guid userId, string role)
    {
        IEnumerable<Consultation> consultations;
        if (role == "Veterinarian")
        {
            var vet = await _vets.GetByUserIdAsync(userId);
            consultations = vet != null ? await _consultations.GetByVetAsync(vet.Id) : [];
        }
        else
        {
            consultations = await _consultations.GetByOwnerAsync(userId);
        }
        return _mapper.Map<IEnumerable<ConsultationResponseDto>>(consultations);
    }
}

// Extension method to avoid null-ref
file static class VetExtensions
{
    public static string FullName(this User u) => $"{u.FirstName} {u.LastName}";
}
