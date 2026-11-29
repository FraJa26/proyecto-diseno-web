using System.Data;
using Microsoft.Data.SqlClient;

namespace Estudiantes.API.Data;

public interface IFabricaConexiones
{
    IDbConnection Crear();
}

public class FabricaConexiones(IConfiguration configuration) : IFabricaConexiones
{
    private readonly string _cadena = configuration.GetConnectionString("EstudiantesDb")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'EstudiantesDb'.");

    public IDbConnection Crear() => new SqlConnection(_cadena);
}
