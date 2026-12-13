using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class FileStorageOptions
{
    public const string RootPathKey = "FILE_STORAGE_PATH";

    public required string RootPath { get; init; }

    public static FileStorageOptions FromConfiguration(IConfiguration configuration) => new()
    {
        RootPath = configuration.GetRequiredValue(RootPathKey),
    };
}
