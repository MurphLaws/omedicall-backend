namespace Omedicall.Api.Services;

public interface IEmailSender
{
    Task SendEmailVerificationAsync(string to, string token, CancellationToken ct = default);
    Task SendPasswordResetAsync(string to, string token, CancellationToken ct = default);
}
