using Microsoft.Extensions.Configuration;

namespace eTeren.Model.Options;

public sealed class MlOptions
{
    public const string ModelPathKey = "ML_MODEL_PATH";

    public required string ModelPath { get; init; }

    public static MlOptions FromConfiguration(IConfiguration configuration) => new()
    {
        ModelPath = configuration.GetRequiredValue(ModelPathKey),
    };
}
