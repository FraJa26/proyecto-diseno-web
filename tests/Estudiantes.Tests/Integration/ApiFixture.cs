using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Estudiantes.Tests.Integration;

/// <summary>
/// Prepara una base de datos exclusiva para las pruebas (EstudiantesDB_Pruebas),
/// ejecuta los mismos scripts que usa el proyecto y levanta la API en memoria.
///
/// Por defecto usa la instancia local .\SQLEXPRESS. En el pipeline de GitHub Actions
/// se cambia con la variable de entorno PRUEBAS_SQL_SERVIDOR.
/// </summary>
public class ApiFixture : IAsyncLifetime
{
    private const string BaseDatos = "EstudiantesDB_Pruebas";

    private static readonly string Servidor =
        Environment.GetEnvironmentVariable("PRUEBAS_SQL_SERVIDOR")
        ?? @"Server=.\SQLEXPRESS;Trusted_Connection=True;TrustServerCertificate=True";

    private WebApplicationFactory<Program> _factory = null!;

    public string CadenaConexion { get; } =
        new SqlConnectionStringBuilder(Servidor) { InitialCatalog = BaseDatos }.ConnectionString;

    public HttpClient Cliente { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await using (var master = new SqlConnection(Servidor))
        {
            await master.OpenAsync();
            await EjecutarAsync(master, $"IF DB_ID('{BaseDatos}') IS NULL CREATE DATABASE [{BaseDatos}];");
        }

        await using (var cn = new SqlConnection(CadenaConexion))
        {
            await cn.OpenAsync();
            var carpeta = Path.Combine(BuscarRaizRepositorio(), "database", "estudiantes");
            foreach (var archivo in new[] { "01_tablas.sql", "02_procedimientos.sql" })
                await EjecutarScriptAsync(cn, Path.Combine(carpeta, archivo));

            // Cada corrida empieza con la tabla vacía
            await EjecutarAsync(cn, "DELETE FROM dbo.Estudiante; DBCC CHECKIDENT ('dbo.Estudiante', RESEED, 0) WITH NO_INFOMSGS;");
        }

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Development");
            b.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:EstudiantesDb"] = CadenaConexion
            }));
        });

        Cliente = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Cliente.Dispose();
        await _factory.DisposeAsync();
    }

    private static async Task EjecutarScriptAsync(SqlConnection cn, string ruta)
    {
        var contenido = await File.ReadAllTextAsync(ruta);
        // sqlcmd separa lotes con GO; SqlClient no lo entiende, así que se divide aquí
        var lotes = Regex.Split(contenido, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        foreach (var lote in lotes.Where(l => !string.IsNullOrWhiteSpace(l)))
            await EjecutarAsync(cn, lote);
    }

    private static async Task EjecutarAsync(SqlConnection cn, string sql)
    {
        await using var cmd = new SqlCommand(sql, cn);
        await cmd.ExecuteNonQueryAsync();
    }

    private static string BuscarRaizRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "database")))
            dir = dir.Parent;

        return dir?.FullName ?? throw new DirectoryNotFoundException("No se encontró la carpeta 'database' del repositorio.");
    }
}

[CollectionDefinition(Nombre)]
public class ColeccionApi : ICollectionFixture<ApiFixture>
{
    public const string Nombre = "API de Estudiantes";
}
