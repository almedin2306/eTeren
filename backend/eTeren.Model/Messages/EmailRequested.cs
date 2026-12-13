namespace eTeren.Model.Messages;

public sealed record EmailRequested(string To, string Subject, string Body)
{
    // Consumers log a message that failed; the body may hold a reset code and must not reach the log.
    public override string ToString() => $"{nameof(EmailRequested)} to {To}: {Subject}";
}
