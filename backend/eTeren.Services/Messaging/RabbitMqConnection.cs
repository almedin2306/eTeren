using eTeren.Model.Options;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace eTeren.Services.Messaging;

/// <summary>
/// The one RabbitMQ connection of a process (registered as a singleton). It is opened on first use and
/// retried until the broker is reachable; after that the client library recovers it automatically.
/// Channels are cheap and are created from it per publisher or consumer.
/// </summary>
public sealed class RabbitMqConnection(RabbitMqOptions options, ILogger<RabbitMqConnection> logger) : IAsyncDisposable
{
    private static readonly TimeSpan InitialRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private IConnection? _connection;

    public async Task<IConnection> GetAsync(CancellationToken cancellationToken)
    {
        if (_connection is not null)
        {
            return _connection;
        }

        await _connectLock.WaitAsync(cancellationToken);
        try
        {
            _connection ??= await ConnectWithRetryAsync(cancellationToken);
            return _connection;
        }
        finally
        {
            _connectLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            _connection.ConnectionShutdownAsync -= OnConnectionShutdownAsync;
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        _connectLock.Dispose();
    }

    private async Task<IConnection> ConnectWithRetryAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = options.Host,
            Port = options.Port,
            UserName = options.User,
            Password = options.Password,
            ClientProvidedName = AppDomain.CurrentDomain.FriendlyName,
        };

        var delay = InitialRetryDelay;
        while (true)
        {
            try
            {
                var connection = await factory.CreateConnectionAsync(cancellationToken);
                connection.ConnectionShutdownAsync += OnConnectionShutdownAsync;
                logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}", options.Host, options.Port);
                return connection;
            }
            catch (BrokerUnreachableException exception)
            {
                logger.LogWarning(exception, "RabbitMQ at {Host}:{Port} is not reachable. Retrying in {Delay} s",
                    options.Host, options.Port, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromTicks(Math.Min(delay.Ticks * 2, MaxRetryDelay.Ticks));
            }
        }
    }

    private Task OnConnectionShutdownAsync(object sender, ShutdownEventArgs args)
    {
        logger.LogWarning("RabbitMQ connection closed: {ReplyCode} {ReplyText}", args.ReplyCode, args.ReplyText);
        return Task.CompletedTask;
    }
}
