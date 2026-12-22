using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Umbrella.Domain.Contacts;
using Umbrella.Domain.Mail;
using Umbrella.Domain.Users;

namespace Umbrella.Persistence.Configurations;

internal sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.EmailAddress).HasMaxLength(320).IsRequired();
        builder.HasIndex(u => u.EmailAddress).IsUnique();
        builder.Property(u => u.ProtectedPassword).IsRequired();
        builder.Property(u => u.DisplayName).HasMaxLength(200).IsRequired();
    }
}

internal sealed class EmailMessageConfiguration : IEntityTypeConfiguration<EmailMessage>
{
    public void Configure(EntityTypeBuilder<EmailMessage> builder)
    {
        builder.ToTable("Emails");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SenderAddress).HasMaxLength(320).IsRequired();
        builder.Property(e => e.SenderName).HasMaxLength(320).IsRequired();
        builder.Property(e => e.RecipientAddress).HasMaxLength(320).IsRequired();
        builder.Property(e => e.Subject).HasMaxLength(EmailMessage.MaxSubjectLength).IsRequired();
        builder.Property(e => e.Body).HasMaxLength(EmailMessage.MaxBodyLength).IsRequired();
        builder.Property(e => e.SentAtUtc).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().IsRequired();
        builder.HasIndex(e => new { e.Subject, e.SentAtUtc });
        builder.HasIndex(e => e.SentAtUtc);
    }
}

internal sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.EmailAddress).HasMaxLength(320).IsRequired();
    }
}
