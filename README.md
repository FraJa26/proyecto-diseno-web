# Plataforma Académica – Universidad Tecnológica XYZ

Backend basado en microservicios para gestionar la información de **estudiantes** y **cursos**.
Cada microservicio expone una API REST, tiene su propia base de datos en SQL Server y se
accede a ambos desde un **API Gateway**.

## Arquitectura

```
                 ┌──────────────────────────┐
  Cliente  ───►  │   API Gateway (YARP)     │  http://localhost:5100
 (Postman,       │   CORS · /health         │
  frontend)      └─────────┬───────┬────────┘
                           │       │
           /api/estudiantes│       │/api/cursos
                           ▼       ▼
          ┌──────────────────┐   ┌──────────────────┐
          │ Estudiantes.API  │   │   Cursos.API     │
          │   :5101          │   │   :5102          │
          └────────┬─────────┘   └────────┬─────────┘
                   ▼                      ▼
             EstudiantesDB             CursosDB
          (SQL Server + SPs)       (SQL Server + SPs)
```

Cada microservicio está organizado en capas:

| Capa | Carpeta | Responsabilidad |
|------|---------|-----------------|
| Presentación | `Controllers/` | Endpoints REST y códigos HTTP |
| Negocio | `Services/` | Normalización de datos y reglas de paginación |
| Datos | `Repositories/`, `Data/` | Llamadas a procedimientos almacenados con Dapper |
| Transversal | `Errores/` | Respuestas de error con formato ProblemDetails (RFC 7807) |

## Tecnologías

- .NET 10 / ASP.NET Core Web API
- SQL Server 2022 (Express) con procedimientos almacenados
- Dapper para el acceso a datos
- YARP como API Gateway
- OpenAPI + Swagger UI
- xUnit, NSubstitute y WebApplicationFactory para las pruebas
- GitHub Actions para la integración continua

## Estructura del repositorio

```
├── database/
│   ├── estudiantes/        # tablas, procedimientos y datos de ejemplo
│   ├── cursos/
│   └── inicializar.ps1     # crea las dos bases y ejecuta los scripts
├── src/backend/
│   ├── Estudiantes.API/
│   ├── Cursos.API/
│   └── Gateway/
├── tests/
│   ├── Estudiantes.Tests/  # Unit/ e Integration/
│   └── Cursos.Tests/
├── docker-compose.yml      # SQL Server en contenedor (opcional)
└── Universidad.slnx
```

## Cómo ejecutarlo

### 1. Base de datos

Con SQL Server Express instalado (instancia `.\SQLEXPRESS`):

```powershell
.\database\inicializar.ps1
```

Si se prefiere Docker:

```powershell
docker compose up -d
.\database\inicializar.ps1 -Servidor "localhost,1433" -Usuario sa -Clave "Univ3rsidad#2026"
```

### 2. Microservicios y gateway

En tres terminales distintas:

```powershell
dotnet run --project src/backend/Estudiantes.API
dotnet run --project src/backend/Cursos.API
dotnet run --project src/backend/Gateway
```

| Servicio | URL | Documentación |
|----------|-----|---------------|
| Gateway | http://localhost:5100 | `/health` muestra el estado de ambos servicios |
| Estudiantes | http://localhost:5101 | http://localhost:5101/swagger |
| Cursos | http://localhost:5102 | http://localhost:5102/swagger |

## Endpoints

Los dos microservicios siguen el mismo contrato:

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| GET | `/api/estudiantes?busqueda=&pagina=1&tamanoPagina=10` | Lista paginada | 200 |
| GET | `/api/estudiantes/{id}` | Consulta por id | 200, 404 |
| POST | `/api/estudiantes` | Registra | 201, 400, 409 |
| PUT | `/api/estudiantes/{id}` | Actualiza | 200, 400, 404, 409 |
| DELETE | `/api/estudiantes/{id}` | Elimina | 204, 404 |

Para cursos es igual, cambiando `/api/estudiantes` por `/api/cursos`.

Ejemplo de registro:

```http
POST http://localhost:5100/api/estudiantes
Content-Type: application/json

{
  "codigo": "U20240001",
  "nombres": "María José",
  "apellidos": "Paredes Lima",
  "correo": "maria.paredes@uxyz.edu.pe",
  "carrera": "Ingeniería de Sistemas"
}
```

Ejemplo de error (código repetido):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflicto con datos existentes",
  "status": 409,
  "detail": "Ya existe un estudiante con ese código.",
  "instance": "/api/estudiantes"
}
```

## Pruebas

```powershell
dotnet test
```

- **Unitarias** (`tests/*/Unit`): validan la capa de servicios con un repositorio simulado y las reglas de validación de los DTO.
- **Integración** (`tests/*/Integration`): levantan la API en memoria y la prueban contra una base SQL Server real
  (`EstudiantesDB_Pruebas` y `CursosDB_Pruebas`), creada con los mismos scripts de la carpeta `database/`.

En GitHub Actions las pruebas se ejecutan en cada push y pull request contra un contenedor de SQL Server.
