// API Gateway: punto de entrada único para los clientes (por ejemplo, un frontend en React o Angular).
// Enruta /api/estudiantes/* y /api/cursos/* a su microservicio correspondiente usando YARP.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddProblemDetails();
builder.Services.AddHttpClient();

var origenesPermitidos = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p
    .WithOrigins(origenesPermitidos)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseCors("Frontend");

// Si un microservicio está caído, YARP responde 502/503 sin cuerpo;
// con esto el cliente recibe igualmente un ProblemDetails.
app.UseStatusCodePages();

app.MapGet("/", () => Results.Ok(new
{
    servicio = "API Gateway - Universidad Tecnológica XYZ",
    rutas = new[] { "/api/estudiantes", "/api/cursos", "/health" }
}));

// Estado general: consulta el /health de cada microservicio.
app.MapGet("/health", async (IHttpClientFactory httpFactory, IConfiguration config) =>
{
    var http = httpFactory.CreateClient();
    http.Timeout = TimeSpan.FromSeconds(3);

    var servicios = config.GetSection("ReverseProxy:Clusters").GetChildren()
        .Select(c => new { Nombre = c.Key, Url = c["Destinations:principal:Address"] });

    var resultados = new Dictionary<string, string>();
    foreach (var s in servicios)
    {
        try
        {
            var r = await http.GetAsync($"{s.Url?.TrimEnd('/')}/health");
            resultados[s.Nombre] = r.IsSuccessStatusCode ? "Healthy" : "Unhealthy";
        }
        catch
        {
            resultados[s.Nombre] = "Unreachable";
        }
    }

    var todoBien = resultados.Values.All(v => v == "Healthy");
    return Results.Json(
        new { estado = todoBien ? "Healthy" : "Degraded", servicios = resultados },
        statusCode: todoBien ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable);
});

app.MapReverseProxy();

app.Run();

public partial class Program;
