using Cursos.API.Models;

namespace Cursos.API.Dtos;

public record CursoRespuesta(
    int Id,
    string Codigo,
    string Nombre,
    int Creditos,
    string Docente,
    DateTime FechaRegistro,
    DateTime? FechaActualizacion)
{
    public static CursoRespuesta DesdeModelo(Curso c) => new(
        c.Id, c.Codigo, c.Nombre, c.Creditos, c.Docente,
        c.FechaRegistro, c.FechaActualizacion);
}
