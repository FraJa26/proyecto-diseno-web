using Cursos.API.Dtos;
using Cursos.API.Errores;
using Cursos.API.Models;
using Cursos.API.Repositories;
using Cursos.API.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Cursos.Tests.Unit;

public class CursoServiceTests
{
    private readonly ICursoRepository _repositorio = Substitute.For<ICursoRepository>();
    private readonly CursoService _servicio;

    public CursoServiceTests()
    {
        _servicio = new CursoService(_repositorio);
    }

    private static CursoSolicitud SolicitudValida() => new()
    {
        Codigo = " asuc09999 ",
        Nombre = " Programación Web ",
        Creditos = 4,
        Docente = " Laura Vidal "
    };

    [Fact]
    public async Task Registrar_normaliza_los_datos_antes_de_guardar()
    {
        _repositorio.RegistrarAsync(Arg.Any<Curso>())
            .Returns(c => { var curso = c.Arg<Curso>(); curso.Id = 1; return curso; });

        var resultado = await _servicio.RegistrarAsync(SolicitudValida());

        await _repositorio.Received(1).RegistrarAsync(Arg.Is<Curso>(c =>
            c.Codigo == "ASUC09999" &&
            c.Nombre == "Programación Web" &&
            c.Creditos == 4 &&
            c.Docente == "Laura Vidal"));
        Assert.Equal(4, resultado.Creditos);
    }

    [Fact]
    public async Task Obtener_lanza_404_si_el_curso_no_existe()
    {
        _repositorio.ObtenerPorIdAsync(42).Returns((Curso?)null);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ObtenerAsync(42));
    }

    [Fact]
    public async Task Obtener_devuelve_el_curso_cuando_existe()
    {
        _repositorio.ObtenerPorIdAsync(3).Returns(new Curso { Id = 3, Codigo = "ASUC01236", Creditos = 3 });

        var resultado = await _servicio.ObtenerAsync(3);

        Assert.Equal("ASUC01236", resultado.Codigo);
        Assert.Equal(3, resultado.Creditos);
    }

    [Theory]
    [InlineData(0, 10, 1, 10)]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 100, 1, 50)]
    [InlineData(4, 25, 4, 25)]
    public async Task Listar_corrige_los_limites_de_paginacion(int pagina, int tamano, int paginaEsperada, int tamanoEsperado)
    {
        _repositorio.ListarAsync(Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns((new List<Curso>(), 0));

        await _servicio.ListarAsync(new ParametrosListado { Pagina = pagina, TamanoPagina = tamano });

        await _repositorio.Received(1).ListarAsync(null, paginaEsperada, tamanoEsperado);
    }

    [Fact]
    public async Task Listar_sin_resultados_devuelve_cero_paginas()
    {
        _repositorio.ListarAsync(Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns((new List<Curso>(), 0));

        var resultado = await _servicio.ListarAsync(new ParametrosListado { Busqueda = "zzz" });

        Assert.Empty(resultado.Elementos);
        Assert.Equal(0, resultado.TotalPaginas);
    }

    [Fact]
    public async Task Eliminar_propaga_el_404_del_repositorio()
    {
        _repositorio.EliminarAsync(8).ThrowsAsync(new RecursoNoEncontradoException("El curso no existe."));

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.EliminarAsync(8));
    }
}
