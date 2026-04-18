using System.Net;
using System.Net.Mail;
using Backend.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Backend.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink)
    {
        var subject = "Reset your password";
        var safeName = System.Net.WebUtility.HtmlEncode(toName);
        var safeLink = System.Net.WebUtility.HtmlEncode(resetLink);
        var body =
            $"<p>Hi {safeName},</p>" +
            "<p>We received a request to reset your password. Click the link below to choose a new one (valid for 1 hour):</p>" +
            $"<p><a href=\"{safeLink}\">Reset your password</a></p>" +
            $"<p>Or paste this URL into your browser:<br><code>{safeLink}</code></p>" +
            "<p>If you didn't request this, you can safely ignore this email.</p>";

        var host = _configuration["Smtp:Host"];
        var fromAddress = _configuration["Smtp:From"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromAddress))
        {
            _logger.LogWarning(
                "[EmailService] SMTP not configured. Password reset link for {Email}: {ResetLink}",
                toEmail, resetLink);
            return;
        }

        var port = int.TryParse(_configuration["Smtp:Port"], out var p) ? p : 587;
        var username = _configuration["Smtp:Username"];
        var password = _configuration["Smtp:Password"];
        var enableSsl = !bool.TryParse(_configuration["Smtp:EnableSsl"], out var ssl) || ssl;

        using var client = new SmtpClient(host, port) { EnableSsl = enableSsl };
        if (!string.IsNullOrWhiteSpace(username))
            client.Credentials = new NetworkCredential(username, password);

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, "Password Reset"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true,
        };
        message.To.Add(new MailAddress(toEmail, toName));

        await client.SendMailAsync(message);
        _logger.LogInformation("Password reset email sent to {Email}", toEmail);
    }
}
