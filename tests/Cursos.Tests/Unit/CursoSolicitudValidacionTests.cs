using System.ComponentModel.DataAnnotations;
using Cursos.API.Dtos;

namespace Cursos.Tests.Unit;

public class CursoSolicitudValidacionTests
{
    private static List<ValidationResult> Validar(CursoSolicitud s)
    {
        var errores = new List<ValidationResult>();
        Validator.TryValidateObject(s, new ValidationContext(s), errores, validateAllProperties: true);
        return errores;
    }

    private static CursoSolicitud Valida() => new()
    {
        Codigo = "ASUC01240",
        Nombre = "Sistemas Operativos",
        Creditos = 3,
        Docente = "Raúl Mejía"
    };

    [Fact]
    public void Una_solicitud_completa_no_tiene_errores()
    {
        Assert.Empty(Validar(Valida()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    [InlineData(-1)]
    public void Rechaza_creditos_fuera_de_rango(int creditos)
    {
        var s = Valida();
        s.Creditos = creditos;

        Assert.Contains(Validar(s), e => e.MemberNames.Contains(nameof(CursoSolicitud.Creditos)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void Acepta_creditos_en_los_limites(int creditos)
    {
        var s = Valida();
        s.Creditos = creditos;

        Assert.Empty(Validar(s));
    }

    [Fact]
    public void Exige_codigo_nombre_y_docente()
    {
        var s = new CursoSolicitud { Creditos = 3 };

        var campos = Validar(s).SelectMany(e => e.MemberNames).ToList();

        Assert.Contains(nameof(CursoSolicitud.Codigo), campos);
        Assert.Contains(nameof(CursoSolicitud.Nombre), campos);
        Assert.Contains(nameof(CursoSolicitud.Docente), campos);
    }
}
