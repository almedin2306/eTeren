using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace eTeren.Services.Messaging;

/// <summary>
/// Publishes a message as persistent JSON to a durable queue. Publisher confirmations are on, so the call
/// returns only after the broker has stored the message and throws if the broker refuses it.
/// </summary>
public sealed class RabbitMqMessagePublisher(RabbitMqConnection connection, ILogger<RabbitMqMessagePublisher> logger)
    : IMessagePublisher
{
    private const string JsonContentType = "application/json";

    private static readonly CreateChannelOptions ConfirmedChannelOptions =
        new(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true);

    public async Task PublishAsync<TMessage>(string queueName, TMessage message, CancellationToken cancellationToken)
    {
        var rabbitConnection = await connection.GetAsync(cancellationToken);
        await using var channel = await rabbitConnection.CreateChannelAsync(ConfirmedChannelOptions, cancellationToken);
        await channel.DeclareDurableQueueAsync(queueName, cancellationToken);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = JsonContentType,
            MessageId = Guid.NewGuid().ToString(),
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
        };
        var body = JsonSerializer.SerializeToUtf8Bytes(message, MessageSerializer.Options);

        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: queueName, mandatory: true,
            basicProperties: properties, body: body, cancellationToken: cancellationToken);

        logger.LogInformation("Published message {MessageId} of type {MessageType} to queue {Queue}",
            properties.MessageId, typeof(TMessage).Name, queueName);
    }
}
