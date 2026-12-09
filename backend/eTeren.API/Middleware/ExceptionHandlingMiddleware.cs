using System.Diagnostics;
using eTeren.Model.Exceptions;
using eTeren.Model.Responses;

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
        catch (Exception exception) when (context.Response.HasStarted)
        {
            logger.LogError(exception, "Exception after the response started for {Method} {Path}, trace {TraceId}",
                context.Request.Method, context.Request.Path, Activity.Current?.Id ?? context.TraceIdentifier);
            throw;
        }
        catch (Exception exception)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            var (status, message) = exception switch
            {
                BusinessException => (StatusCodes.Status400BadRequest, exception.Message),
                NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
                _ => (StatusCodes.Status500InternalServerError, UnexpectedErrorMessage),
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled exception for {Method} {Path}, trace {TraceId}",
                    context.Request.Method, context.Request.Path, traceId);
            }
            else
            {
                logger.LogWarning("{ExceptionType} for {Method} {Path}, trace {TraceId}: {Message}",
                    exception.GetType().Name, context.Request.Method, context.Request.Path, traceId, exception.Message);
            }

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ErrorResponse(status, message, traceId));
        }
    }
}
