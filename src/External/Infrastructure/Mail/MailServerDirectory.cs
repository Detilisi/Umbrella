using FluentResults;
using MailKit.Security;

namespace Umbrella.Infrastructure.Mail;

internal sealed record MailServer(string Host, int Port, SecureSocketOptions Security);

/// <summary>Maps supported email providers to their IMAP and SMTP endpoints.</summary>
internal static class MailServerDirectory
{
    private static readonly Dictionary<string, (MailServer Imap, MailServer Smtp)> Providers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["gmail.com"] = (new("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect),
                         new("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect)),
        ["yahoo.com"] = (new("imap.mail.yahoo.com", 993, SecureSocketOptions.SslOnConnect),
                         new("smtp.mail.yahoo.com", 587, SecureSocketOptions.StartTls)),
        ["outlook.com"] = (new("outlook.office365.com", 993, SecureSocketOptions.SslOnConnect),
                           new("smtp.office365.com", 587, SecureSocketOptions.StartTls)),
        ["office365.com"] = (new("outlook.office365.com", 993, SecureSocketOptions.SslOnConnect),
                             new("smtp.office365.com", 587, SecureSocketOptions.StartTls)),
    };

    public static Result<MailServer> Imap(string emailAddress) => Find(emailAddress, provider => provider.Imap);

    public static Result<MailServer> Smtp(string emailAddress) => Find(emailAddress, provider => provider.Smtp);

    private static Result<MailServer> Find(string emailAddress, Func<(MailServer Imap, MailServer Smtp), MailServer> select)
    {
        var domain = emailAddress[(emailAddress.LastIndexOf('@') + 1)..];
        return Providers.TryGetValue(domain, out var provider)
            ? Result.Ok(select(provider))
            : Result.Fail<MailServer>($"The email provider for '{domain}' is not supported.");
    }
}
