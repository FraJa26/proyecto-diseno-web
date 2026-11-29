using Estudiantes.API.Dtos;
using Estudiantes.API.Errores;
using Estudiantes.API.Models;
using Estudiantes.API.Repositories;
using Estudiantes.API.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Estudiantes.Tests.Unit;

public class EstudianteServiceTests
{
    private readonly IEstudianteRepository _repositorio = Substitute.For<IEstudianteRepository>();
    private readonly EstudianteService _servicio;

    public EstudianteServiceTests()
    {
        _servicio = new EstudianteService(_repositorio);
    }

    private static EstudianteSolicitud SolicitudValida() => new()
    {
        Codigo = "  u20240001 ",
        Nombres = " María José ",
        Apellidos = " Paredes Lima ",
        Correo = " Maria.Paredes@UXYZ.edu.pe ",
        Carrera = " Ingeniería de Sistemas "
    };

    [Fact]
    public async Task Registrar_normaliza_los_datos_antes_de_guardar()
    {
        _repositorio.RegistrarAsync(Arg.Any<Estudiante>())
            .Returns(c => { var e = c.Arg<Estudiante>(); e.Id = 1; return e; });

        var resultado = await _servicio.RegistrarAsync(SolicitudValida());

        await _repositorio.Received(1).RegistrarAsync(Arg.Is<Estudiante>(e =>
            e.Codigo == "U20240001" &&
            e.Nombres == "María José" &&
            e.Apellidos == "Paredes Lima" &&
            e.Correo == "maria.paredes@uxyz.edu.pe" &&
            e.Carrera == "Ingeniería de Sistemas"));
        Assert.Equal(1, resultado.Id);
    }

    [Fact]
    public async Task Obtener_lanza_404_si_el_estudiante_no_existe()
    {
        _repositorio.ObtenerPorIdAsync(99).Returns((Estudiante?)null);

        var ex = await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ObtenerAsync(99));
        Assert.Contains("99", ex.Message);
    }

    [Fact]
    public async Task Obtener_devuelve_el_estudiante_cuando_existe()
    {
        _repositorio.ObtenerPorIdAsync(5).Returns(new Estudiante { Id = 5, Codigo = "U20230005", Nombres = "Ana" });

        var resultado = await _servicio.ObtenerAsync(5);

        Assert.Equal(5, resultado.Id);
        Assert.Equal("U20230005", resultado.Codigo);
    }

    [Theory]
    [InlineData(0, 10, 1, 10)]     // página inválida -> 1
    [InlineData(-3, 10, 1, 10)]
    [InlineData(2, 0, 2, 1)]       // tamaño mínimo 1
    [InlineData(1, 500, 1, 50)]    // tamaño máximo 50
    [InlineData(3, 20, 3, 20)]     // valores válidos se respetan
    public async Task Listar_corrige_los_limites_de_paginacion(int pagina, int tamano, int paginaEsperada, int tamanoEsperado)
    {
        _repositorio.ListarAsync(Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns((new List<Estudiante>(), 0));

        var resultado = await _servicio.ListarAsync(new ParametrosListado { Pagina = pagina, TamanoPagina = tamano });

        await _repositorio.Received(1).ListarAsync(null, paginaEsperada, tamanoEsperado);
        Assert.Equal(paginaEsperada, resultado.Pagina);
        Assert.Equal(tamanoEsperado, resultado.TamanoPagina);
    }

    [Fact]
    public async Task Listar_calcula_el_total_de_paginas()
    {
        var filas = Enumerable.Range(1, 10).Select(i => new Estudiante { Id = i }).ToList();
        _repositorio.ListarAsync("Ra", 1, 10).Returns((filas, 23));

        var resultado = await _servicio.ListarAsync(new ParametrosListado { Busqueda = "  Ra ", Pagina = 1, TamanoPagina = 10 });

        Assert.Equal(10, resultado.Elementos.Count);
        Assert.Equal(23, resultado.TotalRegistros);
        Assert.Equal(3, resultado.TotalPaginas);
    }

    [Fact]
    public async Task Actualizar_envia_el_id_de_la_ruta_al_repositorio()
    {
        _repositorio.ActualizarAsync(Arg.Any<Estudiante>()).Returns(c => c.Arg<Estudiante>());

        await _servicio.ActualizarAsync(7, SolicitudValida());

        await _repositorio.Received(1).ActualizarAsync(Arg.Is<Estudiante>(e => e.Id == 7));
    }

    [Fact]
    public async Task Registrar_propaga_el_conflicto_del_repositorio()
    {
        _repositorio.RegistrarAsync(Arg.Any<Estudiante>())
            .ThrowsAsync(new ConflictoException("Ya existe un estudiante con ese código."));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.RegistrarAsync(SolicitudValida()));
    }
}
