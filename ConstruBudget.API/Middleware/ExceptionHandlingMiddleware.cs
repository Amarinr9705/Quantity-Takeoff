using ConstruBudget.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ConstruBudget.API.Middleware;

/// <summary>
/// Middleware global que atrapa todas las excepciones y devuelve un JSON de error
/// consistente. DomainException -> 400, NotFoundException -> 404, resto -> 500.
/// </summary>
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
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, message) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            DomainException => (StatusCodes.Status400BadRequest, ex.Message),
            DbUpdateException => (StatusCodes.Status409Conflict,
                "No se pudo completar la operación: viola una restricción de integridad " +
                "(por ejemplo, el registro está en uso o un valor único ya existe)."),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado en el servidor.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(ex, "Error no controlado.");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;

        var payload = JsonSerializer.Serialize(new
        {
            status,
            error = message
        });

        await context.Response.WriteAsync(payload);
    }
}
