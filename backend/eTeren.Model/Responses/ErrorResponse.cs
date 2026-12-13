namespace eTeren.Model.Responses;

// Errors is filled only for validation: form field name in camelCase -> messages shown under that field.
public sealed record ErrorResponse(
    int Status,
    string Message,
    string TraceId,
    IReadOnlyDictionary<string, string[]>? Errors = null);
