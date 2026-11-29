namespace Cursos.API.Models;

/// <summary>
/// Representa una fila de la tabla dbo.Curso.
/// </summary>
public class Curso
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public byte Creditos { get; set; }
    public string Docente { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaActualizacion { get; set; }

    // Solo viene informado en el listado (COUNT(*) OVER()).
    public int TotalRegistros { get; set; }
}
