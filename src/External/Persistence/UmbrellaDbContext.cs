using Microsoft.EntityFrameworkCore;
using Umbrella.Domain.Contacts;
using Umbrella.Domain.Mail;
using Umbrella.Domain.Users;

namespace Umbrella.Persistence;

public sealed class UmbrellaDbContext(DbContextOptions<UmbrellaDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<EmailMessage> Emails => Set<EmailMessage>();
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UmbrellaDbContext).Assembly);
    }
}
