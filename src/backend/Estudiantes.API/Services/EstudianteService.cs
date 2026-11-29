using Estudiantes.API.Dtos;
using Estudiantes.API.Errores;
using Estudiantes.API.Models;
using Estudiantes.API.Repositories;

namespace Estudiantes.API.Services;

public interface IEstudianteService
{
    Task<ResultadoPaginado<EstudianteRespuesta>> ListarAsync(ParametrosListado parametros);
    Task<EstudianteRespuesta> ObtenerAsync(int id);
    Task<EstudianteRespuesta> RegistrarAsync(EstudianteSolicitud solicitud);
    Task<EstudianteRespuesta> ActualizarAsync(int id, EstudianteSolicitud solicitud);
    Task EliminarAsync(int id);
}

/// <summary>
/// Reglas de negocio del microservicio: normaliza los datos antes de guardarlos
/// y controla los límites de la paginación.
/// </summary>
public class EstudianteService(IEstudianteRepository repositorio) : IEstudianteService
{
    public async Task<ResultadoPaginado<EstudianteRespuesta>> ListarAsync(ParametrosListado parametros)
    {
        var pagina = Math.Max(1, parametros.Pagina);
        var tamano = Math.Clamp(parametros.TamanoPagina, 1, ParametrosListado.TamanoMaximo);
        var busqueda = string.IsNullOrWhiteSpace(parametros.Busqueda) ? null : parametros.Busqueda.Trim();

        var (elementos, total) = await repositorio.ListarAsync(busqueda, pagina, tamano);

        return new ResultadoPaginado<EstudianteRespuesta>(
            elementos.Select(EstudianteRespuesta.DesdeModelo).ToList(), pagina, tamano, total);
    }

    public async Task<EstudianteRespuesta> ObtenerAsync(int id)
    {
        var estudiante = await repositorio.ObtenerPorIdAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe un estudiante con id {id}.");

        return EstudianteRespuesta.DesdeModelo(estudiante);
    }

    public async Task<EstudianteRespuesta> RegistrarAsync(EstudianteSolicitud solicitud)
    {
        var creado = await repositorio.RegistrarAsync(Normalizar(solicitud));
        return EstudianteRespuesta.DesdeModelo(creado);
    }

    public async Task<EstudianteRespuesta> ActualizarAsync(int id, EstudianteSolicitud solicitud)
    {
        var estudiante = Normalizar(solicitud);
        estudiante.Id = id;

        var actualizado = await repositorio.ActualizarAsync(estudiante);
        return EstudianteRespuesta.DesdeModelo(actualizado);
    }

    public Task EliminarAsync(int id) => repositorio.EliminarAsync(id);

    // El código se guarda en mayúsculas y el correo en minúsculas para que
    // "u2023..." y "U2023..." no terminen siendo dos estudiantes distintos.
    internal static Estudiante Normalizar(EstudianteSolicitud s) => new()
    {
        Codigo = s.Codigo.Trim().ToUpperInvariant(),
        Nombres = s.Nombres.Trim(),
        Apellidos = s.Apellidos.Trim(),
        Correo = s.Correo.Trim().ToLowerInvariant(),
        Carrera = s.Carrera.Trim()
    };
}
