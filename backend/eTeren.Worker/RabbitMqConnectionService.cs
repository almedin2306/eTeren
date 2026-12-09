using eTeren.Model.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace eTeren.Worker;

public sealed class RabbitMqConnectionService(RabbitMqOptions options, ILogger<RabbitMqConnectionService> logger)
    : BackgroundService
{
    private static readonly TimeSpan InitialRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(30);

    private IConnection? _connection;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = options.Host,
            Port = options.Port,
            UserName = options.User,
            Password = options.Password,
            ClientProvidedName = "eTeren.Worker",
        };

        var delay = InitialRetryDelay;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                _connection.ConnectionShutdownAsync += OnConnectionShutdownAsync;
                logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}", options.Host, options.Port);
                return;
            }
            catch (BrokerUnreachableException exception)
            {
                logger.LogWarning("RabbitMQ at {Host}:{Port} is not reachable ({Reason}). Retrying in {Delay} s",
                    options.Host, options.Port, exception.Message, delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
                delay = TimeSpan.FromTicks(Math.Min(delay.Ticks * 2, MaxRetryDelay.Ticks));
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        if (_connection is not null)
        {
            _connection.ConnectionShutdownAsync -= OnConnectionShutdownAsync;
            await _connection.CloseAsync(cancellationToken);
            _connection.Dispose();
        }
    }

    private Task OnConnectionShutdownAsync(object sender, ShutdownEventArgs args)
    {
        logger.LogWarning("RabbitMQ connection closed: {ReplyCode} {ReplyText}", args.ReplyCode, args.ReplyText);
        return Task.CompletedTask;
    }
}
