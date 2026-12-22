using FluentResults;
using Umbrella.Domain.Common;

namespace Umbrella.Domain.Users;

/// <summary>The single mail account registered on this device.</summary>
public sealed class UserAccount : Entity
{
    private UserAccount() { }

    public string EmailAddress { get; private set; } = string.Empty;

    /// <summary>The mail password, protected by the platform (never stored in plain text).</summary>
    public string ProtectedPassword { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public static Result<UserAccount> Create(string emailAddress, string protectedPassword)
    {
        if (!EmailAddressRules.IsValid(emailAddress))
            return Result.Fail<UserAccount>("Enter a valid email address.");

        if (string.IsNullOrWhiteSpace(protectedPassword))
            return Result.Fail<UserAccount>("A password is required.");

        var normalized = EmailAddressRules.Normalize(emailAddress);
        return Result.Ok(new UserAccount
        {
            EmailAddress = normalized,
            ProtectedPassword = protectedPassword,
            DisplayName = normalized,
        });
    }
}
