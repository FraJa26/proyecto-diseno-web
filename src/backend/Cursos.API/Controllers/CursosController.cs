using Cursos.API.Dtos;
using Cursos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cursos.API.Controllers;

[ApiController]
[Route("api/cursos")]
[Produces("application/json")]
public class CursosController(ICursoService servicio) : ControllerBase
{
    /// <summary>Lista los cursos de forma paginada, con búsqueda opcional.</summary>
    [HttpGet]
    [ProducesResponseType<ResultadoPaginado<CursoRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResultadoPaginado<CursoRespuesta>>> Listar([FromQuery] ParametrosListado parametros)
        => Ok(await servicio.ListarAsync(parametros));

    /// <summary>Obtiene un curso por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CursoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CursoRespuesta>> Obtener(int id)
        => Ok(await servicio.ObtenerAsync(id));

    /// <summary>Registra un nuevo curso.</summary>
    [HttpPost]
    [ProducesResponseType<CursoRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CursoRespuesta>> Registrar(CursoSolicitud solicitud)
    {
        var creado = await servicio.RegistrarAsync(solicitud);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    /// <summary>Actualiza todos los datos de un curso.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<CursoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CursoRespuesta>> Actualizar(int id, CursoSolicitud solicitud)
        => Ok(await servicio.ActualizarAsync(id, solicitud));

    /// <summary>Elimina un curso.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
