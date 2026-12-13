using System.Diagnostics;
using eTeren.Model.Responses;

namespace eTeren.API.Errors;

/// <summary>Writes the standard error body; used by the exception middleware and by authentication.</summary>
public static class ErrorResponseExtensions
{
    public static string GetTraceId(this HttpContext context) => Activity.Current?.Id ?? context.TraceIdentifier;

    public static Task WriteErrorAsync(this HttpContext context, int status, string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
    {
        context.Response.StatusCode = status;

        // An endpoint may already have allowed caching of its answer (species images); that does not hold for an error.
        context.Response.Headers.CacheControl = "no-store";
        return context.Response.WriteAsJsonAsync(new ErrorResponse(status, message, context.GetTraceId(), errors));
    }
}
