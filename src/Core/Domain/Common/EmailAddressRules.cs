using System.Text.RegularExpressions;

namespace Umbrella.Domain.Common;

public static partial class EmailAddressRules
{
    [GeneratedRegex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
    private static partial Regex Pattern();

    public static bool IsValid(string? address) =>
        !string.IsNullOrWhiteSpace(address) && Pattern().IsMatch(address.Trim());

    public static string Normalize(string address) => address.Trim().ToLowerInvariant();
}
