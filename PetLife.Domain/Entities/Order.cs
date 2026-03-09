using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid ShopOwnerId { get; set; }
    public Guid? DeliveryAddressId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string? TrackingNumber { get; set; }
    public string? DeliveryNotes { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ShopOwner ShopOwner { get; set; } = null!;
    public Address? DeliveryAddress { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public PaymentTransaction? Payment { get; set; }
}
