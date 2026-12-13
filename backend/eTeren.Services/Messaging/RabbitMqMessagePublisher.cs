using System.Text.Json;
using eTeren.Model.Exceptions;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace eTeren.Services.Messaging;

/// <summary>
/// Publishes a message as persistent JSON to a durable queue. Publisher confirmations are on, so the call
/// returns only after the broker has stored the message and throws if the broker refuses it.
/// A publisher works inside an HTTP request, so unlike a consumer it does not wait for the broker forever.
/// </summary>
public sealed class RabbitMqMessagePublisher(RabbitMqConnection connection, ILogger<RabbitMqMessagePublisher> logger)
    : IMessagePublisher
{
    private const string JsonContentType = "application/json";

    private static readonly TimeSpan BrokerTimeout = TimeSpan.FromSeconds(5);

    private static readonly CreateChannelOptions ConfirmedChannelOptions =
        new(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true);

    public Task EnsureAvailableAsync(CancellationToken cancellationToken) =>
        UseChannelAsync((_, _) => Task.CompletedTask, cancellationToken);

    public Task PublishAsync<TMessage>(string queueName, TMessage message, CancellationToken cancellationToken)
    {
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = JsonContentType,
            MessageId = Guid.NewGuid().ToString(),
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
        };
        var body = JsonSerializer.SerializeToUtf8Bytes(message, MessageSerializer.Options);

        return UseChannelAsync(async (channel, token) =>
        {
            await channel.DeclareDurableQueueAsync(queueName, token);
            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: queueName, mandatory: true,
                basicProperties: properties, body: body, cancellationToken: token);

            logger.LogInformation("Published message {MessageId} of type {MessageType} to queue {Queue}",
                properties.MessageId, typeof(TMessage).Name, queueName);
        }, cancellationToken);
    }

    private async Task UseChannelAsync(Func<IChannel, CancellationToken, Task> action, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(BrokerTimeout);
        try
        {
            var rabbitConnection = await connection.GetAsync(timeout.Token);
            await using var channel = await rabbitConnection.CreateChannelAsync(ConfirmedChannelOptions, timeout.Token);
            await action(channel, timeout.Token);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "RabbitMQ is not available for publishing");
            throw new ServiceUnavailableException("This action is temporarily unavailable. Try again in a few minutes.");
        }
    }
}
