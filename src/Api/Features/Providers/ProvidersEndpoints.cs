using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Providers;

public sealed record DoctorSummaryDto(Guid Id, string FullName, string PrimarySpecialtyName, string LocationName, double RatingAverage, decimal ConsultationFee, string PhotoUrl, bool IsAcceptingPatients);

public static class ProvidersEndpoints
{
    public static IEndpointRouteBuilder MapProvidersEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/providers", async (OmedicallDbContext db) =>
            {
                var items = await db.Doctors
                    .OrderByDescending(d => d.RatingAverage)
                    .AsNoTracking()
                    .Select(d => new DoctorSummaryDto(d.Id, d.FullName, d.PrimarySpecialtyName, d.LocationName, d.RatingAverage, d.ConsultationFee, d.PhotoUrl, d.IsAcceptingPatients))
                    .ToListAsync();
                return Results.Ok(items);
            })
            .WithName("ListProviders")
            .WithTags("Providers")
            .AllowAnonymous();

        return app;
    }
}
