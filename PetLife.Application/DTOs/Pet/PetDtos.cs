namespace PetLife.Application.DTOs.Pet;

public record CreatePetDto(
    string Name,
    string Species,
    string Breed,
    int AgeMonths,
    string Gender,
    string? Description,
    bool IsVaccinated,
    bool IsNeutered
);

public record UpdatePetDto(
    string? Name,
    string? Description,
    int? AgeMonths,
    bool? IsVaccinated,
    bool? IsNeutered,
    string? Status,
    string? AdoptionNote
);

public record PetResponseDto(
    Guid Id,
    Guid OwnerId,
    string OwnerName,
    string Name,
    string Species,
    string Breed,
    int AgeMonths,
    string Gender,
    string? Description,
    string? ImageUrl,
    bool IsVaccinated,
    bool IsNeutered,
    string Status,
    double? LocationLatitude,
    double? LocationLongitude
);

public record ListPetsForAdoptionDto(
    string? Species,
    string? Breed,
    double? Latitude,
    double? Longitude,
    double? RadiusKm
);

public record MedicalRecordResponseDto(
    Guid Id,
    Guid PetId,
    string VetName,
    string Title,
    string Notes,
    string? Diagnosis,
    string? Prescription,
    DateTime RecordDate
);
