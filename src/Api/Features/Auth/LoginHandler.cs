using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Extensions;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Auth;

public sealed class LoginHandler(OmedicallDbContext db, JwtTokenService tokens)
{
    public async Task<(bool Success, LoginResponse? Response, string? Error)> HandleAsync(LoginRequest req, CancellationToken ct = default)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return (false, null, "Credenciales inválidas.");

        // Check email verification status
        if (!user.EmailVerified)
            return (false, null, "Cuenta no verificada.");

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToArray();
        var (accessToken, expiresAt) = tokens.Create(user.Id, user.Email, roles);
        var response = new LoginResponse(accessToken, expiresAt, new UserDto(user.Id, user.Email, user.FullName, roles));
        return (true, response, null);
    }
}
