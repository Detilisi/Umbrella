using FluentResults;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using Umbrella.Application.Abstractions;
using Umbrella.Application.Mail;

namespace Umbrella.Infrastructure.Mail;

public sealed class ImapMailReceiver : IMailReceiver
{
    private const string SignInFailed = "Sign-in failed. Check the email address and password.";

    public async Task<Result> VerifyAsync(MailCredentials credentials, CancellationToken cancellationToken = default)
    {
        var server = MailServerDirectory.Imap(credentials.EmailAddress);
        if (server.IsFailed) return Result.Fail(server.Errors);

        try
        {
            await using var client = new ImapClient();
            await ConnectAsync(client, server.Value, credentials, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);
            return Result.Ok();
        }
        catch (AuthenticationException)
        {
            return Result.Fail(SignInFailed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Fail($"Could not reach the mail server: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<InboundMessage>>> FetchPageAsync(
        MailCredentials credentials,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var server = MailServerDirectory.Imap(credentials.EmailAddress);
        if (server.IsFailed) return Result.Fail<IReadOnlyList<InboundMessage>>(server.Errors);

        try
        {
            await using var client = new ImapClient();
            await ConnectAsync(client, server.Value, credentials, cancellationToken);

            var inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            // UIDs are ascending (oldest first). Page backwards from the newest message, skipping `skip` of them.
            var uids = await inbox.SearchAsync(SearchQuery.All, cancellationToken);
            var end = uids.Count - skip;
            var start = Math.Max(0, end - take);

            var messages = new List<InboundMessage>();
            for (var index = end - 1; index >= start && end > 0; index--)
            {
                var mime = await inbox.GetMessageAsync(uids[index], cancellationToken);
                messages.Add(ToInbound(mime));
            }

            await client.DisconnectAsync(quit: true, cancellationToken);
            return Result.Ok<IReadOnlyList<InboundMessage>>(messages);
        }
        catch (AuthenticationException)
        {
            return Result.Fail<IReadOnlyList<InboundMessage>>(SignInFailed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Fail<IReadOnlyList<InboundMessage>>($"Could not read the inbox: {ex.Message}");
        }
    }

    private static async Task ConnectAsync(ImapClient client, MailServer server, MailCredentials credentials, CancellationToken cancellationToken)
    {
        await client.ConnectAsync(server.Host, server.Port, server.Security, cancellationToken);
        await client.AuthenticateAsync(credentials.EmailAddress, credentials.Password, cancellationToken);
    }

    private static InboundMessage ToInbound(MimeMessage mime)
    {
        var sender = mime.From.Mailboxes.FirstOrDefault();
        var address = sender?.Address ?? "no-reply@example.com";
        var name = string.IsNullOrWhiteSpace(sender?.Name) ? address : sender.Name;

        return new InboundMessage(
            SenderAddress: address,
            SenderName: name,
            Subject: mime.Subject ?? string.Empty,
            Body: mime.TextBody ?? string.Empty,
            SentAtUtc: mime.Date.UtcDateTime);
    }
}
