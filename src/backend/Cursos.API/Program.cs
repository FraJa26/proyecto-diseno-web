using Cursos.API.Data;
using Cursos.API.Errores;
using Cursos.API.Repositories;
using Cursos.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorGlobalErrores>();

builder.Services.AddSingleton<IFabricaConexiones, FabricaConexiones>();
builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<ICursoService, CursoService>();

builder.Services.AddHealthChecks().AddCheck<BaseDatosHealthCheck>("sqlserver");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "Cursos API v1");
        o.DocumentTitle = "Microservicio de Cursos";
    });
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Necesario para las pruebas de integración con WebApplicationFactory
public partial class Program;
