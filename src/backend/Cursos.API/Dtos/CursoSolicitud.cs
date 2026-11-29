using System.ComponentModel.DataAnnotations;

namespace Cursos.API.Dtos;

/// <summary>
/// Datos que se envían para registrar o actualizar un curso.
/// </summary>
public class CursoSolicitud
{
    /// <summary>Código del curso, por ejemplo ASUC01234.</summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [RegularExpression(@"^[A-Za-z0-9]{4,10}$", ErrorMessage = "El código debe tener entre 4 y 10 caracteres alfanuméricos.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Número de créditos, entre 1 y 10.</summary>
    [Range(1, 10, ErrorMessage = "Los créditos deben estar entre 1 y 10.")]
    public int Creditos { get; set; }

    [Required(ErrorMessage = "El docente es obligatorio.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre del docente debe tener entre 3 y 120 caracteres.")]
    public string Docente { get; set; } = string.Empty;
}
