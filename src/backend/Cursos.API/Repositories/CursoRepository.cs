using System.Data;
using Dapper;
using Cursos.API.Data;
using Cursos.API.Errores;
using Cursos.API.Models;
using Microsoft.Data.SqlClient;

namespace Cursos.API.Repositories;

public interface ICursoRepository
{
    Task<(IReadOnlyList<Curso> Elementos, int Total)> ListarAsync(string? busqueda, int pagina, int tamanoPagina);
    Task<Curso?> ObtenerPorIdAsync(int id);
    Task<Curso> RegistrarAsync(Curso curso);
    Task<Curso> ActualizarAsync(Curso curso);
    Task EliminarAsync(int id);
}

/// <summary>
/// Acceso a datos mediante los procedimientos almacenados de CursosDB.
/// </summary>
public class CursoRepository(IFabricaConexiones fabrica) : ICursoRepository
{
    private const int ErrorNoExiste = 50404;
    private const int ErrorDuplicado = 50409;
    private static readonly int[] ErroresUnicidad = [2627, 2601];

    public async Task<(IReadOnlyList<Curso> Elementos, int Total)> ListarAsync(string? busqueda, int pagina, int tamanoPagina)
    {
        using var cn = fabrica.Crear();
        var filas = (await cn.QueryAsync<Curso>(
            "dbo.usp_Curso_Listar",
            new { Busqueda = busqueda, Pagina = pagina, TamanoPagina = tamanoPagina },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = filas.Count > 0 ? filas[0].TotalRegistros : 0;
        return (filas, total);
    }

    public async Task<Curso?> ObtenerPorIdAsync(int id)
    {
        using var cn = fabrica.Crear();
        return await cn.QuerySingleOrDefaultAsync<Curso>(
            "dbo.usp_Curso_ObtenerPorId", new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public Task<Curso> RegistrarAsync(Curso c) => EjecutarAsync(cn => cn.QuerySingleAsync<Curso>(
        "dbo.usp_Curso_Registrar",
        new { c.Codigo, c.Nombre, c.Creditos, c.Docente },
        commandType: CommandType.StoredProcedure));

    public Task<Curso> ActualizarAsync(Curso c) => EjecutarAsync(cn => cn.QuerySingleAsync<Curso>(
        "dbo.usp_Curso_Actualizar",
        new { c.Id, c.Codigo, c.Nombre, c.Creditos, c.Docente },
        commandType: CommandType.StoredProcedure));

    public Task EliminarAsync(int id) => EjecutarAsync(cn => cn.ExecuteAsync(
        "dbo.usp_Curso_Eliminar", new { Id = id },
        commandType: CommandType.StoredProcedure));

    private async Task<T> EjecutarAsync<T>(Func<IDbConnection, Task<T>> operacion)
    {
        try
        {
            using var cn = fabrica.Crear();
            return await operacion(cn);
        }
        catch (SqlException ex) when (ex.Number == ErrorNoExiste)
        {
            throw new RecursoNoEncontradoException(ex.Message);
        }
        catch (SqlException ex) when (ex.Number == ErrorDuplicado)
        {
            throw new ConflictoException(ex.Message);
        }
        catch (SqlException ex) when (ErroresUnicidad.Contains(ex.Number))
        {
            throw new ConflictoException("El código del curso ya está registrado.");
        }
    }
}
