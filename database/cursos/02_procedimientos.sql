-- Procedimientos almacenados del microservicio de Cursos
--
-- Códigos de error propios que entiende la API:
--   50404 -> el registro no existe   (HTTP 404)
--   50409 -> código ya en uso        (HTTP 409)

CREATE OR ALTER PROCEDURE dbo.usp_Curso_Listar
    @Busqueda     NVARCHAR(100) = NULL,
    @Pagina       INT = 1,
    @TamanoPagina INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Patron NVARCHAR(101) = NULLIF(LTRIM(RTRIM(@Busqueda)), N'') + N'%';

    SELECT  Id, Codigo, Nombre, Creditos, Docente,
            FechaRegistro, FechaActualizacion,
            COUNT(*) OVER () AS TotalRegistros
    FROM    dbo.Curso
    WHERE   @Patron IS NULL
            OR Codigo  LIKE @Patron
            OR Nombre  LIKE @Patron
            OR Docente LIKE @Patron
    ORDER BY Nombre, Id
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS
    FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Curso_ObtenerPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  Id, Codigo, Nombre, Creditos, Docente,
            FechaRegistro, FechaActualizacion
    FROM    dbo.Curso
    WHERE   Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Curso_Registrar
    @Codigo   VARCHAR(10),
    @Nombre   NVARCHAR(120),
    @Creditos TINYINT,
    @Docente  NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (SELECT 1 FROM dbo.Curso WHERE Codigo = @Codigo)
        THROW 50409, N'Ya existe un curso con ese código.', 1;

    INSERT INTO dbo.Curso (Codigo, Nombre, Creditos, Docente)
    VALUES (@Codigo, @Nombre, @Creditos, @Docente);

    DECLARE @NuevoId INT = CAST(SCOPE_IDENTITY() AS INT);

    EXEC dbo.usp_Curso_ObtenerPorId @Id = @NuevoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Curso_Actualizar
    @Id       INT,
    @Codigo   VARCHAR(10),
    @Nombre   NVARCHAR(120),
    @Creditos TINYINT,
    @Docente  NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Curso WHERE Id = @Id)
        THROW 50404, N'El curso no existe.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Curso WHERE Codigo = @Codigo AND Id <> @Id)
        THROW 50409, N'Ya existe otro curso con ese código.', 1;

    UPDATE dbo.Curso
    SET    Codigo             = @Codigo,
           Nombre             = @Nombre,
           Creditos           = @Creditos,
           Docente            = @Docente,
           FechaActualizacion = SYSUTCDATETIME()
    WHERE  Id = @Id;

    EXEC dbo.usp_Curso_ObtenerPorId @Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Curso_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Curso WHERE Id = @Id;

    IF @@ROWCOUNT = 0
        THROW 50404, N'El curso no existe.', 1;
END
GO
