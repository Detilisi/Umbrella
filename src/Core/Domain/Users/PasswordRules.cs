using FluentResults;

namespace Umbrella.Domain.Users;

public static class PasswordRules
{
    public const int MinimumLength = 8;

    public static Result Validate(string? password) =>
        string.IsNullOrWhiteSpace(password)
            ? Result.Fail("A password is required.")
            : password.Length < MinimumLength
                ? Result.Fail($"The password must be at least {MinimumLength} characters.")
                : Result.Ok();
}
