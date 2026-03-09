using PetLife.Domain.Common;

namespace PetLife.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid UserId { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
