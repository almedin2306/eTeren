using eTeren.Model.Responses;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Errors;

/// <summary>Turns failed request validation ([Required], [Range]...) into the standard error body.</summary>
public static class ValidationErrorResponseFactory
{
    public const string ValidationMessage = "Some fields are not valid. Check the messages and try again.";

    private const string WrongFormatMessage = "Enter a value in the correct format.";

    // The JSON reader reports a value it cannot read under its JSON path, for example "$.cityId".
    private const string JsonPathPrefix = "$";

    public static IActionResult Create(ActionContext context)
    {
        var failed = context.ModelState.Where(entry => entry.Value is { Errors.Count: > 0 }).ToList();
        var unreadable = failed.Where(entry => entry.Key.StartsWith(JsonPathPrefix, StringComparison.Ordinal)).ToList();

        // When the JSON cannot be read no field was validated, and the reader's own message names .NET types.
        var errors = unreadable.Count > 0
            ? unreadable.ToDictionary(entry => entry.Key.TrimStart('$', '.'), _ => new[] { WrongFormatMessage })
            : failed.ToDictionary(entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).Distinct().ToArray());

        return new BadRequestObjectResult(new ErrorResponse(StatusCodes.Status400BadRequest, ValidationMessage,
            context.HttpContext.GetTraceId(), errors));
    }
}
