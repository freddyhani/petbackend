using Microsoft.EntityFrameworkCore;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;
using PetLife.Infrastructure.Persistence;

namespace PetLife.Infrastructure.Repositories;

public class ShopRepository : GenericRepository<Product>, IShopRepository
{
    public ShopRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetProductsByShopAsync(Guid shopOwnerId)
        => await _context.Products.Include(p => p.ShopOwner)
            .Where(p => p.ShopOwnerId == shopOwnerId).ToListAsync();

    public async Task<IEnumerable<Product>> SearchProductsAsync(string? category, string? keyword, decimal? maxPrice)
    {
        var query = _context.Products.Include(p => p.ShopOwner).Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category.ToLower() == category.ToLower());

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.ToLower().Contains(keyword.ToLower())
                                  || p.Description.ToLower().Contains(keyword.ToLower()));

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        return await query.ToListAsync();
    }

    public async Task<Product?> GetProductWithDetailsAsync(Guid productId)
        => await _context.Products
            .Include(p => p.ShopOwner)
            .Include(p => p.Reviews).ThenInclude(r => r.Reviewer)
            .FirstOrDefaultAsync(p => p.Id == productId);
}

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetOrdersByUserAsync(Guid userId)
        => await _context.Orders
            .Include(o => o.ShopOwner).Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt).ToListAsync();

    public async Task<IEnumerable<Order>> GetOrdersByShopAsync(Guid shopOwnerId)
        => await _context.Orders
            .Include(o => o.User).Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.ShopOwnerId == shopOwnerId)
            .OrderByDescending(o => o.CreatedAt).ToListAsync();

    public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)
        => await _context.Orders
            .Include(o => o.User).Include(o => o.ShopOwner)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .Include(o => o.DeliveryAddress)
            .FirstOrDefaultAsync(o => o.Id == orderId);

    public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status)
        => await _context.Orders.Include(o => o.User).Include(o => o.ShopOwner)
            .Where(o => o.Status == status).ToListAsync();
}

public class ConsultationRepository : GenericRepository<Consultation>, IConsultationRepository
{
    public ConsultationRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Consultation>> GetByVetAsync(Guid vetId)
        => await _context.Consultations
            .Include(c => c.PetOwner).Include(c => c.Pet)
            .Where(c => c.VeterinarianId == vetId)
            .OrderByDescending(c => c.CreatedAt).ToListAsync();

    public async Task<IEnumerable<Consultation>> GetByOwnerAsync(Guid ownerId)
        => await _context.Consultations
            .Include(c => c.Veterinarian).ThenInclude(v => v.User).Include(c => c.Pet)
            .Where(c => c.PetOwnerId == ownerId)
            .OrderByDescending(c => c.CreatedAt).ToListAsync();

    public async Task<Consultation?> GetActiveConsultationAsync(Guid vetId, Guid ownerId)
        => await _context.Consultations.FirstOrDefaultAsync(c =>
            c.VeterinarianId == vetId && c.PetOwnerId == ownerId &&
            c.Status == ConsultationStatus.Active);
}
