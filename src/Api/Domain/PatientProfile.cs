namespace Omedicall.Api.Domain;

public sealed class PatientProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public required string FullName { get; set; }
    public DateOnly BirthDate { get; set; }
    public required string Gender { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }
}
