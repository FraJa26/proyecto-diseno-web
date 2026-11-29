using System.Net;
using System.Net.Http.Json;
using Cursos.API.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Cursos.Tests.Integration;

[Collection(ColeccionApi.Nombre)]
public class CursosApiTests(ApiFixture fixture)
{
    private const string Ruta = "/api/cursos";
    private readonly HttpClient _cliente = fixture.Cliente;

    private static object NuevoCurso(string codigo, string nombre = "Curso de Prueba", int creditos = 3) => new
    {
        codigo,
        nombre,
        creditos,
        docente = "Docente de Prueba"
    };

    private async Task<CursoRespuesta> CrearAsync(string codigo, string nombre = "Curso de Prueba")
    {
        var r = await _cliente.PostAsJsonAsync(Ruta, NuevoCurso(codigo, nombre));
        r.EnsureSuccessStatusCode();
        return (await r.Content.ReadFromJsonAsync<CursoRespuesta>())!;
    }

    [Fact]
    public async Task Post_registra_y_devuelve_201()
    {
        var respuesta = await _cliente.PostAsJsonAsync(Ruta, NuevoCurso("CP1001", creditos: 5));

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<CursoRespuesta>();
        Assert.Equal("CP1001", creado!.Codigo);
        Assert.Equal(5, creado.Creditos);
        Assert.NotNull(respuesta.Headers.Location);
    }

    [Fact]
    public async Task Get_por_id_devuelve_el_curso()
    {
        var creado = await CrearAsync("CP1002");

        var obtenido = await _cliente.GetFromJsonAsync<CursoRespuesta>($"{Ruta}/{creado.Id}");

        Assert.Equal(creado.Id, obtenido!.Id);
    }

    [Fact]
    public async Task Get_de_un_id_inexistente_devuelve_404()
    {
        var respuesta = await _cliente.GetAsync($"{Ruta}/555555");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Post_con_codigo_repetido_devuelve_409()
    {
        await CrearAsync("CP1003");

        var respuesta = await _cliente.PostAsJsonAsync(Ruta, NuevoCurso("cp1003", "Otro nombre"));

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(409, problema!.Status);
    }

    [Fact]
    public async Task Post_con_creditos_fuera_de_rango_devuelve_400()
    {
        var respuesta = await _cliente.PostAsJsonAsync(Ruta, NuevoCurso("CP1004", creditos: 15));

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Creditos", problema!.Errors.Keys);
    }

    [Fact]
    public async Task Put_actualiza_el_curso()
    {
        var creado = await CrearAsync("CP1005");

        var respuesta = await _cliente.PutAsJsonAsync($"{Ruta}/{creado.Id}",
            new { codigo = "CP1005", nombre = "Nombre Actualizado", creditos = 2, docente = "Nuevo Docente" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var actualizado = await respuesta.Content.ReadFromJsonAsync<CursoRespuesta>();
        Assert.Equal("Nombre Actualizado", actualizado!.Nombre);
        Assert.Equal(2, actualizado.Creditos);
        Assert.Equal("Nuevo Docente", actualizado.Docente);
    }

    [Fact]
    public async Task Put_con_el_codigo_de_otro_curso_devuelve_409()
    {
        await CrearAsync("CP1006");
        var segundo = await CrearAsync("CP1007");

        var respuesta = await _cliente.PutAsJsonAsync($"{Ruta}/{segundo.Id}", NuevoCurso("CP1006"));

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
    }

    [Fact]
    public async Task Delete_elimina_el_curso()
    {
        var creado = await CrearAsync("CP1008");

        var eliminar = await _cliente.DeleteAsync($"{Ruta}/{creado.Id}");
        var consultar = await _cliente.GetAsync($"{Ruta}/{creado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, eliminar.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, consultar.StatusCode);
    }

    [Fact]
    public async Task Get_lista_con_busqueda_por_nombre()
    {
        await CrearAsync("CP2001", "Química General");
        await CrearAsync("CP2002", "Química Orgánica");

        var resultado = await _cliente.GetFromJsonAsync<ResultadoPaginado<CursoRespuesta>>($"{Ruta}?busqueda=Química");

        Assert.Equal(2, resultado!.TotalRegistros);
        Assert.All(resultado.Elementos, c => Assert.StartsWith("Química", c.Nombre));
    }
}
