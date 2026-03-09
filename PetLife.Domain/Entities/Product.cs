using PetLife.Domain.Common;

namespace PetLife.Domain.Entities;

public class Product : BaseEntity
{
    public Guid ShopOwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public double Rating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;

    // Navigation
    public ShopOwner ShopOwner { get; set; } = null!;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
