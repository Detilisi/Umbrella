using FluentResults;
using Umbrella.Application.Mail;
using Umbrella.Domain.Mail;

namespace Umbrella.Application.Abstractions;

/// <summary>Reads mail from the provider's IMAP server.</summary>
public interface IMailReceiver
{
    /// <summary>Checks that the credentials can sign in to the provider.</summary>
    Task<Result> VerifyAsync(MailCredentials credentials, CancellationToken cancellationToken = default);

    /// <summary>Returns a page of inbox messages, skipping the newest <paramref name="skip"/> messages.</summary>
    Task<Result<IReadOnlyList<InboundMessage>>> FetchPageAsync(
        MailCredentials credentials,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}

/// <summary>Sends mail through the provider's SMTP server.</summary>
public interface IMailSender
{
    Task<Result> SendAsync(MailCredentials credentials, OutgoingEmail message, CancellationToken cancellationToken = default);
}

/// <summary>Protects secrets at rest using a platform mechanism.</summary>
public interface ISecretProtector
{
    string Protect(string plainText);
    string Unprotect(string protectedText);
}
