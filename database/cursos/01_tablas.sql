-- Base de datos del microservicio de Cursos
-- Tabla principal e índices

IF OBJECT_ID('dbo.Curso', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Curso
    (
        Id                 INT IDENTITY(1,1) NOT NULL,
        Codigo             VARCHAR(10)       NOT NULL,
        Nombre             NVARCHAR(120)     NOT NULL,
        Creditos           TINYINT           NOT NULL,
        Docente            NVARCHAR(120)     NOT NULL,
        FechaRegistro      DATETIME2(0)      NOT NULL CONSTRAINT DF_Curso_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        FechaActualizacion DATETIME2(0)      NULL,

        CONSTRAINT PK_Curso PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Curso_Codigo UNIQUE (Codigo),
        CONSTRAINT CK_Curso_Creditos CHECK (Creditos BETWEEN 1 AND 10)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Curso_Nombre')
    CREATE NONCLUSTERED INDEX IX_Curso_Nombre
        ON dbo.Curso (Nombre)
        INCLUDE (Codigo, Creditos, Docente);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Curso_Docente')
    CREATE NONCLUSTERED INDEX IX_Curso_Docente
        ON dbo.Curso (Docente);
GO
