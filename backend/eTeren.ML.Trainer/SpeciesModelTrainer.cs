using eTeren.Model.Ml;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace eTeren.ML.Trainer;

/// <summary>
/// Transfer learning: MobileNet V2, pre-trained on ImageNet, turns each photo into a feature vector and only the
/// last classification layer is trained for our species. Data split 70 % training, 15 % validation, 15 % test.
/// </summary>
public sealed class SpeciesModelTrainer
{
    private const int RandomSeed = 42;
    private const double HeldOutFraction = 0.30;
    private const double TestShareOfHeldOut = 0.50;

    private readonly MLContext _mlContext = new(seed: RandomSeed);

    public void Train(IReadOnlyList<SpeciesImageInput> images, string modelFile, string workspaceFolder)
    {
        var allData = _mlContext.Data.LoadFromEnumerable(images);
        var trainAndHeldOut = _mlContext.Data.TrainTestSplit(allData, HeldOutFraction, seed: RandomSeed);
        var validationAndTest = _mlContext.Data.TrainTestSplit(trainAndHeldOut.TestSet, TestShareOfHeldOut, seed: RandomSeed);

        var labelMapper = _mlContext.Transforms.Conversion
            .MapValueToKey(SpeciesModelColumns.LabelKey, SpeciesModelColumns.Label)
            .Fit(allData);
        var trainSet = labelMapper.Transform(trainAndHeldOut.TrainSet);
        var validationSet = labelMapper.Transform(validationAndTest.TrainSet);
        var testSet = labelMapper.Transform(validationAndTest.TestSet);

        Directory.CreateDirectory(workspaceFolder);
        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = SpeciesModelColumns.Image,
            LabelColumnName = SpeciesModelColumns.LabelKey,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            ValidationSet = validationSet,
            WorkspacePath = workspaceFolder,
            MetricsCallback = metrics => Console.WriteLine(metrics),
        };

        Console.WriteLine("Training...");
        var classifier = _mlContext.MulticlassClassification.Trainers.ImageClassification(options).Fit(trainSet);

        var metrics = _mlContext.MulticlassClassification.Evaluate(classifier.Transform(testSet),
            labelColumnName: SpeciesModelColumns.LabelKey, topKPredictionCount: SpeciesModelSettings.SuggestionCount);
        Console.WriteLine($"Test set: top-1 accuracy {metrics.MicroAccuracy:P1}, top-{SpeciesModelSettings.SuggestionCount} accuracy {metrics.TopKAccuracy:P1}");

        var model = labelMapper.Append(classifier);
        Directory.CreateDirectory(Path.GetDirectoryName(modelFile)!);
        _mlContext.Model.Save(model, allData.Schema, modelFile);
        Console.WriteLine($"Model saved to {modelFile}");
    }
}
