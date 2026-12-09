namespace eTeren.Model.Responses;

public sealed record ErrorResponse(int Status, string Message, string TraceId);
