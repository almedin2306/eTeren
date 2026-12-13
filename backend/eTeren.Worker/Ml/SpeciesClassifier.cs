using eTeren.Model.Ml;
using eTeren.Model.Options;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace eTeren.Worker.Ml;

/// <summary>
/// Loads the trained species model once (singleton) and returns the most probable species for an image.
/// The class names are read from the model itself, so the Worker has no hard-coded species list.
/// </summary>
public sealed class SpeciesClassifier : IDisposable
{
    private readonly PredictionEngine<SpeciesImageInput, SpeciesImageOutput> _engine;
    private readonly string[] _classNames;
    private readonly Lock _predictLock = new();

    public SpeciesClassifier(MlOptions options, ILogger<SpeciesClassifier> logger)
    {
        var mlContext = new MLContext();
        var model = mlContext.Model.Load(options.ModelPath, out _);
        _engine = mlContext.Model.CreatePredictionEngine<SpeciesImageInput, SpeciesImageOutput>(model);

        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        _engine.OutputSchema[SpeciesModelColumns.Score].GetSlotNames(ref slotNames);
        _classNames = slotNames.DenseValues().Select(name => name.ToString()).ToArray();

        logger.LogInformation("Loaded species model {ModelPath} with {ClassCount} classes: {Classes}",
            options.ModelPath, _classNames.Length, string.Join(", ", _classNames));
    }

    public IReadOnlyList<SpeciesScore> Classify(byte[] image)
    {
        SpeciesImageOutput output;
        // PredictionEngine is not thread-safe.
        lock (_predictLock)
        {
            output = _engine.Predict(new SpeciesImageInput { Image = image });
        }

        return output.Score
            .Select((probability, index) => new SpeciesScore(_classNames[index], probability))
            .OrderByDescending(score => score.Probability)
            .Take(SpeciesModelSettings.SuggestionCount)
            .ToList();
    }

    public void Dispose() => _engine.Dispose();
}
