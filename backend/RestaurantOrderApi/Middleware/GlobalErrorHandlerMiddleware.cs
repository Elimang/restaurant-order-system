using System.Net;
using System.Text.Json;
using RestaurantOrderApi.Exceptions;

namespace RestaurantOrderApi.Middleware;

public class GlobalErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalErrorHandlerMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalErrorHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalErrorHandlerMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log at appropriate level based on exception type
            LogException(ex, context);

            await HandleExceptionAsync(context, ex);
        }
    }

    private void LogException(Exception exception, HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;

        switch (exception)
        {
            case NotFoundException:
                _logger.LogInformation("Resource not found: {Method} {Path} - {Message}",
                    method, path, exception.Message);
                break;

            case ValidationException:
                _logger.LogWarning("Validation failed: {Method} {Path} - {Message}",
                    method, path, exception.Message);
                break;

            case ConflictException:
                _logger.LogWarning("Conflict occurred: {Method} {Path} - {Message}",
                    method, path, exception.Message);
                break;

            case UnauthorizedException:
            case ForbiddenException:
                _logger.LogWarning("Authorization failed: {Method} {Path} - {Message}",
                    method, path, exception.Message);
                break;

            default:
                // Only log unexpected exceptions as errors
                _logger.LogError(exception, "Unexpected error occurred while processing request {Method} {Path}",
                    method, path);
                break;
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Map exception types to HTTP status codes
        var (statusCode, message) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            ValidationException => (HttpStatusCode.BadRequest, exception.Message),
            UnauthorizedException => (HttpStatusCode.Unauthorized, exception.Message),
            ForbiddenException => (HttpStatusCode.Forbidden, exception.Message),
            ConflictException => (HttpStatusCode.Conflict, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "An error occurred while processing your request.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            Message = message,
            Details = _environment.IsDevelopment() ? exception.Message : null,
            StackTrace = _environment.IsDevelopment() ? exception.StackTrace : null
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }

    private class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string? StackTrace { get; set; }
    }
}

public static class GlobalErrorHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalErrorHandlerMiddleware>();
    }
}
