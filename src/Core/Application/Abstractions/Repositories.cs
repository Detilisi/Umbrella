using Umbrella.Domain.Contacts;
using Umbrella.Domain.Mail;
using Umbrella.Domain.Users;

namespace Umbrella.Application.Abstractions;

public interface IUserRepository
{
    Task<UserAccount?> GetFirstAsync(CancellationToken cancellationToken = default);
    Task AddAsync(UserAccount account, CancellationToken cancellationToken = default);
}

public interface IEmailRepository
{
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string subject, DateTime sentAtUtc, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailMessage>> GetInboxAsync(CancellationToken cancellationToken = default);
    Task<EmailMessage?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<EmailMessage> messages, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default);
}

public interface IContactRepository
{
    Task<IReadOnlyList<Contact>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Contact contact, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
