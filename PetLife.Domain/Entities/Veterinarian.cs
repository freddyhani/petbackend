using PetLife.Domain.Common;
using PetLife.Domain.Enums;

namespace PetLife.Domain.Entities;

public class Veterinarian : BaseEntity
{
    public Guid UserId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Clinic { get; set; }
    public string? Bio { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsVerified { get; set; } = false;
    public decimal ConsultationFee { get; set; }
    public string? VerificationDocumentUrl { get; set; }
    public double Rating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
