namespace NotificationService.Domain.Entities;

public class EmailTemplate
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string TemplateKey { get; private set; } = default!;
    public string Subject { get; private set; } = default!;
    public string HtmlBody { get; private set; } = default!;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private EmailTemplate() { }

    public static EmailTemplate Create(string templateKey, string subject, string htmlBody)
    {
        return new EmailTemplate
        {
            TemplateKey = templateKey,
            Subject = subject,
            HtmlBody = htmlBody
        };
    }

    public string Render(Dictionary<string, string> placeholders)
    {
        var body = HtmlBody;
        foreach (var placeholder in placeholders)
            body = body.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
        return body;
    }
}