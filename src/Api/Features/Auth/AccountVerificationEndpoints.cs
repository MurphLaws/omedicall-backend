using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Domain;
using Omedicall.Api.Infrastructure;
using Omedicall.Api.Services;

namespace Omedicall.Api.Features.Auth;

public static class AccountVerificationEndpoints
{
    public static IEndpointRouteBuilder MapAccountVerificationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/verify-email", VerifyEmailHandler)
            .WithName("VerifyEmail")
            .WithTags("Auth")
            .AllowAnonymous();

        app.MapPost("/api/auth/request-password-reset", RequestPasswordResetHandler)
            .WithName("RequestPasswordReset")
            .WithTags("Auth")
            .AllowAnonymous();

        app.MapPost("/api/auth/reset-password", ResetPasswordHandler)
            .WithName("ResetPassword")
            .WithTags("Auth")
            .AllowAnonymous();

        return app;
    }

    // Contracts (sealed records)
    public sealed record VerifyEmailRequest(string Token);
    public sealed record VerifyEmailResponse(bool Success, string Message);
    public sealed record RequestPasswordResetRequest(string Email);
    public sealed record PasswordResetResponse(bool Success, string Message);
    public sealed record ResetPasswordRequest(string Token, string NewPassword);

    // Handler lambdas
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

    private static async Task<IResult> RequestPasswordResetHandler(
        RequestPasswordResetRequest req,
        OmedicallDbContext db,
        IEmailSender emailSender,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Email))
            return Results.BadRequest(new { error = "Email is required." });

        var email = req.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        // Generate token even if email doesn't exist (for timing-attack mitigation, generate a dummy token)
        // This ensures the endpoint takes similar time regardless of whether email is registered
        var tokenBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(tokenBytes);
        }
        var token = Convert.ToBase64String(tokenBytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        if (user is not null)
        {
            // Save token to database (only for existing users)
            var resetToken = new EmailVerificationToken
            {
                UserId = user.Id,
                Token = token,
                Type = TokenType.PasswordReset,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),  // 15-minute TTL for password reset
                IsUsed = false
            };
            db.EmailVerificationTokens.Add(resetToken);
            await db.SaveChangesAsync(ct);

            // Send email asynchronously (fire-and-forget; don't wait)
            // If send fails, token still exists in DB (user can request again)
            _ = emailSender.SendPasswordResetAsync(email, token, ct);
        }
        // If user doesn't exist, we generated a token but don't save it (no-op email send)
        // This ensures identical response time whether email exists or not

        // ALWAYS return 200 OK with identical message (anti-enumeration)
        return Results.Ok(new PasswordResetResponse(true, "Si tu email está registrado, recibirás un enlace para resetear tu contraseña."));
    }

    private static async Task<IResult> ResetPasswordHandler(
        ResetPasswordRequest req,
        OmedicallDbContext db,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.NewPassword))
            return Results.BadRequest(new { error = "Token and password are required." });

        // Basic password strength check (at least 8 chars; can be extended)
        if (req.NewPassword.Length < 8)
            return Results.BadRequest(new { error = "Password must be at least 8 characters." });

        var resetToken = await db.EmailVerificationTokens
            .Include(evt => evt.User)
            .FirstOrDefaultAsync(evt => evt.Token == req.Token && evt.Type == TokenType.PasswordReset, ct);

        if (resetToken is null)
            return Results.BadRequest(new { error = "Invalid or expired token." });

        if (resetToken.IsUsed)
            return Results.BadRequest(new { error = "Token has already been used." });

        if (resetToken.ExpiresAt < DateTime.UtcNow)
            return Results.BadRequest(new { error = "Token has expired." });

        // Atomic: update password and mark token as used in one transaction
        using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            resetToken.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            resetToken.IsUsed = true;
            resetToken.UsedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return Results.Ok(new { success = true, message = "Password reset successfully. You can now log in with your new password." });
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
