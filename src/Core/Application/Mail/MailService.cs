using FluentResults;
using Umbrella.Application.Abstractions;
using Umbrella.Application.Accounts;
using Umbrella.Domain.Mail;

namespace Umbrella.Application.Mail;

public sealed class MailService(
    IEmailRepository emails,
    IMailReceiver receiver,
    IMailSender sender,
    AccountService accounts)
{
    public const int SyncPageSize = 10;

    /// <summary>Downloads the next page of older inbox messages that are not yet stored locally.</summary>
    public async Task<Result<int>> SyncInboxAsync(CancellationToken cancellationToken = default)
    {
        var credentials = accounts.GetCurrentCredentials();
        if (credentials.IsFailed) return Result.Fail<int>(credentials.Errors);

        var alreadyStored = await emails.CountAsync(cancellationToken);
        var page = await receiver.FetchPageAsync(credentials.Value, alreadyStored, SyncPageSize, cancellationToken);
        if (page.IsFailed) return Result.Fail<int>(page.Errors);

        var toStore = new List<EmailMessage>();
        foreach (var inbound in page.Value)
        {
            var subject = Clean(inbound.Subject, EmailMessage.MaxSubjectLength, fallback: "No subject");
            if (await emails.ExistsAsync(subject, inbound.SentAtUtc, cancellationToken)) continue;

            var body = Clean(inbound.Body, EmailMessage.MaxBodyLength, fallback: "No message text.");
            var message = EmailMessage.Create(
                inbound.SenderAddress,
                inbound.SenderName,
                credentials.Value.EmailAddress,
                subject,
                body,
                inbound.SentAtUtc);

            // Messages whose sender address is not a valid email cannot be represented; skip them.
            if (message.IsSuccess) toStore.Add(message.Value);
        }

        await emails.AddRangeAsync(toStore, cancellationToken);
        return Result.Ok(toStore.Count);
    }

    public Task<IReadOnlyList<EmailMessage>> GetInboxAsync(CancellationToken cancellationToken = default) =>
        emails.GetInboxAsync(cancellationToken);

    public Task<EmailMessage?> GetAsync(int id, CancellationToken cancellationToken = default) =>
        emails.FindAsync(id, cancellationToken);

    public Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default) =>
        emails.MarkAsReadAsync(id, cancellationToken);

    public async Task<Result> SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        var outgoing = OutgoingEmail.Create(recipient, subject, body);
        if (outgoing.IsFailed) return Result.Fail(outgoing.Errors);

        var credentials = accounts.GetCurrentCredentials();
        if (credentials.IsFailed) return Result.Fail(credentials.Errors);

        return await sender.SendAsync(credentials.Value, outgoing.Value, cancellationToken);
    }

    /// <summary>Collapses line breaks, trims, applies the fallback for empty text and truncates to the limit.</summary>
    private static string Clean(string? text, int maxLength, string fallback)
    {
        var flattened = (text ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
        if (flattened.Length == 0) return fallback;
        return flattened.Length <= maxLength ? flattened : flattened[..maxLength];
    }
}
