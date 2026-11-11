-- =============================================================================
-- Base de datos: gestion_profesoral
-- Módulo: Gestión Profesoral V2
-- Archivo: procedimientos_almacenados_v2.sql
-- Propósito: Conjunto de Procedimientos Almacenados (Stored Procedures)
--            para operaciones CRUD y consultas relacionales complejas (V2).
-- =============================================================================

USE [gestion_profesoral];
GO

-- -----------------------------------------------------------------------------
-- 1. sp_ObtenerDocentesActivos
--    Descripción: Obtiene todos los docentes activos junto con el nombre de
--                 su línea de investigación principal (si la tiene).
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerDocentesActivos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.cedula,
        d.nombres,
        d.apellidos,
        d.genero,
        d.cargo,
        d.fecha_nacimiento,
        d.correo,
        d.telefono,
        d.url_cvlac,
        d.fecha_actualizacion,
        d.escalafon,
        d.perfil,
        d.cat_minciencia,
        d.conv_minciencia,
        d.nacionalidaad,
        d.linea_investigacion_principal,
        li.nombre AS nombre_linea_investigacion,
        d.activo
    FROM dbo.docente d
    LEFT JOIN dbo.linea_investigacion li ON d.linea_investigacion_principal = li.id
    WHERE d.activo = 1
    ORDER BY d.cedula;
END;
GO

-- -----------------------------------------------------------------------------
-- 2. sp_ObtenerDocentePorCedula
--    Descripción: Obtiene el detalle de un docente activo según su cédula.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerDocentePorCedula
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.cedula,
        d.nombres,
        d.apellidos,
        d.genero,
        d.cargo,
        d.fecha_nacimiento,
        d.correo,
        d.telefono,
        d.url_cvlac,
        d.fecha_actualizacion,
        d.escalafon,
        d.perfil,
        d.cat_minciencia,
        d.conv_minciencia,
        d.nacionalidaad,
        d.linea_investigacion_principal,
        li.nombre AS nombre_linea_investigacion,
        d.activo
    FROM dbo.docente d
    LEFT JOIN dbo.linea_investigacion li ON d.linea_investigacion_principal = li.id
    WHERE d.cedula = @cedula
      AND d.activo = 1;
END;
GO

-- -----------------------------------------------------------------------------
-- 3. sp_EliminarDocenteLogico
--    Descripción: Aplica borrado lógico (activo = 0) a un docente por cédula.
--                 Retorna el número de filas afectadas (1 si tuvo éxito).
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_EliminarDocenteLogico
    @cedula INT,
    @filasAfectadas INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.docente
    SET activo = 0
    WHERE cedula = @cedula
      AND activo = 1;

    SET @filasAfectadas = @@ROWCOUNT;
END;
GO

-- -----------------------------------------------------------------------------
-- 4. sp_ReporteDocenteEstudios
--    Descripción: Consulta relacional (1:N y 1:1) que vincula al docente con sus
--                 estudios realizados y el detalle de apoyo profesoral y beca.
--                 Si @cedula es NULL, lista los estudios de todos los docentes activos.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ReporteDocenteEstudios
    @cedula INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.cedula AS docente_cedula,
        d.nombres + ' ' + d.apellidos AS docente_nombre_completo,
        e.id AS estudio_id,
        e.titulo AS estudio_titulo,
        e.universidad,
        e.tipo AS tipo_estudio,
        e.pais,
        CASE WHEN ap.estudios IS NOT NULL THEN 'Sí' ELSE 'No' END AS tiene_apoyo,
        ap.tipo AS tipo_apoyo,
        CASE WHEN b.estudios IS NOT NULL THEN 'Sí' ELSE 'No' END AS tiene_beca,
        b.institucion AS institucion_beca
    FROM dbo.docente d
    INNER JOIN dbo.estudios_realizados e ON d.cedula = e.docente
    LEFT JOIN dbo.apoyo_profesoral ap ON e.id = ap.estudios AND ap.activo = 1
    LEFT JOIN dbo.beca b ON e.id = b.estudios AND b.activo = 1
    WHERE d.activo = 1
      AND e.activo = 1
      AND (@cedula IS NULL OR d.cedula = @cedula)
    ORDER BY d.cedula, e.id;
END;
GO

-- -----------------------------------------------------------------------------
-- 5. sp_ReporteDocentesPorDepartamento
--    Descripción: Consulta sobre la tabla puente N:M (docente_departamento)
--                 uniendo docente con los programas académicos a los que está adscrito.
--                 Si @idPrograma es NULL, lista todas las adscripciones activas.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ReporteDocentesPorDepartamento
    @idPrograma INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        dd.docente AS docente_cedula,
        d.nombres + ' ' + d.apellidos AS docente_nombre_completo,
        dd.departamento AS programa_id,
        p.nombre AS programa_nombre,
        dd.dedicacion,
        dd.modalidad,
        dd.fecha_ingreso,
        dd.fecha_salida
    FROM dbo.docente_departamento dd
    INNER JOIN dbo.docente d ON dd.docente = d.cedula
    INNER JOIN dbo.programa p ON dd.departamento = p.id
    WHERE dd.activo = 1
      AND d.activo = 1
      AND p.activo = 1
      AND (@idPrograma IS NULL OR dd.departamento = @idPrograma)
    ORDER BY p.nombre, d.apellidos;
END;
GO
