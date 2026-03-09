using PetLife.Domain.Common;

namespace PetLife.Domain.Entities;

public class MedicalRecord : BaseEntity
{
    public Guid PetId { get; set; }
    public Guid VeterinarianId { get; set; }
    public Guid? ConsultationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public string? Prescription { get; set; }
    public DateTime RecordDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Pet Pet { get; set; } = null!;
    public Veterinarian Veterinarian { get; set; } = null!;
    public Consultation? Consultation { get; set; }
}
