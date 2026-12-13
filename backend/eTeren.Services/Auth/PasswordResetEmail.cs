using eTeren.Model.Messages;

namespace eTeren.Services.Auth;

public static class PasswordResetEmail
{
    private const string Subject = "eTeren password reset code";

    public static EmailRequested Create(string to, string firstName, string code, int validMinutes) => new(to, Subject,
        $"""
        Hello {firstName},

        Your eTeren password reset code is: {code}

        The code is valid for {validMinutes} minutes and can be used once. If you did not request it, ignore this e-mail; your password stays the same.

        eTeren
        """);
}
