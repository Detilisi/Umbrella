using FluentResults;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Umbrella.Application.Abstractions;
using Umbrella.Application.Mail;
using Umbrella.Domain.Mail;

namespace Umbrella.Infrastructure.Mail;

public sealed class SmtpMailSender : IMailSender
{
    public async Task<Result> SendAsync(MailCredentials credentials, OutgoingEmail message, CancellationToken cancellationToken = default)
    {
        var server = MailServerDirectory.Smtp(credentials.EmailAddress);
        if (server.IsFailed) return Result.Fail(server.Errors);

        try
        {
            using var mime = new MimeMessage();
            mime.From.Add(MailboxAddress.Parse(credentials.EmailAddress));
            mime.To.Add(MailboxAddress.Parse(message.RecipientAddress));
            mime.Subject = message.Subject;
            mime.Body = new TextPart("plain") { Text = message.Body };

            using var client = new SmtpClient();
            await client.ConnectAsync(server.Value.Host, server.Value.Port, server.Value.Security, cancellationToken);
            await client.AuthenticateAsync(credentials.EmailAddress, credentials.Password, cancellationToken);
            await client.SendAsync(FormatOptions.Default, new SendRequest(mime), cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);

            return Result.Ok();
        }
        catch (AuthenticationException)
        {
            return Result.Fail("Sign-in to the outgoing mail server failed.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Fail($"The email could not be sent: {ex.Message}");
        }
    }
}
