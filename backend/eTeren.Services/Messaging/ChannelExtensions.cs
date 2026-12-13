using RabbitMQ.Client;

namespace eTeren.Services.Messaging;

public static class ChannelExtensions
{
    /// <summary>
    /// Declares a durable queue that survives a broker restart. The publisher and the consumer both call this
    /// with the same arguments, so whichever starts first creates the queue.
    /// </summary>
    public static Task<QueueDeclareOk> DeclareDurableQueueAsync(this IChannel channel, string queueName,
        CancellationToken cancellationToken) =>
        channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: cancellationToken);
}
