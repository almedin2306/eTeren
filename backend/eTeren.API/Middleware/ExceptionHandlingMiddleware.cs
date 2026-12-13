using System.Text.Json;
using eTeren.API.Errors;
using eTeren.Model.Exceptions;

namespace eTeren.API.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private const string UnexpectedErrorMessage = "An unexpected error occurred. Please try again later.";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client closed the connection, so the work was cancelled and nobody reads the response.
            logger.LogInformation("Client closed the request {Method} {Path}, trace {TraceId} ({ExceptionType}: {Message})",
                context.Request.Method, context.Request.Path, context.GetTraceId(), exception.GetType().Name,
                exception.Message);
        }
        catch (Exception exception) when (context.Response.HasStarted)
        {
            logger.LogError(exception, "Exception after the response started for {Method} {Path}, trace {TraceId}",
                context.Request.Method, context.Request.Path, context.GetTraceId());
            throw;
        }
        catch (Exception exception)
        {
            var (status, message) = exception switch
            {
                ValidationException => (StatusCodes.Status400BadRequest, ValidationErrorResponseFactory.ValidationMessage),
                BusinessException => (StatusCodes.Status400BadRequest, exception.Message),
                UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message),
                NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
                ServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, exception.Message),
                _ => (StatusCodes.Status500InternalServerError, UnexpectedErrorMessage),
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled exception for {Method} {Path}, trace {TraceId}",
                    context.Request.Method, context.Request.Path, context.GetTraceId());
            }
            else
            {
                logger.LogWarning("{ExceptionType} for {Method} {Path}, trace {TraceId}: {Message}",
                    exception.GetType().Name, context.Request.Method, context.Request.Path, context.GetTraceId(),
                    exception.Message);
            }

            await context.WriteErrorAsync(status, message, GetFieldErrors(exception));
        }
    }

    private static Dictionary<string, string[]>? GetFieldErrors(Exception exception) =>
        exception is ValidationException validation
            ? new Dictionary<string, string[]>
            {
                [JsonNamingPolicy.CamelCase.ConvertName(validation.Field)] = [validation.Message],
            }
            : null;
}
