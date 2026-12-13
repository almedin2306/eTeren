namespace eTeren.Model.Exceptions;

public sealed class ServiceUnavailableException(string message) : Exception(message);
