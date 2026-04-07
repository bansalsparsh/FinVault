using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Email;

public class ConsoleEmailSender : IEmailSender
{
    public Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
    {
        Console.WriteLine($"EMAIL TO: {toEmail}");
        Console.WriteLine($"SUBJECT: {subject}");
        Console.WriteLine($"BODY: {htmlBody}");
        return Task.CompletedTask;
    }
}