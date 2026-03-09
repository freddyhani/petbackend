using PetLife.Domain.Entities;

namespace PetLife.Application.Interfaces.Repositories;

public interface IShopRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByShopAsync(Guid shopOwnerId);
    Task<IEnumerable<Product>> SearchProductsAsync(string? category, string? keyword, decimal? maxPrice);
    Task<Product?> GetProductWithDetailsAsync(Guid productId);
}
