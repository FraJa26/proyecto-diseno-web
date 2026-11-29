using System.ComponentModel.DataAnnotations;
using Estudiantes.API.Dtos;

namespace Estudiantes.Tests.Unit;

public class EstudianteSolicitudValidacionTests
{
    private static List<ValidationResult> Validar(EstudianteSolicitud s)
    {
        var errores = new List<ValidationResult>();
        Validator.TryValidateObject(s, new ValidationContext(s), errores, validateAllProperties: true);
        return errores;
    }

    private static EstudianteSolicitud Valida() => new()
    {
        Codigo = "U20240001",
        Nombres = "Luis",
        Apellidos = "Rojas",
        Correo = "luis.rojas@uxyz.edu.pe",
        Carrera = "Ingeniería Civil"
    };

    [Fact]
    public void Una_solicitud_completa_no_tiene_errores()
    {
        Assert.Empty(Validar(Valida()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("U1")]
    [InlineData("U2024-0001")]
    [InlineData("U2024000100")]
    public void Rechaza_codigos_invalidos(string codigo)
    {
        var s = Valida();
        s.Codigo = codigo;

        Assert.Contains(Validar(s), e => e.MemberNames.Contains(nameof(EstudianteSolicitud.Codigo)));
    }

    [Theory]
    [InlineData("sin-arroba")]
    [InlineData("")]
    public void Rechaza_correos_invalidos(string correo)
    {
        var s = Valida();
        s.Correo = correo;

        Assert.Contains(Validar(s), e => e.MemberNames.Contains(nameof(EstudianteSolicitud.Correo)));
    }

    [Fact]
    public void Exige_nombres_apellidos_y_carrera()
    {
        var s = Valida();
        s.Nombres = "";
        s.Apellidos = "";
        s.Carrera = "";

        var campos = Validar(s).SelectMany(e => e.MemberNames).ToList();

        Assert.Contains(nameof(EstudianteSolicitud.Nombres), campos);
        Assert.Contains(nameof(EstudianteSolicitud.Apellidos), campos);
        Assert.Contains(nameof(EstudianteSolicitud.Carrera), campos);
    }
}
