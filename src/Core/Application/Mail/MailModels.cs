namespace Umbrella.Application.Mail;

/// <summary>Plain-text credentials, held only for the duration of one mail operation.</summary>
public sealed record MailCredentials(string EmailAddress, string Password);

/// <summary>A message as read from the server, before it is turned into a domain entity.</summary>
public sealed record InboundMessage(
    string SenderAddress,
    string SenderName,
    string Subject,
    string Body,
    DateTime SentAtUtc);
