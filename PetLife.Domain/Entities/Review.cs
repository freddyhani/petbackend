using PetLife.Domain.Common;

namespace PetLife.Domain.Entities;

public class Review : BaseEntity
{
    public Guid ReviewerId { get; set; }
    public Guid? VeterinarianId { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? ShopOwnerId { get; set; }
    public int Rating { get; set; }         // 1-5
    public string? Comment { get; set; }

    // Navigation
    public User Reviewer { get; set; } = null!;
    public Veterinarian? Veterinarian { get; set; }
    public Product? Product { get; set; }
    public ShopOwner? Shop { get; set; }
}
