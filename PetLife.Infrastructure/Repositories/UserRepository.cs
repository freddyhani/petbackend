using Microsoft.EntityFrameworkCore;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Domain.Entities;
using PetLife.Infrastructure.Persistence;

namespace PetLife.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        => await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

    public async Task<User?> GetWithProfileAsync(Guid id)
        => await _context.Users
            .Include(u => u.VeterinarianProfile)
            .Include(u => u.ShopOwnerProfile)
            .Include(u => u.Addresses)
            .FirstOrDefaultAsync(u => u.Id == id);
}
