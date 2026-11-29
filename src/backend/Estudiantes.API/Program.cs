using Estudiantes.API.Data;
using Estudiantes.API.Errores;
using Estudiantes.API.Repositories;
using Estudiantes.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorGlobalErrores>();

builder.Services.AddSingleton<IFabricaConexiones, FabricaConexiones>();
builder.Services.AddScoped<IEstudianteRepository, EstudianteRepository>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();

builder.Services.AddHealthChecks().AddCheck<BaseDatosHealthCheck>("sqlserver");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "Estudiantes API v1");
        o.DocumentTitle = "Microservicio de Estudiantes";
    });
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Necesario para las pruebas de integración con WebApplicationFactory
public partial class Program;
