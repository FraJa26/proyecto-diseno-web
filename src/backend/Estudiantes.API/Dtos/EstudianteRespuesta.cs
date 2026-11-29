using Estudiantes.API.Models;

namespace Estudiantes.API.Dtos;

public record EstudianteRespuesta(
    int Id,
    string Codigo,
    string Nombres,
    string Apellidos,
    string Correo,
    string Carrera,
    DateTime FechaRegistro,
    DateTime? FechaActualizacion)
{
    public static EstudianteRespuesta DesdeModelo(Estudiante e) => new(
        e.Id, e.Codigo, e.Nombres, e.Apellidos, e.Correo, e.Carrera,
        e.FechaRegistro, e.FechaActualizacion);
}
