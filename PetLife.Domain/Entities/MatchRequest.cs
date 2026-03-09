using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class MatchRequest : BaseEntity
{
    public Guid RequesterId { get; set; }       // User (owner of the requesting pet)
    public Guid TargetOwnerId { get; set; }     // User (owner of the target pet)
    public Guid RequesterPetId { get; set; }
    public Guid TargetPetId { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Pending;
    public string? Message { get; set; }

    // Navigation
    public User Requester { get; set; } = null!;
    public User TargetOwner { get; set; } = null!;
    public Pet RequesterPet { get; set; } = null!;
    public Pet TargetPet { get; set; } = null!;
}
