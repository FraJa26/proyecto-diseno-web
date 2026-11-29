using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Estudiantes.API.Errores;

/// <summary>
/// Convierte las excepciones en respuestas con formato ProblemDetails (RFC 7807),
/// así el cliente siempre recibe errores con la misma estructura.
/// </summary>
public class ManejadorGlobalErrores(
    IProblemDetailsService problemDetails,
    ILogger<ManejadorGlobalErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (estado, titulo, detalle) = exception switch
        {
            RecursoNoEncontradoException => (StatusCodes.Status404NotFound, "Recurso no encontrado", exception.Message),
            ConflictoException => (StatusCodes.Status409Conflict, "Conflicto con datos existentes", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error interno", "Ocurrió un error inesperado. Intente nuevamente más tarde.")
        };

        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Error no controlado en {Ruta}", context.Request.Path);

        context.Response.StatusCode = estado;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = estado,
                Title = titulo,
                Detail = detalle,
                Instance = context.Request.Path
            }
        });
    }
}
