using System.Text.Json;
using EventManagement.Exceptions;
using EventManagement.DTOs;
using EventManagement.DTOs.Errors;

namespace EventManagement.Middlewares;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            var (status, code) = ex switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND"),
                BadRequestException => (StatusCodes.Status400BadRequest, "BAD_REQUEST"),
                ConflictException => (StatusCodes.Status409Conflict, "CONFLICT"),
                UnauthorizedException => (StatusCodes.Status401Unauthorized, "UNAUTHORIZED"),
                ForbiddenException => (StatusCodes.Status403Forbidden, "FORBIDDEN"),
                _ => (StatusCodes.Status500InternalServerError, "SERVER_ERROR")
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var payload = new ErrorResponse
            {
                Message = ex.Message,
                ErrorCode = code,
                StatusCode = status,
                Timestamp = DateTime.UtcNow
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
