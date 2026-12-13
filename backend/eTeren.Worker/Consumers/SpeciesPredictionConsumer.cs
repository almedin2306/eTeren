using eTeren.Model.Constants;
using eTeren.Model.Messages;
using eTeren.Services.Files;
using eTeren.Services.Messaging;
using eTeren.Worker.Ml;

namespace eTeren.Worker.Consumers;

public sealed class SpeciesPredictionConsumer(
    RabbitMqConnection connection,
    SpeciesClassifier classifier,
    FileStorage fileStorage,
    ILogger<SpeciesPredictionConsumer> logger)
    : MessageConsumer<SpeciesPredictionRequested>(connection, logger)
{
    protected override string QueueName => QueueNames.SpeciesPredictionRequested;

    protected override async Task HandleAsync(SpeciesPredictionRequested message, CancellationToken cancellationToken)
    {
        var image = await File.ReadAllBytesAsync(fileStorage.GetFullPath(message.ImagePath), cancellationToken);
        var scores = classifier.Classify(image);

        Logger.LogInformation("Prediction for {ImagePath}: {Scores}", message.ImagePath,
            string.Join(", ", scores.Select(score => $"{score.ScientificName} {score.Probability:P1}")));
    }
}
