using Umbrella.Domain.Users;

namespace Umbrella.Application.Sessions;

public interface ISessionService
{
    UserAccount? CurrentUser { get; }
    bool IsSignedIn => CurrentUser is not null;
    void SignIn(UserAccount account);
    void SignOut();
}

/// <summary>Holds the signed-in account for the lifetime of the app process.</summary>
public sealed class SessionService : ISessionService
{
    private readonly object _gate = new();
    private UserAccount? _currentUser;

    public UserAccount? CurrentUser
    {
        get { lock (_gate) return _currentUser; }
    }

    public void SignIn(UserAccount account)
    {
        lock (_gate) _currentUser = account;
    }

    public void SignOut()
    {
        lock (_gate) _currentUser = null;
    }
}
