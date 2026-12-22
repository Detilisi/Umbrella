using System.Security.Cryptography;
using System.Text;
using FluentResults;
using Umbrella.Application.Abstractions;
using Umbrella.Application.Mail;
using Umbrella.Application.Sessions;
using Umbrella.Domain.Users;

namespace Umbrella.Application.Accounts;

public sealed class AccountService(
    IUserRepository users,
    IMailReceiver mailReceiver,
    ISecretProtector secretProtector,
    ISessionService session)
{
    /// <summary>True when an account is stored on this device. Does not sign in.</summary>
    public async Task<bool> HasAccountAsync(CancellationToken cancellationToken = default) =>
        await users.GetFirstAsync(cancellationToken) is not null;

    /// <summary>Verifies the credentials with the mail server, then stores the account.</summary>
    public async Task<Result<UserAccount>> RegisterAsync(string emailAddress, string password, CancellationToken cancellationToken = default)
    {
        var passwordCheck = PasswordRules.Validate(password);
        if (passwordCheck.IsFailed) return Result.Fail<UserAccount>(passwordCheck.Errors);

        if (await users.GetFirstAsync(cancellationToken) is not null)
            return Result.Fail<UserAccount>("An account is already registered on this device. Sign in instead.");

        var verify = await mailReceiver.VerifyAsync(new MailCredentials(emailAddress, password), cancellationToken);
        if (verify.IsFailed) return Result.Fail<UserAccount>(verify.Errors);

        var account = UserAccount.Create(emailAddress, secretProtector.Protect(password));
        if (account.IsFailed) return account;

        await users.AddAsync(account.Value, cancellationToken);
        session.SignIn(account.Value);
        return account;
    }

    /// <summary>Signs in to the registered account after checking the password matches the stored one.</summary>
    public async Task<Result<UserAccount>> SignInAsync(string emailAddress, string password, CancellationToken cancellationToken = default)
    {
        var account = await users.GetFirstAsync(cancellationToken);
        if (account is null || !string.Equals(account.EmailAddress, emailAddress.Trim(), StringComparison.OrdinalIgnoreCase))
            return Result.Fail<UserAccount>("No account was found for that email address.");

        var stored = Encoding.UTF8.GetBytes(secretProtector.Unprotect(account.ProtectedPassword));
        var supplied = Encoding.UTF8.GetBytes(password);
        if (!CryptographicOperations.FixedTimeEquals(stored, supplied))
            return Result.Fail<UserAccount>("The password is incorrect.");

        session.SignIn(account);
        return Result.Ok(account);
    }

    /// <summary>Restores the session when the app starts and an account already exists.</summary>
    public async Task<Result> TryRestoreSessionAsync(CancellationToken cancellationToken = default)
    {
        if (session.IsSignedIn) return Result.Ok();

        var account = await users.GetFirstAsync(cancellationToken);
        if (account is null) return Result.Fail("No account is registered.");

        session.SignIn(account);
        return Result.Ok();
    }

    public void SignOut() => session.SignOut();

    /// <summary>Returns the credentials of the signed-in account, decrypting the stored password.</summary>
    internal Result<MailCredentials> GetCurrentCredentials()
    {
        var user = session.CurrentUser;
        if (user is null) return Result.Fail<MailCredentials>("Sign in first.");

        return Result.Ok(new MailCredentials(user.EmailAddress, secretProtector.Unprotect(user.ProtectedPassword)));
    }
}
