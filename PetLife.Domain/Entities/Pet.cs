using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class Pet : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;   // Dog, Cat, Bird…
    public string Breed { get; set; } = string.Empty;
    public int AgeMonths { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsVaccinated { get; set; } = false;
    public bool IsNeutered { get; set; } = false;
    public PetStatus Status { get; set; } = PetStatus.Active;
    public string? AdoptionNote { get; set; }
    public double? LocationLatitude { get; set; }
    public double? LocationLongitude { get; set; }

    // Navigation
    public User Owner { get; set; } = null!;
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public ICollection<MatchRequest> MatchRequestsAsPet { get; set; } = new List<MatchRequest>();
    public ICollection<MatchRequest> MatchRequestsAsTarget { get; set; } = new List<MatchRequest>();
}
