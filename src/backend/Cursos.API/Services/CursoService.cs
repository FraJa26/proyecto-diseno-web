using Cursos.API.Dtos;
using Cursos.API.Errores;
using Cursos.API.Models;
using Cursos.API.Repositories;

namespace Cursos.API.Services;

public interface ICursoService
{
    Task<ResultadoPaginado<CursoRespuesta>> ListarAsync(ParametrosListado parametros);
    Task<CursoRespuesta> ObtenerAsync(int id);
    Task<CursoRespuesta> RegistrarAsync(CursoSolicitud solicitud);
    Task<CursoRespuesta> ActualizarAsync(int id, CursoSolicitud solicitud);
    Task EliminarAsync(int id);
}

public class CursoService(ICursoRepository repositorio) : ICursoService
{
    public async Task<ResultadoPaginado<CursoRespuesta>> ListarAsync(ParametrosListado parametros)
    {
        var pagina = Math.Max(1, parametros.Pagina);
        var tamano = Math.Clamp(parametros.TamanoPagina, 1, ParametrosListado.TamanoMaximo);
        var busqueda = string.IsNullOrWhiteSpace(parametros.Busqueda) ? null : parametros.Busqueda.Trim();

        var (elementos, total) = await repositorio.ListarAsync(busqueda, pagina, tamano);

        return new ResultadoPaginado<CursoRespuesta>(
            elementos.Select(CursoRespuesta.DesdeModelo).ToList(), pagina, tamano, total);
    }

    public async Task<CursoRespuesta> ObtenerAsync(int id)
    {
        var curso = await repositorio.ObtenerPorIdAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe un curso con id {id}.");

        return CursoRespuesta.DesdeModelo(curso);
    }

    public async Task<CursoRespuesta> RegistrarAsync(CursoSolicitud solicitud)
    {
        var creado = await repositorio.RegistrarAsync(Normalizar(solicitud));
        return CursoRespuesta.DesdeModelo(creado);
    }

    public async Task<CursoRespuesta> ActualizarAsync(int id, CursoSolicitud solicitud)
    {
        var curso = Normalizar(solicitud);
        curso.Id = id;

        var actualizado = await repositorio.ActualizarAsync(curso);
        return CursoRespuesta.DesdeModelo(actualizado);
    }

    public Task EliminarAsync(int id) => repositorio.EliminarAsync(id);

    internal static Curso Normalizar(CursoSolicitud s) => new()
    {
        Codigo = s.Codigo.Trim().ToUpperInvariant(),
        Nombre = s.Nombre.Trim(),
        Creditos = (byte)s.Creditos,
        Docente = s.Docente.Trim()
    };
}
