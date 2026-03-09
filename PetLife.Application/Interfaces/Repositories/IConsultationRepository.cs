using PetLife.Domain.Entities;

namespace PetLife.Application.Interfaces.Repositories;

public interface IConsultationRepository : IGenericRepository<Consultation>
{
    Task<IEnumerable<Consultation>> GetByVetAsync(Guid vetId);
    Task<IEnumerable<Consultation>> GetByOwnerAsync(Guid ownerId);
    Task<Consultation?> GetActiveConsultationAsync(Guid vetId, Guid ownerId);
}
