namespace Omedicall.Api.Domain;

public sealed class Specialty
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string IconKey { get; set; }
}

public sealed class Location
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public bool IsVirtual { get; set; }
    public string? Phone { get; set; }
}
