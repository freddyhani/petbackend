namespace PetLife.Application.DTOs.Vet;

public record VetProfileResponseDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Specialization,
    string? Clinic,
    string? Bio,
    decimal ConsultationFee,
    double Rating,
    int TotalReviews,
    bool IsVerified,
    double? Latitude,
    double? Longitude
);

public record StartConsultationDto(
    Guid VeterinarianId,
    Guid PetId
);

public record ConsultationResponseDto(
    Guid Id,
    string VetName,
    string OwnerName,
    string PetName,
    string Status,
    DateTime? StartedAt,
    DateTime? EndedAt,
    decimal Fee
);

public record AddMedicalNoteDto(
    Guid PetId,
    Guid ConsultationId,
    string Title,
    string Notes,
    string? Diagnosis,
    string? Prescription
);

public record SearchVetsDto(
    string? Specialization,
    double? Latitude,
    double? Longitude,
    double? RadiusKm
);
