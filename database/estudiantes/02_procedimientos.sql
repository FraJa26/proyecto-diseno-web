-- Procedimientos almacenados del microservicio de Estudiantes
--
-- Códigos de error propios que entiende la API:
--   50404 -> el registro no existe        (HTTP 404)
--   50409 -> código o correo ya en uso    (HTTP 409)

CREATE OR ALTER PROCEDURE dbo.usp_Estudiante_Listar
    @Busqueda     NVARCHAR(100) = NULL,
    @Pagina       INT = 1,
    @TamanoPagina INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    -- Búsqueda por prefijo para que SQL Server pueda usar los índices.
    DECLARE @Patron NVARCHAR(101) = NULLIF(LTRIM(RTRIM(@Busqueda)), N'') + N'%';

    SELECT  Id, Codigo, Nombres, Apellidos, Correo, Carrera,
            FechaRegistro, FechaActualizacion,
            COUNT(*) OVER () AS TotalRegistros
    FROM    dbo.Estudiante
    WHERE   @Patron IS NULL
            OR Codigo    LIKE @Patron
            OR Apellidos LIKE @Patron
            OR Nombres   LIKE @Patron
    ORDER BY Apellidos, Nombres, Id
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS
    FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Estudiante_ObtenerPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  Id, Codigo, Nombres, Apellidos, Correo, Carrera,
            FechaRegistro, FechaActualizacion
    FROM    dbo.Estudiante
    WHERE   Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Estudiante_Registrar
    @Codigo    VARCHAR(10),
    @Nombres   NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Correo    VARCHAR(120),
    @Carrera   NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Codigo = @Codigo)
        THROW 50409, N'Ya existe un estudiante con ese código.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Correo = @Correo)
        THROW 50409, N'Ya existe un estudiante con ese correo.', 1;

    INSERT INTO dbo.Estudiante (Codigo, Nombres, Apellidos, Correo, Carrera)
    VALUES (@Codigo, @Nombres, @Apellidos, @Correo, @Carrera);

    DECLARE @NuevoId INT = CAST(SCOPE_IDENTITY() AS INT);

    EXEC dbo.usp_Estudiante_ObtenerPorId @Id = @NuevoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Estudiante_Actualizar
    @Id        INT,
    @Codigo    VARCHAR(10),
    @Nombres   NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Correo    VARCHAR(120),
    @Carrera   NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Id = @Id)
        THROW 50404, N'El estudiante no existe.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Codigo = @Codigo AND Id <> @Id)
        THROW 50409, N'Ya existe otro estudiante con ese código.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Correo = @Correo AND Id <> @Id)
        THROW 50409, N'Ya existe otro estudiante con ese correo.', 1;

    UPDATE dbo.Estudiante
    SET    Codigo             = @Codigo,
           Nombres            = @Nombres,
           Apellidos          = @Apellidos,
           Correo             = @Correo,
           Carrera            = @Carrera,
           FechaActualizacion = SYSUTCDATETIME()
    WHERE  Id = @Id;

    EXEC dbo.usp_Estudiante_ObtenerPorId @Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Estudiante_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Estudiante WHERE Id = @Id;

    IF @@ROWCOUNT = 0
        THROW 50404, N'El estudiante no existe.', 1;
END
GO
