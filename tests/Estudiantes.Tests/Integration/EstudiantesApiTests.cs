using System.Net;
using System.Net.Http.Json;
using Estudiantes.API.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Estudiantes.Tests.Integration;

/// <summary>
/// Pruebas de integración: recorren HTTP -> controlador -> servicio -> repositorio
/// -> procedimientos almacenados contra una base SQL Server real.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public class EstudiantesApiTests(ApiFixture fixture)
{
    private const string Ruta = "/api/estudiantes";
    private readonly HttpClient _cliente = fixture.Cliente;

    // Cada prueba usa un código y un correo propios para no depender del orden de ejecución.
    private static object NuevoEstudiante(string sufijo, string apellidos = "Prueba Integración") => new
    {
        codigo = $"T{sufijo}",
        nombres = "Estudiante",
        apellidos,
        correo = $"t{sufijo}@uxyz.edu.pe".ToLowerInvariant(),
        carrera = "Ingeniería de Sistemas"
    };

    private async Task<EstudianteRespuesta> CrearAsync(string sufijo, string apellidos = "Prueba Integración")
    {
        var r = await _cliente.PostAsJsonAsync(Ruta, NuevoEstudiante(sufijo, apellidos));
        r.EnsureSuccessStatusCode();
        return (await r.Content.ReadFromJsonAsync<EstudianteRespuesta>())!;
    }

    [Fact]
    public async Task Post_registra_y_devuelve_201_con_la_ubicacion()
    {
        var respuesta = await _cliente.PostAsJsonAsync(Ruta, NuevoEstudiante("1001"));

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<EstudianteRespuesta>();
        Assert.NotNull(creado);
        Assert.True(creado.Id > 0);
        Assert.Equal("T1001", creado.Codigo);
        Assert.EndsWith($"{Ruta}/{creado.Id}", respuesta.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Get_por_id_devuelve_el_estudiante_registrado()
    {
        var creado = await CrearAsync("1002");

        var obtenido = await _cliente.GetFromJsonAsync<EstudianteRespuesta>($"{Ruta}/{creado.Id}");

        Assert.Equal(creado.Id, obtenido!.Id);
        Assert.Equal("t1002@uxyz.edu.pe", obtenido.Correo);
    }

    [Fact]
    public async Task Get_de_un_id_inexistente_devuelve_404_con_problem_details()
    {
        var respuesta = await _cliente.GetAsync($"{Ruta}/987654");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(404, problema!.Status);
    }

    [Fact]
    public async Task Post_con_codigo_repetido_devuelve_409()
    {
        await CrearAsync("1003");

        var duplicado = new
        {
            codigo = "t1003", // en minúsculas: el servicio lo normaliza y debe detectarlo igual
            nombres = "Otro",
            apellidos = "Estudiante",
            correo = "otro.correo@uxyz.edu.pe",
            carrera = "Administración"
        };
        var respuesta = await _cliente.PostAsJsonAsync(Ruta, duplicado);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("código", problema!.Detail);
    }

    [Fact]
    public async Task Post_con_datos_invalidos_devuelve_400_con_el_detalle_por_campo()
    {
        var invalido = new { codigo = "x", nombres = "", apellidos = "Rojas", correo = "no-es-correo", carrera = "Sis" };

        var respuesta = await _cliente.PostAsJsonAsync(Ruta, invalido);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Codigo", problema!.Errors.Keys);
        Assert.Contains("Nombres", problema.Errors.Keys);
        Assert.Contains("Correo", problema.Errors.Keys);
    }

    [Fact]
    public async Task Put_actualiza_los_datos()
    {
        var creado = await CrearAsync("1004");
        var cambios = new
        {
            codigo = "T1004",
            nombres = "Nombre Cambiado",
            apellidos = "Apellido Cambiado",
            correo = "t1004@uxyz.edu.pe",
            carrera = "Ingeniería Industrial"
        };

        var respuesta = await _cliente.PutAsJsonAsync($"{Ruta}/{creado.Id}", cambios);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var actualizado = await respuesta.Content.ReadFromJsonAsync<EstudianteRespuesta>();
        Assert.Equal("Nombre Cambiado", actualizado!.Nombres);
        Assert.Equal("Ingeniería Industrial", actualizado.Carrera);
        Assert.NotNull(actualizado.FechaActualizacion);
    }

    [Fact]
    public async Task Put_de_un_id_inexistente_devuelve_404()
    {
        var respuesta = await _cliente.PutAsJsonAsync($"{Ruta}/987654", NuevoEstudiante("1005"));

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Delete_elimina_y_luego_el_estudiante_ya_no_existe()
    {
        var creado = await CrearAsync("1006");

        var eliminar = await _cliente.DeleteAsync($"{Ruta}/{creado.Id}");
        var consultar = await _cliente.GetAsync($"{Ruta}/{creado.Id}");
        var eliminarOtraVez = await _cliente.DeleteAsync($"{Ruta}/{creado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, eliminar.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, consultar.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, eliminarOtraVez.StatusCode);
    }

    [Fact]
    public async Task Get_lista_con_busqueda_y_paginacion()
    {
        await CrearAsync("2001", "Zavala Uno");
        await CrearAsync("2002", "Zavala Dos");
        await CrearAsync("2003", "Zavala Tres");

        var pagina1 = await _cliente.GetFromJsonAsync<ResultadoPaginado<EstudianteRespuesta>>($"{Ruta}?busqueda=Zavala&pagina=1&tamanoPagina=2");
        var pagina2 = await _cliente.GetFromJsonAsync<ResultadoPaginado<EstudianteRespuesta>>($"{Ruta}?busqueda=Zavala&pagina=2&tamanoPagina=2");

        Assert.Equal(3, pagina1!.TotalRegistros);
        Assert.Equal(2, pagina1.Elementos.Count);
        Assert.Single(pagina2!.Elementos);
        Assert.All(pagina1.Elementos.Concat(pagina2.Elementos), e => Assert.StartsWith("Zavala", e.Apellidos));
    }

    [Fact]
    public async Task Health_responde_ok_cuando_hay_conexion_a_la_base()
    {
        var respuesta = await _cliente.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }
}
