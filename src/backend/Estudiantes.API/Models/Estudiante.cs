namespace Estudiantes.API.Models;

/// <summary>
/// Representa una fila de la tabla dbo.Estudiante.
/// </summary>
public class Estudiante
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaActualizacion { get; set; }

    // Solo viene informado en el listado (COUNT(*) OVER()).
    public int TotalRegistros { get; set; }
}
