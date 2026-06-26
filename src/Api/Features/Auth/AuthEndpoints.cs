using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (LoginRequest request, IValidator<LoginRequest> validator, LoginHandler handler) =>
            {
                var validation = await validator.ValidateAsync(request);
                if (!validation.IsValid)
                    return Results.ValidationProblem(validation.ToDictionary());
                
                var (success, response, error) = await handler.HandleAsync(request);
                return success && response is not null
                    ? Results.Ok(response)
                    : error == "Cuenta no verificada."
                        ? Results.StatusCode(403)  // 403 Forbidden: email not verified
                        : Results.Unauthorized();  // 401 Unauthorized: bad credentials
            })
            .WithName("Login")
            .WithTags("Auth")
            .AllowAnonymous();

        app.MapGet("/api/auth/me", async (ClaimsPrincipal principal, OmedicallDbContext db) =>
            {
                var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
                if (!Guid.TryParse(sub, out var userId))
                    return Results.Unauthorized();

                var user = await db.Users
                    .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user is null)
                    return Results.Unauthorized();

                return Results.Ok(new { user.Id, user.Email, user.FullName, Roles = user.UserRoles.Select(ur => ur.Role.Name).ToArray() });
            })
            .WithName("GetMe")
            .WithTags("Auth")
            .RequireAuthorization();

        return app;
    }
}
