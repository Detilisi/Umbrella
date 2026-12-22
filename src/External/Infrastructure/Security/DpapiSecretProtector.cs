using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using Umbrella.Application.Abstractions;

namespace Umbrella.Infrastructure.Security;

/// <summary>
/// Protects secrets with Windows DPAPI, bound to the current Windows user.
/// Values written by this class cannot be read by another user account or on another machine.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class DpapiSecretProtector : ISecretProtector
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Umbrella.MailSecret.v2");

    public string Protect(string plainText)
    {
        var bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(plainText), Entropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(bytes);
    }

    public string Unprotect(string protectedText)
    {
        var bytes = ProtectedData.Unprotect(Convert.FromBase64String(protectedText), Entropy, DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(bytes);
    }
}
