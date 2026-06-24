namespace Omedicall.Api.Domain;

public sealed class DoctorProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public required string FullName { get; set; }
    public Guid PrimarySpecialtyId { get; set; }
    public required string PrimarySpecialtyName { get; set; }
    public Guid LocationId { get; set; }
    public required string LocationName { get; set; }
    public required string Bio { get; set; }
    public int YearsExperience { get; set; }
    public decimal ConsultationFee { get; set; }
    public required string PhotoUrl { get; set; }
    public double RatingAverage { get; set; }
    public bool IsAcceptingPatients { get; set; } = true;
    
    public ICollection<DoctorSpecialty> AdditionalSpecialties { get; set; } = new List<DoctorSpecialty>();
}

public sealed class DoctorSpecialty
{
    public Guid DoctorProfileId { get; set; }
    public DoctorProfile DoctorProfile { get; set; } = null!;
    public Guid SpecialtyId { get; set; }
    public required string SpecialtyName { get; set; }
}
