using System.Data.Common;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Estudiantes.API.Data;

/// <summary>
/// Verifica que el servicio pueda conectarse a su base de datos.
/// </summary>
public class BaseDatosHealthCheck(IFabricaConexiones fabrica) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            using var conexion = (DbConnection)fabrica.Crear();
            await conexion.OpenAsync(ct);
            return HealthCheckResult.Healthy("Conexión a EstudiantesDB correcta.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("No hay conexión con EstudiantesDB.", ex);
        }
    }
}
