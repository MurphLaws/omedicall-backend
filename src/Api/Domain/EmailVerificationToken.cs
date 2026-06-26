namespace Omedicall.Api.Domain;

public sealed class EmailVerificationToken
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public required string Token { get; set; }
    public TokenType Type { get; set; } = TokenType.Verification;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UsedAt { get; set; }
}

public enum TokenType
{
    Verification = 0,
    PasswordReset = 1
}
