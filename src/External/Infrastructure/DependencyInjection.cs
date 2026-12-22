using Microsoft.Extensions.DependencyInjection;
using Umbrella.Application.Abstractions;
using Umbrella.Infrastructure.Mail;
using Umbrella.Infrastructure.Security;

namespace Umbrella.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IMailReceiver, ImapMailReceiver>();
        services.AddSingleton<IMailSender, SmtpMailSender>();
        services.AddSingleton<ISecretProtector, DpapiSecretProtector>();

        return services;
    }
}
