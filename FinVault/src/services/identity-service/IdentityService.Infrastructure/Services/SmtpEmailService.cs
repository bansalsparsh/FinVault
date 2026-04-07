using IdentityService.Domain.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace IdentityService.Infrastructure.Services;

public class SmtpEmailService(IConfiguration configuration) : IEmailService
{
    public async Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        var smtpConfig = configuration.GetSection("Smtp");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            smtpConfig["FromName"],
            smtpConfig["FromEmail"]));
        message.To.Add(new MailboxAddress("", toEmail));
        message.Subject = subject;

        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(
            smtpConfig["Host"],
            int.Parse(smtpConfig["Port"]!),
            SecureSocketOptions.StartTls, ct);

        await client.AuthenticateAsync(
            smtpConfig["Username"],
            smtpConfig["Password"], ct);

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }
}