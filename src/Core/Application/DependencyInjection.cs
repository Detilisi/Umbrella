using Microsoft.Extensions.DependencyInjection;
using Umbrella.Application.Accounts;
using Umbrella.Application.Contacts;
using Umbrella.Application.Mail;
using Umbrella.Application.Sessions;

namespace Umbrella.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<AccountService>();
        services.AddSingleton<MailService>();
        services.AddSingleton<ContactService>();

        return services;
    }
}
