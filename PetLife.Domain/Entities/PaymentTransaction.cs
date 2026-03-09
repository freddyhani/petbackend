using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class PaymentTransaction : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public string? PaymentGatewayId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;  // CreditCard, Cash, etc.
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime? PaidAt { get; set; }
    public string? FailureReason { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
    public User User { get; set; } = null!;
}
