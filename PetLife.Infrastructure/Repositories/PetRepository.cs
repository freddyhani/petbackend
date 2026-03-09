using Microsoft.EntityFrameworkCore;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;
using PetLife.Infrastructure.Persistence;

namespace PetLife.Infrastructure.Repositories;

public class PetRepository : GenericRepository<Pet>, IPetRepository
{
    public PetRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Pet>> GetPetsByOwnerAsync(Guid ownerId)
        => await _context.Pets.Include(p => p.Owner).Where(p => p.OwnerId == ownerId).ToListAsync();

    public async Task<IEnumerable<Pet>> GetAvailableForAdoptionAsync()
        => await _context.Pets.Include(p => p.Owner)
            .Where(p => p.Status == PetStatus.AvailableForAdoption)
            .ToListAsync();

    public async Task<IEnumerable<Pet>> FilterPetsAsync(string? species, string? breed, double? lat, double? lng, double? radiusKm)
    {
        var query = _context.Pets.Include(p => p.Owner)
            .Where(p => p.Status == PetStatus.AvailableForAdoption);

        if (!string.IsNullOrWhiteSpace(species))
            query = query.Where(p => p.Species.ToLower() == species.ToLower());

        if (!string.IsNullOrWhiteSpace(breed))
            query = query.Where(p => p.Breed.ToLower().Contains(breed.ToLower()));

        var pets = await query.ToListAsync();

        // Filter by haversine distance in memory when GPS is provided
        if (lat.HasValue && lng.HasValue && radiusKm.HasValue)
        {
            pets = pets.Where(p =>
                p.LocationLatitude.HasValue && p.LocationLongitude.HasValue &&
                HaversineDistance(lat.Value, lng.Value, p.LocationLatitude!.Value, p.LocationLongitude!.Value) <= radiusKm.Value)
                .ToList();
        }

        return pets;
    }

    public async Task<IEnumerable<MedicalRecord>> GetMedicalHistoryAsync(Guid petId)
        => await _context.MedicalRecords
            .Include(m => m.Veterinarian).ThenInclude(v => v.User)
            .Where(m => m.PetId == petId)
            .OrderByDescending(m => m.RecordDate)
            .ToListAsync();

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
