using System.Data;
using Dapper;
using Estudiantes.API.Data;
using Estudiantes.API.Errores;
using Estudiantes.API.Models;
using Microsoft.Data.SqlClient;

namespace Estudiantes.API.Repositories;

public interface IEstudianteRepository
{
    Task<(IReadOnlyList<Estudiante> Elementos, int Total)> ListarAsync(string? busqueda, int pagina, int tamanoPagina);
    Task<Estudiante?> ObtenerPorIdAsync(int id);
    Task<Estudiante> RegistrarAsync(Estudiante estudiante);
    Task<Estudiante> ActualizarAsync(Estudiante estudiante);
    Task EliminarAsync(int id);
}

/// <summary>
/// Acceso a datos. Toda la lógica SQL vive en procedimientos almacenados;
/// aquí solo se invocan y se traducen sus errores.
/// </summary>
public class EstudianteRepository(IFabricaConexiones fabrica) : IEstudianteRepository
{
    // Errores lanzados con THROW desde los procedimientos (ver database/estudiantes/02_procedimientos.sql)
    private const int ErrorNoExiste = 50404;
    private const int ErrorDuplicado = 50409;
    // Violaciones de UNIQUE por si dos solicitudes llegan al mismo tiempo
    private static readonly int[] ErroresUnicidad = [2627, 2601];

    public async Task<(IReadOnlyList<Estudiante> Elementos, int Total)> ListarAsync(string? busqueda, int pagina, int tamanoPagina)
    {
        using var cn = fabrica.Crear();
        var filas = (await cn.QueryAsync<Estudiante>(
            "dbo.usp_Estudiante_Listar",
            new { Busqueda = busqueda, Pagina = pagina, TamanoPagina = tamanoPagina },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = filas.Count > 0 ? filas[0].TotalRegistros : 0;
        return (filas, total);
    }

    public async Task<Estudiante?> ObtenerPorIdAsync(int id)
    {
        using var cn = fabrica.Crear();
        return await cn.QuerySingleOrDefaultAsync<Estudiante>(
            "dbo.usp_Estudiante_ObtenerPorId", new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public Task<Estudiante> RegistrarAsync(Estudiante e) => EjecutarAsync(cn => cn.QuerySingleAsync<Estudiante>(
        "dbo.usp_Estudiante_Registrar",
        new { e.Codigo, e.Nombres, e.Apellidos, e.Correo, e.Carrera },
        commandType: CommandType.StoredProcedure));

    public Task<Estudiante> ActualizarAsync(Estudiante e) => EjecutarAsync(cn => cn.QuerySingleAsync<Estudiante>(
        "dbo.usp_Estudiante_Actualizar",
        new { e.Id, e.Codigo, e.Nombres, e.Apellidos, e.Correo, e.Carrera },
        commandType: CommandType.StoredProcedure));

    public Task EliminarAsync(int id) => EjecutarAsync(cn => cn.ExecuteAsync(
        "dbo.usp_Estudiante_Eliminar", new { Id = id },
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
            throw new ConflictoException("El código o el correo ya están registrados.");
        }
    }
}
