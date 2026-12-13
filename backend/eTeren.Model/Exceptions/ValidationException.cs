namespace eTeren.Model.Exceptions;

// A rule checked in a service that belongs to one form field, so the client can show the message under that field.
public sealed class ValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
