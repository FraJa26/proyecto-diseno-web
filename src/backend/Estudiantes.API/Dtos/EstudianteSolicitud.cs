using System.ComponentModel.DataAnnotations;

namespace Estudiantes.API.Dtos;

/// <summary>
/// Datos que se envían para registrar o actualizar un estudiante.
/// </summary>
public class EstudianteSolicitud
{
    /// <summary>Código universitario, por ejemplo U20231001.</summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [RegularExpression(@"^[A-Za-z0-9]{4,10}$", ErrorMessage = "El código debe tener entre 4 y 10 caracteres alfanuméricos.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Los nombres deben tener entre 2 y 80 caracteres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 80 caracteres.")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(120, ErrorMessage = "El correo no puede superar los 120 caracteres.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La carrera es obligatoria.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "La carrera debe tener entre 3 y 100 caracteres.")]
    public string Carrera { get; set; } = string.Empty;
}
