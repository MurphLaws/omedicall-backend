using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Notifications;

public sealed record NotificationDto(Guid Id, string Title, string Message, bool IsRead, DateTime CreatedAt);

public static class NotificationsEndpoints
{
    public static IEndpointRouteBuilder MapNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/notifications/me", async (ClaimsPrincipal principal, OmedicallDbContext db) =>
            {
                if (!TryGetUserId(principal, out var userId))
                    return Results.Unauthorized();

                var items = await db.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .AsNoTracking()
                    .Select(n => new NotificationDto(n.Id, n.Title, n.Message, n.IsRead, n.CreatedAt))
                    .ToListAsync();
                return Results.Ok(items);
            })
            .WithName("ListMyNotifications")
            .WithTags("Notifications")
            .RequireAuthorization();

        app.MapPost("/api/notifications/{id:guid}/read", async (Guid id, ClaimsPrincipal principal, OmedicallDbContext db) =>
            {
                if (!TryGetUserId(principal, out var userId))
                    return Results.Unauthorized();

                var n = await db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
                if (n is null)
                    return Results.NotFound();

                n.IsRead = true;
                n.UpdatedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithName("MarkNotificationRead")
            .WithTags("Notifications")
            .RequireAuthorization();

        return app;
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId)
    {
        var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
        return Guid.TryParse(sub, out userId);
    }
}
