using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Auth;

public static class AccountVerificationEndpoints
{
    public static IEndpointRouteBuilder MapAccountVerificationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/verify-email", VerifyEmailHandler)
            .WithName("VerifyEmail")
            .WithTags("Auth")
            .AllowAnonymous();

        return app;
    }

    // Contracts (sealed records)
    public sealed record VerifyEmailRequest(string Token);
    public sealed record VerifyEmailResponse(bool Success, string Message);

    // Handler lambda
    private static async Task<IResult> VerifyEmailHandler(
        VerifyEmailRequest req,
        OmedicallDbContext db,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Token))
            return Results.BadRequest(new { error = "Token is required." });

        var token = await db.EmailVerificationTokens
            .Include(evt => evt.User)
            .FirstOrDefaultAsync(evt => evt.Token == req.Token, ct);

        if (token is null)
            return Results.BadRequest(new { error = "Invalid or expired token." });

        if (token.IsUsed)
            return Results.BadRequest(new { error = "Token has already been used." });

        if (token.ExpiresAt < DateTime.UtcNow)
            return Results.BadRequest(new { error = "Token has expired." });

        // Atomic: mark token as used and set user.EmailVerified in one transaction
        using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
            token.User.EmailVerified = true;

            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return Results.Ok(new VerifyEmailResponse(true, "Email verified successfully."));
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
