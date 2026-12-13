using eTeren.Model.Constants;
using eTeren.Model.Messages;
using eTeren.Services.Messaging;
using eTeren.Worker.Email;

namespace eTeren.Worker.Consumers;

public sealed class EmailConsumer(
    RabbitMqConnection connection,
    SmtpEmailSender emailSender,
    ILogger<EmailConsumer> logger)
    : MessageConsumer<EmailRequested>(connection, logger)
{
    protected override string QueueName => QueueNames.EmailRequested;

    protected override async Task HandleAsync(EmailRequested message, CancellationToken cancellationToken)
    {
        await emailSender.SendAsync(message, cancellationToken);
        Logger.LogInformation("E-mail \"{Subject}\" sent", message.Subject);
    }
}
