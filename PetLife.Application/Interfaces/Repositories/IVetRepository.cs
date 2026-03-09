using PetLife.Domain.Entities;

namespace PetLife.Application.Interfaces.Repositories;

public interface IVetRepository : IGenericRepository<Veterinarian>
{
    Task<Veterinarian?> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Veterinarian>> SearchVetsAsync(string? specialization, double? lat, double? lng, double? radiusKm);
    Task<Veterinarian?> GetWithReviewsAsync(Guid vetId);
}
