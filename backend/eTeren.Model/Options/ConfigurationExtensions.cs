using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public static class ConfigurationExtensions
{
    public static string GetRequiredValue(this IConfiguration configuration, string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Environment variable '{key}' is missing. Add it to the .env file.");
        }

        return value;
    }

    public static int GetRequiredInt(this IConfiguration configuration, string key)
    {
        var value = configuration.GetRequiredValue(key);
        if (!int.TryParse(value, out var result))
        {
            throw new InvalidOperationException($"Environment variable '{key}' must be a whole number, but was '{value}'.");
        }

        return result;
    }

    public static bool GetRequiredBool(this IConfiguration configuration, string key)
    {
        var value = configuration.GetRequiredValue(key);
        if (!bool.TryParse(value, out var result))
        {
            throw new InvalidOperationException($"Environment variable '{key}' must be true or false, but was '{value}'.");
        }

        return result;
    }
}
