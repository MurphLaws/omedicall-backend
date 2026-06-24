using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Catalog;

public sealed record SpecialtyDto(Guid Id, string Name, string Description, string IconKey);
public sealed record LocationDto(Guid Id, string Name, string? Address, string? City, bool IsVirtual, string? Phone);

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/catalog/specialties", async (OmedicallDbContext db) =>
            {
                var items = await db.Specialties
                    .OrderBy(s => s.Name)
                    .AsNoTracking()
                    .Select(s => new SpecialtyDto(s.Id, s.Name, s.Description, s.IconKey))
                    .ToListAsync();
                return Results.Ok(items);
            })
            .WithName("ListSpecialties")
            .WithTags("Catalog")
            .AllowAnonymous();

        app.MapGet("/api/catalog/locations", async (OmedicallDbContext db) =>
            {
                var items = await db.Locations
                    .OrderBy(l => l.Name)
                    .AsNoTracking()
                    .Select(l => new LocationDto(l.Id, l.Name, l.Address, l.City, l.IsVirtual, l.Phone))
                    .ToListAsync();
                return Results.Ok(items);
            })
            .WithName("ListLocations")
            .WithTags("Catalog")
            .AllowAnonymous();

        return app;
    }
}
