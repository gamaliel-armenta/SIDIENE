using System.Text.Json;
using SIDIENE.Domain.Exceptions;

namespace SIDIENE.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Error en {Path}", context.Request.Path);
            await HandleAsync(context, ex);
        }
    }

    private static async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, mensaje) = ex switch
        {
            KeyNotFoundException k     => (404, k.Message),
            UnauthorizedAccessException u => (401, u.Message),
            InvalidOperationException i => (400, i.Message),
            ArgumentException a        => (400, a.Message),
            _                          => (500, "Error interno del servidor")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            success = false,
            message = mensaje,
            status
        }));
    }
}