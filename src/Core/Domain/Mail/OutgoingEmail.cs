using FluentResults;
using Umbrella.Domain.Common;

namespace Umbrella.Domain.Mail;

/// <summary>A composed email that has been validated and is ready to send.</summary>
public sealed record OutgoingEmail
{
    public required string RecipientAddress { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }

    public static Result<OutgoingEmail> Create(string recipientAddress, string subject, string body)
    {
        if (!EmailAddressRules.IsValid(recipientAddress))
            return Result.Fail<OutgoingEmail>("Enter a valid recipient address.");

        var content = EmailMessage.ValidateContent(subject, body);
        if (content.IsFailed) return Result.Fail<OutgoingEmail>(content.Errors);

        return Result.Ok(new OutgoingEmail
        {
            RecipientAddress = EmailAddressRules.Normalize(recipientAddress),
            Subject = subject.Trim(),
            Body = body,
        });
    }
}
