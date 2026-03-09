using PetLife.Domain.Entities;
using PetLife.Domain.Enums;

namespace PetLife.Application.Interfaces.Repositories;

public interface IPetRepository : IGenericRepository<Pet>
{
    Task<IEnumerable<Pet>> GetPetsByOwnerAsync(Guid ownerId);
    Task<IEnumerable<Pet>> GetAvailableForAdoptionAsync();
    Task<IEnumerable<Pet>> FilterPetsAsync(string? species, string? breed, double? lat, double? lng, double? radiusKm);
    Task<IEnumerable<MedicalRecord>> GetMedicalHistoryAsync(Guid petId);
}
