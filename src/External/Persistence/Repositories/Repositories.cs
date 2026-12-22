using Microsoft.EntityFrameworkCore;
using Umbrella.Application.Abstractions;
using Umbrella.Domain.Contacts;
using Umbrella.Domain.Mail;
using Umbrella.Domain.Users;

namespace Umbrella.Persistence.Repositories;

// Each operation opens its own short-lived context so the singleton repositories are safe to share.

internal sealed class UserRepository(IDbContextFactory<UmbrellaDbContext> factory) : IUserRepository
{
    public async Task<UserAccount?> GetFirstAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Users.AsNoTracking().OrderBy(u => u.Id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(UserAccount account, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        db.Users.Add(account);
        await db.SaveChangesAsync(cancellationToken);
    }
}

internal sealed class EmailRepository(IDbContextFactory<UmbrellaDbContext> factory) : IEmailRepository
{
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Emails.CountAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string subject, DateTime sentAtUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Emails.AnyAsync(e => e.Subject == subject && e.SentAtUtc == sentAtUtc, cancellationToken);
    }

    public async Task<IReadOnlyList<EmailMessage>> GetInboxAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Emails.AsNoTracking()
            .OrderByDescending(e => e.SentAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<EmailMessage?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Emails.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<EmailMessage> messages, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        db.Emails.AddRange(messages);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var message = await db.Emails.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (message is null) return;

        message.MarkAsRead();
        await db.SaveChangesAsync(cancellationToken);
    }
}

internal sealed class ContactRepository(IDbContextFactory<UmbrellaDbContext> factory) : IContactRepository
{
    public async Task<IReadOnlyList<Contact>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Contacts.AsNoTracking().OrderBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        db.Contacts.Add(contact);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await db.Contacts.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken);
    }
}
