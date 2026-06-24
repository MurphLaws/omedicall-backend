using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Patients;

public sealed record PatientProfileDto(Guid Id, Guid UserId, string FullName, DateOnly BirthDate, string Gender, string? Phone, string? City);

public static class PatientsEndpoints
{
    public static IEndpointRouteBuilder MapPatientsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/patients/me", async (ClaimsPrincipal principal, OmedicallDbContext db) =>
            {
                var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
                if (!Guid.TryParse(sub, out var userId))
                    return Results.Unauthorized();

                var p = await db.Patients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserId == userId);
                return p is null ? Results.NotFound() : Results.Ok(new PatientProfileDto(p.Id, p.UserId, p.FullName, p.BirthDate, p.Gender, p.Phone, p.City));
            })
            .WithName("GetMyPatientProfile")
            .WithTags("Patients")
            .RequireAuthorization();

        return app;
    }
}
