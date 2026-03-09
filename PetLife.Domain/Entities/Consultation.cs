using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class Consultation : BaseEntity
{
    public Guid VeterinarianId { get; set; }
    public Guid PetOwnerId { get; set; }
    public Guid PetId { get; set; }
    public ConsultationStatus Status { get; set; } = ConsultationStatus.Requested;
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string? Notes { get; set; }
    public decimal Fee { get; set; }

    // Navigation
    public Veterinarian Veterinarian { get; set; } = null!;
    public User PetOwner { get; set; } = null!;
    public Pet Pet { get; set; } = null!;
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
