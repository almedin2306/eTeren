using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace eTeren.Services.Messaging;

/// <summary>
/// Base class for one queue: takes one message at a time, deserialises it, calls <see cref="HandleAsync"/> and
/// acknowledges it. A failed attempt is retried after 1, 2, 4 and 8 seconds; after the last failure the reason
/// is logged and the message is removed so it cannot block the queue. A message that is not valid JSON or misses
/// a required value is removed at once, because retrying cannot fix it.
/// </summary>
public abstract class MessageConsumer<TMessage>(RabbitMqConnection connection, ILogger logger) : BackgroundService
    where TMessage : class
{
    private const ushort MessagesInFlight = 1;

    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4), TimeSpan.FromSeconds(8),
    ];

    private IChannel? _channel;
    private CancellationToken _stoppingToken;

    protected ILogger Logger { get; } = logger;

    protected abstract string QueueName { get; }

    protected abstract Task HandleAsync(TMessage message, CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _stoppingToken = stoppingToken;
        var rabbitConnection = await connection.GetAsync(stoppingToken);
        _channel = await rabbitConnection.CreateChannelAsync(cancellationToken: stoppingToken);
        await _channel.DeclareDurableQueueAsync(QueueName, stoppingToken);
        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: MessagesInFlight, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += OnReceivedAsync;
        await _channel.BasicConsumeAsync(QueueName, autoAck: false, consumer, stoppingToken);
        Logger.LogInformation("Listening on queue {Queue}", QueueName);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        if (_channel is not null)
        {
            await _channel.CloseAsync(cancellationToken);
            await _channel.DisposeAsync();
        }
    }

    private async Task OnReceivedAsync(object sender, BasicDeliverEventArgs args)
    {
        var channel = ((AsyncEventingBasicConsumer)sender).Channel;
        var messageId = args.BasicProperties.MessageId;

        TMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<TMessage>(args.Body.Span, MessageSerializer.Options);
        }
        catch (JsonException exception)
        {
            Logger.LogError(exception, "Message {MessageId} on queue {Queue} is not a valid {MessageType} and was removed",
                messageId, QueueName, typeof(TMessage).Name);
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: false, CancellationToken.None);
            return;
        }

        if (message is null)
        {
            Logger.LogError("Message {MessageId} on queue {Queue} is empty and was removed", messageId, QueueName);
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: false, CancellationToken.None);
            return;
        }

        try
        {
            await HandleWithRetryAsync(message, messageId);
            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, CancellationToken.None);
        }
        catch (OperationCanceledException) when (_stoppingToken.IsCancellationRequested)
        {
            Logger.LogInformation("Service is stopping; message {MessageId} stays on queue {Queue} for the next start",
                messageId, QueueName);
        }
    }

    private async Task HandleWithRetryAsync(TMessage message, string? messageId)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await HandleAsync(message, _stoppingToken);
                Logger.LogInformation("Message {MessageId} on queue {Queue} handled on attempt {Attempt}",
                    messageId, QueueName, attempt);
                return;
            }
            catch (Exception exception) when (!_stoppingToken.IsCancellationRequested)
            {
                if (attempt > RetryDelays.Length)
                {
                    Logger.LogError(exception,
                        "Message {MessageId} on queue {Queue} failed after {Attempts} attempts and was removed: {Message}",
                        messageId, QueueName, attempt, message);
                    return;
                }

                var delay = RetryDelays[attempt - 1];
                Logger.LogWarning("Message {MessageId} on queue {Queue} failed on attempt {Attempt} ({Reason}). Retrying in {Delay} s",
                    messageId, QueueName, attempt, exception.Message, delay.TotalSeconds);
                await Task.Delay(delay, _stoppingToken);
            }
        }
    }
}
