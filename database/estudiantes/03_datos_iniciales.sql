-- Datos de ejemplo para probar la API en local

IF NOT EXISTS (SELECT 1 FROM dbo.Estudiante)
BEGIN
    INSERT INTO dbo.Estudiante (Codigo, Nombres, Apellidos, Correo, Carrera) VALUES
    ('U20231001', N'Lucía',    N'Ramírez Soto',    'lucia.ramirez@uxyz.edu.pe',   N'Ingeniería de Sistemas'),
    ('U20231002', N'Diego',    N'Quispe Huamán',   'diego.quispe@uxyz.edu.pe',    N'Ingeniería de Sistemas'),
    ('U20231003', N'Valeria',  N'Torres Medina',   'valeria.torres@uxyz.edu.pe',  N'Ingeniería Industrial'),
    ('U20231004', N'Andrés',   N'Flores Cárdenas', 'andres.flores@uxyz.edu.pe',   N'Ingeniería Civil'),
    ('U20231005', N'Camila',   N'Mendoza Rojas',   'camila.mendoza@uxyz.edu.pe',  N'Administración'),
    ('U20231006', N'Sebastián',N'Chávez Paredes',  'sebastian.chavez@uxyz.edu.pe',N'Ingeniería de Sistemas');
END
GO
