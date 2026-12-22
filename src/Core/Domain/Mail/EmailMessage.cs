using FluentResults;
using Umbrella.Domain.Common;

namespace Umbrella.Domain.Mail;

/// <summary>An email received into the local inbox cache.</summary>
public sealed class EmailMessage : Entity
{
    public const int MaxSubjectLength = 200;
    public const int MaxBodyLength = 50_000;

    private EmailMessage() { }

    public string SenderAddress { get; private set; } = string.Empty;
    public string SenderName { get; private set; } = string.Empty;
    public string RecipientAddress { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public DateTime SentAtUtc { get; private set; }
    public MailStatus Status { get; private set; } = MailStatus.Unread;

    public static Result<EmailMessage> Create(
        string senderAddress,
        string senderName,
        string recipientAddress,
        string subject,
        string body,
        DateTime sentAtUtc)
    {
        if (!EmailAddressRules.IsValid(senderAddress))
            return Result.Fail<EmailMessage>("The sender address is not valid.");
        if (!EmailAddressRules.IsValid(recipientAddress))
            return Result.Fail<EmailMessage>("The recipient address is not valid.");

        var content = ValidateContent(subject, body);
        if (content.IsFailed) return Result.Fail<EmailMessage>(content.Errors);

        return Result.Ok(new EmailMessage
        {
            SenderAddress = EmailAddressRules.Normalize(senderAddress),
            SenderName = string.IsNullOrWhiteSpace(senderName) ? senderAddress : senderName.Trim(),
            RecipientAddress = EmailAddressRules.Normalize(recipientAddress),
            Subject = subject,
            Body = body,
            SentAtUtc = DateTime.SpecifyKind(sentAtUtc, DateTimeKind.Utc),
        });
    }

    public void MarkAsRead() => Status = MailStatus.Read;

    /// <summary>Subject and body rules shared by received and outgoing mail.</summary>
    public static Result ValidateContent(string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(subject))
            return Result.Fail("The subject is required.");
        if (subject.Length > MaxSubjectLength || subject.Contains('\r') || subject.Contains('\n'))
            return Result.Fail($"The subject must be a single line of at most {MaxSubjectLength} characters.");
        if (string.IsNullOrWhiteSpace(body))
            return Result.Fail("The message body is required.");
        if (body.Length > MaxBodyLength)
            return Result.Fail($"The message body is longer than {MaxBodyLength} characters.");

        return Result.Ok();
    }
}
