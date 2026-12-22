using FluentResults;
using Umbrella.Domain.Common;

namespace Umbrella.Domain.Contacts;

public sealed class Contact : Entity
{
    private Contact() { }

    public string Name { get; private set; } = string.Empty;
    public string EmailAddress { get; private set; } = string.Empty;

    public static Result<Contact> Create(string name, string emailAddress)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Fail<Contact>("A contact name is required.");
        if (!EmailAddressRules.IsValid(emailAddress))
            return Result.Fail<Contact>("Enter a valid email address.");

        return Result.Ok(new Contact
        {
            Name = name.Trim(),
            EmailAddress = EmailAddressRules.Normalize(emailAddress),
        });
    }
}
