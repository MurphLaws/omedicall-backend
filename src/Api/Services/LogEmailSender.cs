using Microsoft.Extensions.Logging;

namespace Omedicall.Api.Services;

public sealed class LogEmailSender(ILogger<LogEmailSender> logger) : IEmailSender
{
    public Task SendEmailVerificationAsync(string to, string token, CancellationToken ct = default)
    {
        logger.LogInformation("Email verification token for {Email}: {Token}", to, token);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string to, string token, CancellationToken ct = default)
    {
        logger.LogInformation("Password reset token for {Email}: {Token}", to, token);
        return Task.CompletedTask;
    }
}
