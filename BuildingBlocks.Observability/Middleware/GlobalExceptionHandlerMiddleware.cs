using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using CommonExceptions = eSense.PlatformX.BuildingBlocks.Common.Exceptions;

namespace eSense.PlatformX.BuildingBlocks.Observability.Middleware;

/// <summary>
/// ASP.NET Core middleware that catches all unhandled exceptions and maps them
/// to a standardised JSON error response with the appropriate HTTP status code.
/// </summary>
public sealed class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorCode, message, errors) = MapException(exception);

        // Log server-side errors at Error level; client errors at Warning.
        if (statusCode >= 500)
            _logger.LogError(exception, "Unhandled exception: {ErrorCode} — {Message}", errorCode, message);
        else
            _logger.LogWarning(exception, "Handled exception: {ErrorCode} — {Message}", errorCode, message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new ErrorResponse(errorCode, message, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private static (int StatusCode, string ErrorCode, string Message, IReadOnlyDictionary<string, string[]>? Errors)
        MapException(Exception exception)
    {
        return exception switch
        {
            // HTTP 400 — Validation failure
            CommonExceptions.ValidationException ex =>
                ((int)HttpStatusCode.BadRequest, ex.ErrorCode, ex.Message, ex.Errors),

            // HTTP 404 — Resource not found
            CommonExceptions.NotFoundException ex =>
                ((int)HttpStatusCode.NotFound, ex.ErrorCode, ex.Message, null),

            // HTTP 403 — Forbidden / access denied
            CommonExceptions.UnauthorizedException ex =>
                ((int)HttpStatusCode.Forbidden, ex.ErrorCode, ex.Message, null),

            // HTTP 422 — Business rule violation
            CommonExceptions.BusinessException ex =>
                ((int)HttpStatusCode.UnprocessableEntity, ex.ErrorCode, ex.Message, null),

            // HTTP 500 — Catch-all for unexpected exceptions
            _ =>
                ((int)HttpStatusCode.InternalServerError, "INTERNAL_SERVER_ERROR",
                    "An unexpected error occurred. Please try again later.", null)
        };
    }
}

/// <summary>
/// The standardised JSON error response body returned for all unhandled exceptions.
/// </summary>
internal sealed record ErrorResponse(
    string ErrorCode,
    string Message,
    IReadOnlyDictionary<string, string[]>? Errors = null);
