using System.Data;
using Microsoft.Data.SqlClient;

namespace Cursos.API.Data;

public interface IFabricaConexiones
{
    IDbConnection Crear();
}

public class FabricaConexiones(IConfiguration configuration) : IFabricaConexiones
{
    private readonly string _cadena = configuration.GetConnectionString("CursosDb")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'CursosDb'.");

    public IDbConnection Crear() => new SqlConnection(_cadena);
}
