-- Base de datos del microservicio de Estudiantes
-- Tabla principal e índices

IF OBJECT_ID('dbo.Estudiante', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Estudiante
    (
        Id                 INT IDENTITY(1,1) NOT NULL,
        Codigo             VARCHAR(10)       NOT NULL,
        Nombres            NVARCHAR(80)      NOT NULL,
        Apellidos          NVARCHAR(80)      NOT NULL,
        Correo             VARCHAR(120)      NOT NULL,
        Carrera            NVARCHAR(100)     NOT NULL,
        FechaRegistro      DATETIME2(0)      NOT NULL CONSTRAINT DF_Estudiante_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        FechaActualizacion DATETIME2(0)      NULL,

        CONSTRAINT PK_Estudiante PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Estudiante_Codigo UNIQUE (Codigo),
        CONSTRAINT UQ_Estudiante_Correo UNIQUE (Correo),
        CONSTRAINT CK_Estudiante_Correo CHECK (Correo LIKE '%_@_%._%')
    );
END
GO

-- Las búsquedas del listado filtran por apellidos y nombres (además del código,
-- que ya tiene índice por la restricción UNIQUE).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Estudiante_Apellidos_Nombres')
    CREATE NONCLUSTERED INDEX IX_Estudiante_Apellidos_Nombres
        ON dbo.Estudiante (Apellidos, Nombres)
        INCLUDE (Codigo, Correo, Carrera);
GO
