using FluentResults;
using Umbrella.Application.Abstractions;
using Umbrella.Domain.Contacts;

namespace Umbrella.Application.Contacts;

public sealed class ContactService(IContactRepository contacts)
{
    public Task<IReadOnlyList<Contact>> ListAsync(CancellationToken cancellationToken = default) =>
        contacts.ListAsync(cancellationToken);

    public async Task<Result<Contact>> SaveAsync(string name, string emailAddress, CancellationToken cancellationToken = default)
    {
        var contact = Contact.Create(name, emailAddress);
        if (contact.IsFailed) return contact;

        await contacts.AddAsync(contact.Value, cancellationToken);
        return contact;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        contacts.DeleteAsync(id, cancellationToken);
}
