namespace eTeren.Services.Messaging;

/// <summary>Both methods throw ServiceUnavailableException when the broker does not answer within a few seconds.</summary>
public interface IMessagePublisher
{
    Task EnsureAvailableAsync(CancellationToken cancellationToken);

    Task PublishAsync<TMessage>(string queueName, TMessage message, CancellationToken cancellationToken);
}
