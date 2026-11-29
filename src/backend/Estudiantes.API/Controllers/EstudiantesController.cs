using Estudiantes.API.Dtos;
using Estudiantes.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Estudiantes.API.Controllers;

[ApiController]
[Route("api/estudiantes")]
[Produces("application/json")]
public class EstudiantesController(IEstudianteService servicio) : ControllerBase
{
    /// <summary>Lista los estudiantes de forma paginada, con búsqueda opcional.</summary>
    [HttpGet]
    [ProducesResponseType<ResultadoPaginado<EstudianteRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResultadoPaginado<EstudianteRespuesta>>> Listar([FromQuery] ParametrosListado parametros)
        => Ok(await servicio.ListarAsync(parametros));

    /// <summary>Obtiene un estudiante por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EstudianteRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstudianteRespuesta>> Obtener(int id)
        => Ok(await servicio.ObtenerAsync(id));

    /// <summary>Registra un nuevo estudiante.</summary>
    [HttpPost]
    [ProducesResponseType<EstudianteRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstudianteRespuesta>> Registrar(EstudianteSolicitud solicitud)
    {
        var creado = await servicio.RegistrarAsync(solicitud);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    /// <summary>Actualiza todos los datos de un estudiante.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<EstudianteRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstudianteRespuesta>> Actualizar(int id, EstudianteSolicitud solicitud)
        => Ok(await servicio.ActualizarAsync(id, solicitud));

    /// <summary>Elimina un estudiante.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
