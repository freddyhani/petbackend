using PetLife.Domain.Common;

namespace PetLife.Domain.Entities;

public class ShopOwner : BaseEntity
{
    public Guid UserId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public string? ShopDescription { get; set; }
    public string? LogoUrl { get; set; }
    public string? BusinessLicenseUrl { get; set; }
    public bool IsVerified { get; set; } = false;
    public double Rating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
