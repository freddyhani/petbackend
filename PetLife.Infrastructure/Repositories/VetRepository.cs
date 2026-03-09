using Microsoft.EntityFrameworkCore;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Domain.Entities;
using PetLife.Infrastructure.Persistence;

namespace PetLife.Infrastructure.Repositories;

public class VetRepository : GenericRepository<Veterinarian>, IVetRepository
{
    public VetRepository(AppDbContext context) : base(context) { }

    public async Task<Veterinarian?> GetByUserIdAsync(Guid userId)
        => await _context.Veterinarians.Include(v => v.User).FirstOrDefaultAsync(v => v.UserId == userId);

    public async Task<IEnumerable<Veterinarian>> SearchVetsAsync(string? specialization, double? lat, double? lng, double? radiusKm)
    {
        var query = _context.Veterinarians.Include(v => v.User).Where(v => v.IsVerified);

        if (!string.IsNullOrWhiteSpace(specialization))
            query = query.Where(v => v.Specialization.ToLower().Contains(specialization.ToLower()));

        var vets = await query.ToListAsync();

        if (lat.HasValue && lng.HasValue && radiusKm.HasValue)
        {
            vets = vets.Where(v => v.Latitude.HasValue && v.Longitude.HasValue &&
                HaversineDistance(lat.Value, lng.Value, v.Latitude!.Value, v.Longitude!.Value) <= radiusKm.Value).ToList();
        }

        return vets;
    }

    public async Task<Veterinarian?> GetWithReviewsAsync(Guid vetId)
        => await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.Reviews).ThenInclude(r => r.Reviewer)
            .FirstOrDefaultAsync(v => v.Id == vetId);

    private static double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180.0;
        var dLon = (lon2 - lon1) * Math.PI / 180.0;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0)
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
