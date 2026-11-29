-- Datos de ejemplo para probar la API en local

IF NOT EXISTS (SELECT 1 FROM dbo.Curso)
BEGIN
    INSERT INTO dbo.Curso (Codigo, Nombre, Creditos, Docente) VALUES
    ('ASUC01234', N'Desarrollo Web',                 4, N'Carlos Vega Ríos'),
    ('ASUC01235', N'Base de Datos II',               4, N'María Salazar Ponce'),
    ('ASUC01236', N'Arquitectura de Software',       3, N'Jorge Núñez Alarcón'),
    ('ASUC01237', N'Ingeniería de Requisitos',       3, N'Rosa Delgado Inga'),
    ('ASUC01238', N'Estadística Aplicada',           3, N'Pedro Castillo Lazo'),
    ('ASUC01239', N'Gestión de Proyectos de TI',     4, N'Ana Gutiérrez Pinto');
END
GO
