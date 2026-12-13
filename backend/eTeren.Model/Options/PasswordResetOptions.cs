using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class PasswordResetOptions
{
    public const string CodeMinutesKey = "PASSWORD_RESET_CODE_MINUTES";

    public required int CodeMinutes { get; init; }

    public static PasswordResetOptions FromConfiguration(IConfiguration configuration) => new()
    {
        CodeMinutes = configuration.GetRequiredInt(CodeMinutesKey),
    };
}
