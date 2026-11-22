-- =============================================================================
-- Script para PUBLICAR en MonsterASP / Hospedaje Cloud
-- Módulo: Gestión Profesoral (v4 Final) — Base de Datos: bd_profesoral (db81747)
--
-- DIFERENCIAS FRENTE A LOS SCRIPTS LOCALES:
--   1) Se eliminó cualquier sentencia USE o CREATE DATABASE:
--      En el hospedaje la base de datos ya existe asignada por el panel (db81747)
--      y el usuario db81747 solo tiene permisos de esquema sobre ella.
--   2) Este archivo contiene el BOM de UTF-8 (bytes EF BB BF al inicio):
--      El importador de MonsterASP utiliza sqlcmd; con UTF-8 BOM se garantiza
--      que los acentos y caracteres del español (Medellín, Computación, etc.)
--      no se corrompan como caracteres extraños (Windows-1252).
--   3) Incluye las 19 tablas completas, procedimientos almacenados y semillas
--      coherentes para que las 10 consultas del Dashboard Analítico funcionen
--      inmediatamente al desplegar.
-- =============================================================================

-- =============================================================================
-- 1. LIMPIEZA: Eliminar objetos existentes en orden inverso de dependencias FK
-- =============================================================================

-- Procedimientos almacenados
IF OBJECT_ID('dbo.sp_ObtenerDocentesActivos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_ObtenerDocentesActivos;
IF OBJECT_ID('dbo.sp_ObtenerDetalleDocenteCompleto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_ObtenerDetalleDocenteCompleto;
IF OBJECT_ID('dbo.sp_ObtenerResumenDocentePorCedula', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_ObtenerResumenDocentePorCedula;
IF OBJECT_ID('dbo.sp_EliminarDocenteCascadaLogica', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_EliminarDocenteCascadaLogica;
GO

-- Tablas de seguridad (V3)
IF OBJECT_ID('dbo.rol_usuario', 'U') IS NOT NULL DROP TABLE dbo.rol_usuario;
IF OBJECT_ID('dbo.usuario', 'U') IS NOT NULL DROP TABLE dbo.usuario;
IF OBJECT_ID('dbo.rol', 'U') IS NOT NULL DROP TABLE dbo.rol;
GO

-- Tablas relacionales N:M y 1:1 (V2)
IF OBJECT_ID('dbo.estudio_ac', 'U') IS NOT NULL DROP TABLE dbo.estudio_ac;
IF OBJECT_ID('dbo.red_docente', 'U') IS NOT NULL DROP TABLE dbo.red_docente;
IF OBJECT_ID('dbo.intereses_futuros', 'U') IS NOT NULL DROP TABLE dbo.intereses_futuros;
IF OBJECT_ID('dbo.docente_departamento', 'U') IS NOT NULL DROP TABLE dbo.docente_departamento;
IF OBJECT_ID('dbo.beca', 'U') IS NOT NULL DROP TABLE dbo.beca;
IF OBJECT_ID('dbo.apoyo_profesoral', 'U') IS NOT NULL DROP TABLE dbo.apoyo_profesoral;
IF OBJECT_ID('dbo.experiecia', 'U') IS NOT NULL DROP TABLE dbo.experiecia;
IF OBJECT_ID('dbo.reconocimiento', 'U') IS NOT NULL DROP TABLE dbo.reconocimiento;
IF OBJECT_ID('dbo.evaluacion_docente', 'U') IS NOT NULL DROP TABLE dbo.evaluacion_docente;
IF OBJECT_ID('dbo.estudios_realizados', 'U') IS NOT NULL DROP TABLE dbo.estudios_realizados;
IF OBJECT_ID('dbo.docente', 'U') IS NOT NULL DROP TABLE dbo.docente;
GO

-- Tablas maestras base (V1)
IF OBJECT_ID('dbo.red', 'U') IS NOT NULL DROP TABLE dbo.red;
IF OBJECT_ID('dbo.programa', 'U') IS NOT NULL DROP TABLE dbo.programa;
IF OBJECT_ID('dbo.linea_investigacion', 'U') IS NOT NULL DROP TABLE dbo.linea_investigacion;
IF OBJECT_ID('dbo.termino_clave', 'U') IS NOT NULL DROP TABLE dbo.termino_clave;
IF OBJECT_ID('dbo.area_conocimiento', 'U') IS NOT NULL DROP TABLE dbo.area_conocimiento;
GO

-- =============================================================================
-- 2. CREACIÓN DE LAS 5 TABLAS MAESTRAS BASE (V1)
-- =============================================================================

-- 2.1 area_conocimiento
CREATE TABLE dbo.area_conocimiento (
    id VARCHAR(10) NOT NULL,
    gran_area VARCHAR(60) NOT NULL,
    area VARCHAR(60) NOT NULL,
    disciplina VARCHAR(200) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_area_conocimiento_activo DEFAULT 1,
    CONSTRAINT PK_area_conocimiento PRIMARY KEY (id)
);
GO

-- 2.2 termino_clave
CREATE TABLE dbo.termino_clave (
    termino VARCHAR(30) NOT NULL,
    termino_ingles VARCHAR(30) NULL,
    activo BIT NOT NULL CONSTRAINT DF_termino_clave_activo DEFAULT 1,
    CONSTRAINT PK_termino_clave PRIMARY KEY (termino)
);
GO

-- 2.3 linea_investigacion
CREATE TABLE dbo.linea_investigacion (
    id INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    descripcion VARCHAR(MAX) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_linea_investigacion_activo DEFAULT 1,
    CONSTRAINT PK_linea_investigacion PRIMARY KEY (id)
);
GO

-- 2.4 programa
CREATE TABLE dbo.programa (
    id INT NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    nivel VARCHAR(45) NOT NULL,
    fecha_creacion VARCHAR(45) NOT NULL,
    fecha_cierre VARCHAR(45) NULL,
    numero_cohortes VARCHAR(45) NOT NULL,
    cant_graduados VARCHAR(45) NOT NULL,
    fecha_actualizacion VARCHAR(45) NOT NULL,
    ciudad VARCHAR(45) NOT NULL,
    facultad INT NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_programa_activo DEFAULT 1,
    CONSTRAINT PK_programa PRIMARY KEY (id)
);
GO

-- 2.5 red
CREATE TABLE dbo.red (
    idr INT NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    url VARCHAR(200) NOT NULL,
    pais VARCHAR(60) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_red_activo DEFAULT 1,
    CONSTRAINT PK_red PRIMARY KEY (idr)
);
GO

-- =============================================================================
-- 3. CREACIÓN DE LAS 11 TABLAS RELACIONALES (V2)
-- =============================================================================

-- 3.1 docente (Entidad Corazón)
CREATE TABLE dbo.docente (
    cedula INT NOT NULL,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    genero VARCHAR(12) NOT NULL,
    cargo VARCHAR(45) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    correo VARCHAR(100) NOT NULL,
    telefono VARCHAR(30) NOT NULL,
    url_cvlac VARCHAR(255) NOT NULL,
    fecha_actualizacion DATE NOT NULL,
    escalafon VARCHAR(45) NOT NULL,
    perfil VARCHAR(MAX) NOT NULL,
    cat_minciencia VARCHAR(45) NULL,
    conv_minciencia VARCHAR(45) NOT NULL,
    nacionalidaad VARCHAR(45) NOT NULL,
    linea_investigacion_principal INT NULL,
    activo BIT NOT NULL CONSTRAINT DF_docente_activo DEFAULT 1,
    CONSTRAINT PK_docente PRIMARY KEY (cedula),
    CONSTRAINT FK_docente_linea_investigacion FOREIGN KEY (linea_investigacion_principal) REFERENCES dbo.linea_investigacion(id)
);
GO

-- 3.2 estudios_realizados (1:N)
CREATE TABLE dbo.estudios_realizados (
    id INT NOT NULL,
    titulo VARCHAR(150) NOT NULL,
    universidad VARCHAR(150) NOT NULL,
    fecha DATE NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    ciudad VARCHAR(60) NOT NULL,
    docente INT NOT NULL,
    ins_acreditada TINYINT NOT NULL,
    metodologia VARCHAR(45) NOT NULL,
    perfil_egresado VARCHAR(MAX) NOT NULL,
    pais VARCHAR(60) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_estudios_realizados_activo DEFAULT 1,
    CONSTRAINT PK_estudios_realizados PRIMARY KEY (id),
    CONSTRAINT FK_estudios_realizados_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula)
);
GO

-- 3.3 evaluacion_docente (1:N)
CREATE TABLE dbo.evaluacion_docente (
    id INT IDENTITY(1,1) NOT NULL,
    calificacion REAL NOT NULL,
    semestre VARCHAR(45) NOT NULL,
    docente INT NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_evaluacion_docente_activo DEFAULT 1,
    CONSTRAINT PK_evaluacion_docente PRIMARY KEY (id),
    CONSTRAINT FK_evaluacion_docente_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula)
);
GO

-- 3.4 reconocimiento (1:N)
CREATE TABLE dbo.reconocimiento (
    id INT IDENTITY(1,1) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    fecha DATE NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    ambito VARCHAR(45) NOT NULL,
    docente INT NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_reconocimiento_activo DEFAULT 1,
    CONSTRAINT PK_reconocimiento PRIMARY KEY (id),
    CONSTRAINT FK_reconocimiento_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula)
);
GO

-- 3.5 experiecia (1:N)
CREATE TABLE dbo.experiecia (
    id INT IDENTITY(1,1) NOT NULL,
    nombre_cargo VARCHAR(100) NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    tipo VARCHAR(60) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NULL,
    docente INT NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_experiecia_activo DEFAULT 1,
    CONSTRAINT PK_experiecia PRIMARY KEY (id),
    CONSTRAINT FK_experiecia_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula)
);
GO

-- 3.6 apoyo_profesoral (1:1 con estudios_realizados)
CREATE TABLE dbo.apoyo_profesoral (
    estudios INT NOT NULL,
    con_apoyo TINYINT NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    tipo VARCHAR(60) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_apoyo_profesoral_activo DEFAULT 1,
    CONSTRAINT PK_apoyo_profesoral PRIMARY KEY (estudios),
    CONSTRAINT FK_apoyo_profesoral_estudios FOREIGN KEY (estudios) REFERENCES dbo.estudios_realizados(id)
);
GO

-- 3.7 beca (1:1 con estudios_realizados)
CREATE TABLE dbo.beca (
    estudios INT NOT NULL,
    tipo VARCHAR(60) NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NULL,
    activo BIT NOT NULL CONSTRAINT DF_beca_activo DEFAULT 1,
    CONSTRAINT PK_beca PRIMARY KEY (estudios),
    CONSTRAINT FK_beca_estudios FOREIGN KEY (estudios) REFERENCES dbo.estudios_realizados(id)
);
GO

-- 3.8 docente_departamento (N:M)
CREATE TABLE dbo.docente_departamento (
    docente INT NOT NULL,
    departamento INT NOT NULL,
    dedicacion VARCHAR(30) NOT NULL,
    modalidad VARCHAR(45) NOT NULL,
    fecha_ingreso DATE NOT NULL,
    fecha_salida DATE NULL,
    activo BIT NOT NULL CONSTRAINT DF_docente_departamento_activo DEFAULT 1,
    CONSTRAINT PK_docente_departamento PRIMARY KEY (docente, departamento),
    CONSTRAINT FK_docente_departamento_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula),
    CONSTRAINT FK_docente_departamento_programa FOREIGN KEY (departamento) REFERENCES dbo.programa(id)
);
GO

-- 3.9 intereses_futuros (N:M)
CREATE TABLE dbo.intereses_futuros (
    docente INT NOT NULL,
    termino_clave VARCHAR(30) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_intereses_futuros_activo DEFAULT 1,
    CONSTRAINT PK_intereses_futuros PRIMARY KEY (docente, termino_clave),
    CONSTRAINT FK_intereses_futuros_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula),
    CONSTRAINT FK_intereses_futuros_termino_clave FOREIGN KEY (termino_clave) REFERENCES dbo.termino_clave(termino)
);
GO

-- 3.10 red_docente (N:M)
CREATE TABLE dbo.red_docente (
    red INT NOT NULL,
    docente INT NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin VARCHAR(45) NULL,
    act_destacadas VARCHAR(MAX) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_red_docente_activo DEFAULT 1,
    CONSTRAINT PK_red_docente PRIMARY KEY (red, docente),
    CONSTRAINT FK_red_docente_red FOREIGN KEY (red) REFERENCES dbo.red(idr),
    CONSTRAINT FK_red_docente_docente FOREIGN KEY (docente) REFERENCES dbo.docente(cedula)
);
GO

-- 3.11 estudio_ac (N:M)
CREATE TABLE dbo.estudio_ac (
    estudio INT NOT NULL,
    area_conocimiento VARCHAR(10) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_estudio_ac_activo DEFAULT 1,
    CONSTRAINT PK_estudio_ac PRIMARY KEY (estudio, area_conocimiento),
    CONSTRAINT FK_estudio_ac_estudio FOREIGN KEY (estudio) REFERENCES dbo.estudios_realizados(id),
    CONSTRAINT FK_estudio_ac_area_conocimiento FOREIGN KEY (area_conocimiento) REFERENCES dbo.area_conocimiento(id)
);
GO

-- =============================================================================
-- 4. CREACIÓN DE LAS 3 TABLAS DE SEGURIDAD (V3)
-- =============================================================================

-- 4.1 rol
CREATE TABLE dbo.rol (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(MAX) NULL,
    activo BIT NOT NULL CONSTRAINT DF_rol_activo DEFAULT 1,
    fecha_creacion DATETIME NOT NULL CONSTRAINT DF_rol_fecha_creacion DEFAULT GETDATE()
);
GO

-- 4.2 usuario
CREATE TABLE dbo.usuario (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL, -- Hasheada con BCrypt (coste 11)
    email VARCHAR(150) NOT NULL UNIQUE,
    nombre_completo VARCHAR(200) NULL,
    activo BIT NOT NULL CONSTRAINT DF_usuario_activo DEFAULT 1,
    fecha_creacion DATETIME NOT NULL CONSTRAINT DF_usuario_fecha_creacion DEFAULT GETDATE(),
    fecha_actualizacion DATETIME NOT NULL CONSTRAINT DF_usuario_fecha_actualizacion DEFAULT GETDATE()
);
GO

-- 4.3 rol_usuario (puente N:M)
CREATE TABLE dbo.rol_usuario (
    usuario_id INT NOT NULL,
    rol_id INT NOT NULL,
    CONSTRAINT PK_rol_usuario PRIMARY KEY (usuario_id, rol_id),
    CONSTRAINT FK_rol_usuario_usuario FOREIGN KEY (usuario_id) REFERENCES dbo.usuario(id) ON DELETE CASCADE,
    CONSTRAINT FK_rol_usuario_rol FOREIGN KEY (rol_id) REFERENCES dbo.rol(id) ON DELETE CASCADE
);
GO

-- =============================================================================
-- 5. PROCEDIMIENTOS ALMACENADOS
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_ObtenerDocentesActivos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.cedula, d.nombres, d.apellidos, d.genero, d.cargo, d.fecha_nacimiento,
           d.correo, d.telefono, d.url_cvlac, d.fecha_actualizacion, d.escalafon,
           d.perfil, d.cat_minciencia, d.conv_minciencia, d.nacionalidaad,
           d.linea_investigacion_principal, li.nombre AS nombre_linea_investigacion, d.activo
    FROM dbo.docente d
    LEFT JOIN dbo.linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
    WHERE d.activo = 1
    ORDER BY d.apellidos, d.nombres;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ObtenerDetalleDocenteCompleto
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.cedula, d.nombres, d.apellidos, d.genero, d.cargo, d.fecha_nacimiento,
           d.correo, d.telefono, d.url_cvlac, d.fecha_actualizacion, d.escalafon,
           d.perfil, d.cat_minciencia, d.conv_minciencia, d.nacionalidaad,
           d.linea_investigacion_principal, li.nombre AS nombre_linea_investigacion, d.activo
    FROM dbo.docente d
    LEFT JOIN dbo.linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
    WHERE d.cedula = @cedula AND d.activo = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ObtenerResumenDocentePorCedula
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        d.cedula,
        d.nombres + ' ' + d.apellidos AS nombre_completo,
        d.cargo,
        d.escalafon,
        d.cat_minciencia,
        li.nombre AS linea_principal,
        (SELECT COUNT(1) FROM dbo.estudios_realizados er WHERE er.docente = d.cedula AND er.activo = 1) AS total_estudios,
        (SELECT COUNT(1) FROM dbo.evaluacion_docente ed WHERE ed.docente = d.cedula AND ed.activo = 1) AS total_evaluaciones,
        (SELECT CAST(AVG(CAST(ed.calificacion AS DECIMAL(5,2))) AS DECIMAL(4,2)) FROM dbo.evaluacion_docente ed WHERE ed.docente = d.cedula AND ed.activo = 1) AS promedio_evaluaciones,
        (SELECT COUNT(1) FROM dbo.reconocimiento rec WHERE rec.docente = d.cedula AND rec.activo = 1) AS total_reconocimientos,
        (SELECT COUNT(1) FROM dbo.experiecia exp WHERE exp.docente = d.cedula AND exp.activo = 1) AS total_experiencias,
        (SELECT COUNT(1) FROM dbo.red_docente rd WHERE rd.docente = d.cedula AND rd.activo = 1) AS total_redes,
        (SELECT COUNT(1) FROM dbo.docente_departamento dd WHERE dd.docente = d.cedula AND dd.activo = 1) AS total_programas
    FROM dbo.docente d
    LEFT JOIN dbo.linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
    WHERE d.cedula = @cedula AND d.activo = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EliminarDocenteCascadaLogica
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.docente WHERE cedula = @cedula AND activo = 1)
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN 0;
        END

        UPDATE dbo.docente_departamento SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.intereses_futuros SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.red_docente SET activo = 0 WHERE docente = @cedula AND activo = 1;

        UPDATE eac
        SET eac.activo = 0
        FROM dbo.estudio_ac eac
        INNER JOIN dbo.estudios_realizados er ON eac.estudio = er.id
        WHERE er.docente = @cedula AND eac.activo = 1;

        UPDATE ap
        SET ap.activo = 0
        FROM dbo.apoyo_profesoral ap
        INNER JOIN dbo.estudios_realizados er ON ap.estudios = er.id
        WHERE er.docente = @cedula AND ap.activo = 1;

        UPDATE b
        SET b.activo = 0
        FROM dbo.beca b
        INNER JOIN dbo.estudios_realizados er ON b.estudios = er.id
        WHERE er.docente = @cedula AND b.activo = 1;

        UPDATE dbo.evaluacion_docente SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.reconocimiento SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.experiecia SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.estudios_realizados SET activo = 0 WHERE docente = @cedula AND activo = 1;
        UPDATE dbo.docente SET activo = 0, fecha_actualizacion = CAST(GETDATE() AS DATE) WHERE cedula = @cedula;

        COMMIT TRANSACTION;
        RETURN 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- =============================================================================
-- 6. DATOS SEMILLA (POBLAMIENTO COMPLETO PARA EL DASHBOARD ANALÍTICO)
-- =============================================================================

-- 6.1 Catálogos V1
INSERT INTO dbo.area_conocimiento (id, gran_area, area, disciplina, activo) VALUES
('1A01', 'Ingeniería y Tecnología', 'Ingeniería Eléctrica y Electrónica', 'Sistemas de Control y Telecomunicaciones', 1),
('1A02', 'Ingeniería y Tecnología', 'Ingeniería de Sistemas y Computación', 'Inteligencia Artificial y Machine Learning', 1),
('1A03', 'Ingeniería y Tecnología', 'Ingeniería de Software', 'Arquitectura de Software y DevOps', 1),
('2A01', 'Ciencias Naturales', 'Matemáticas y Estadística', 'Matemáticas Aplicadas y Optimización', 1),
('3A01', 'Ciencias Sociales', 'Economía y Negocios', 'Gestión Tecnológica e Innovación', 1);
GO

INSERT INTO dbo.termino_clave (termino, termino_ingles, activo) VALUES
('Machine Learning', 'Machine Learning', 1),
('Cloud Computing', 'Cloud Computing', 1),
('Arquitectura de Software', 'Software Architecture', 1),
('Ciencia de Datos', 'Data Science', 1),
('Ciberseguridad', 'Cybersecurity', 1),
('Internet de las Cosas', 'Internet of Things', 1);
GO

SET IDENTITY_INSERT dbo.linea_investigacion ON;
INSERT INTO dbo.linea_investigacion (id, nombre, descripcion, activo) VALUES
(1, 'Sistemas Inteligentes y Computación Aplicada', 'Investigación en algoritmos inteligentes y análisis predictivo.', 1),
(2, 'Ingeniería y Aseguramiento de Calidad de Software', 'Métodos, arquitecturas y pruebas continuas de software.', 1),
(3, 'Redes, Telecomunicaciones y Ciberseguridad', 'Seguridad en infraestructuras y redes de nueva generación.', 1),
(4, 'Ciencia de Datos y Analítica Institucional', 'Modelado estadístico y gobierno de datos universitarios.', 1);
SET IDENTITY_INSERT dbo.linea_investigacion OFF;
GO

INSERT INTO dbo.programa (id, nombre, tipo, nivel, fecha_creacion, fecha_cierre, numero_cohortes, cant_graduados, fecha_actualizacion, ciudad, facultad, activo) VALUES
(1, 'Ingeniería de Sistemas', 'Pregrado', 'Profesional', '2001', NULL, '40', '1250', '2026', 'Medellín', 1, 1),
(2, 'Tecnología en Desarrollo de Software', 'Pregrado', 'Tecnológico', '2005', NULL, '35', '980', '2026', 'Medellín', 1, 1),
(3, 'Ingeniería Electrónica', 'Pregrado', 'Profesional', '1998', NULL, '45', '1400', '2026', 'Medellín', 1, 1),
(4, 'Maestría en TI y Gestión de Software', 'Posgrado', 'Maestría', '2016', NULL, '15', '180', '2026', 'Medellín', 1, 1);
GO

INSERT INTO dbo.red (idr, nombre, url, pais, activo) VALUES
(1, 'IEEE Computer Society', 'https://www.computer.org', 'Estados Unidos', 1),
(2, 'Red Colombiana de Computación (RedCo)', 'https://redco.org.co', 'Colombia', 1),
(3, 'ACM Special Interest Group on Software Engineering', 'https://www.acm.org', 'Estados Unidos', 1),
(4, 'Red Iberoamericana de Informática Industrial', 'https://red-ibero.org', 'España', 1),
(5, 'Asociación Francófona de Interacción Humano-Computador', 'https://afihm.org', 'Francia', 1);
GO

-- 6.2 Docentes y relaciones académicas (V2)
INSERT INTO dbo.docente (cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo, telefono, url_cvlac, fecha_actualizacion, escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidaad, linea_investigacion_principal, activo) VALUES
(71223344, 'Laura Patricia', 'Morales Zapata', 'Femenino', 'Docente Titular', '1984-06-15', 'laura.morales@itm.edu.co', '3001234567', 'https://scienti.minciencias.gov.co/cvlac/71223344', '2026-02-10', 'Titular', 'Doctora en Ingeniería de Software. Investigadora Senior en arquitecturas basadas en servicios y microservicios.', 'Senior', 'Convocatoria 894', 'Colombiana', 2, 1),
(88776655, 'Carlos Andrés', 'Gómez Restrepo', 'Masculino', 'Docente Asociado', '1987-11-20', 'carlos.gomez@itm.edu.co', '3019876543', 'https://scienti.minciencias.gov.co/cvlac/88776655', '2026-01-18', 'Asociado', 'Magíster en Inteligencia Artificial y especialista en visión por computador y robótica móvil.', 'Asociado', 'Convocatoria 894', 'Colombiana', 1, 1),
(98765432, 'Diana Marcela', 'Osorio Ríos', 'Femenino', 'Docente Asistente', '1990-03-08', 'diana.osorio@itm.edu.co', '3024567890', 'https://scienti.minciencias.gov.co/cvlac/98765432', '2026-02-01', 'Asistente', 'Doctora en Telecomunicaciones y Redes. Experta en seguridad IoT y protocolos criptográficos.', 'Junior', 'Convocatoria 894', 'Colombiana', 3, 1),
(11223344, 'Juan Fernando', 'Pérez Correa', 'Masculino', 'Docente Titular', '1979-08-25', 'juan.perez@itm.edu.co', '3005556677', 'https://scienti.minciencias.gov.co/cvlac/11223344', '2026-01-25', 'Titular', 'Doctor en Ciencias de la Computación. Investigador Emérito con trayectoria internacional en optimización heurística.', 'Senior', 'Convocatoria 894', 'Colombiana', 4, 1),
(55667788, 'Santiago', 'Valencia Mazo', 'Masculino', 'Docente Asociado', '1985-12-12', 'santiago.valencia@itm.edu.co', '3104443322', 'https://scienti.minciencias.gov.co/cvlac/55667788', '2026-02-14', 'Asociado', 'Magíster en Ingeniería Telemática y desarrollador de arquitecturas cloud distribuidas.', 'Asociado', 'Convocatoria 894', 'Colombiana', 3, 1);
GO

INSERT INTO dbo.estudios_realizados (id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada, metodologia, perfil_egresado, pais, activo) VALUES
(501, 'Doctorado en Ingeniería de Software', 'Universidad Politécnica de Valencia', '2018-07-20', 'Doctorado', 'Valencia', 71223344, 1, 'Presencial', 'Líder en diseño y verificación formal de software.', 'España', 1),
(502, 'Maestría en Computación Aplicada', 'Universidad de los Andes', '2016-11-15', 'Maestría', 'Bogotá', 88776655, 1, 'Presencial', 'Especialista en redes neuronales y visión artificial.', 'Colombia', 1),
(503, 'Doctorado en Telecomunicaciones', 'Universidad de Burdeos', '2021-06-30', 'Doctorado', 'Burdeos', 98765432, 1, 'Presencial', 'Investigadora en comunicaciones seguras 5G y 6G.', 'Francia', 1),
(504, 'Doctorado en Ciencias de la Computación', 'Universidad de Edimburgo', '2012-09-10', 'Doctorado', 'Edimburgo', 11223344, 1, 'Presencial', 'Investigador principal en algoritmos combinatorios.', 'Reino Unido', 1),
(505, 'Maestría en Seguridad de la Información', 'Universidad de Medellín', '2019-12-05', 'Maestría', 'Medellín', 55667788, 1, 'Presencial', 'Gestor de centros de respuesta a incidentes de seguridad.', 'Colombia', 1);
GO

INSERT INTO dbo.apoyo_profesoral (estudios, con_apoyo, institucion, tipo, activo) VALUES
(501, 1, 'ITM - Vicerrectoría de Investigación', 'Comisión de Estudios Remunerada', 1),
(502, 1, 'Sapiencia Medellín', 'Apoyo de Matrícula Posgrado', 1),
(503, 1, 'Ministerio de Ciencias (Minciencias)', 'Comisión Remunerada y Tiquetes', 1),
(505, 1, 'ITM - Dirección de Docencia', 'Comisión de Estudios Parcial', 1);
GO

INSERT INTO dbo.beca (estudios, tipo, institucion, fecha_inicio, fecha_fin, activo) VALUES
(501, 'Beca Doctoral Internacional', 'Fundación Carolina - ITM', '2014-09-01', '2018-07-20', 1),
(503, 'Beca Doctoral en el Exterior', 'Minciencias - Convocatoria 727', '2017-09-01', '2021-06-30', 1),
(504, 'Overseas Research Scholarship', 'University of Edinburgh', '2008-09-01', '2012-09-10', 1);
GO

INSERT INTO dbo.evaluacion_docente (calificacion, semestre, docente, activo) VALUES
(4.88, '2025-2', 71223344, 1),
(4.92, '2025-1', 71223344, 1),
(4.65, '2025-2', 88776655, 1),
(4.70, '2025-1', 88776655, 1),
(4.80, '2025-2', 98765432, 1),
(4.75, '2025-1', 98765432, 1),
(4.95, '2025-2', 11223344, 1),
(4.90, '2025-1', 11223344, 1),
(4.60, '2025-2', 55667788, 1);
GO

INSERT INTO dbo.reconocimiento (tipo, fecha, institucion, nombre, ambito, docente, activo) VALUES
('Docencia', '2024-11-22', 'ITM', 'Docente Distinguido de Excelencia', 'Institucional', 71223344, 1),
('Investigación', '2023-10-15', 'IEEE Colombia', 'Premio al Mejor Artículo de Investigación', 'Nacional', 71223344, 1),
('Investigación', '2022-09-10', 'Minciencias', 'Reconocimiento Investigador Destacado', 'Nacional', 88776655, 1),
('Investigación', '2024-05-18', 'ACM SIGCOMM', 'Best Paper Award - IoT Protocols', 'Internacional', 98765432, 1),
('Docencia', '2023-11-20', 'Alcaldía de Medellín', 'Medalla al Mérito Académico e Investigativo', 'Departamental', 11223344, 1),
('Innovación', '2025-08-12', 'Ruta N Medellín', 'Premio a la Transferencia Tecnológica', 'Regional', 11223344, 1);
GO

INSERT INTO dbo.experiecia (nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo) VALUES
('Líder de Arquitectura de Software', 'Sofka Technologies', 'Profesional Externa', '2010-02-01', '2014-06-30', 71223344, 1),
('Ingeniero de Aprendizaje Automático', 'Globant', 'Profesional Externa', '2014-03-01', '2018-08-31', 88776655, 1),
('Investigadora Posdoctoral', 'INRIA Francia', 'Investigación Internacional', '2021-07-01', '2023-01-31', 98765432, 1),
('Consultor de Optimización y Datos', 'EPM', 'Consultoría Especializada', '2005-01-15', '2012-06-30', 11223344, 1),
('Especialista de Redes y SOC', 'Tigo UNE', 'Profesional Externa', '2012-08-01', '2017-05-30', 55667788, 1);
GO

INSERT INTO dbo.docente_departamento (docente, departamento, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo) VALUES
(71223344, 1, 'Tiempo Completo', 'Presencial', '2015-02-01', NULL, 1),
(71223344, 4, 'Cátedra Posgrado', 'Presencial', '2018-08-01', NULL, 1),
(88776655, 1, 'Tiempo Completo', 'Presencial', '2019-02-01', NULL, 1),
(88776655, 2, 'Medio Tiempo', 'Presencial', '2020-01-15', NULL, 1),
(98765432, 3, 'Tiempo Completo', 'Presencial', '2023-02-01', NULL, 1),
(11223344, 1, 'Tiempo Completo', 'Presencial', '2013-01-15', NULL, 1),
(11223344, 4, 'Tiempo Completo', 'Presencial', '2016-08-01', NULL, 1),
(55667788, 2, 'Tiempo Completo', 'Presencial', '2018-02-01', NULL, 1);
GO

INSERT INTO dbo.intereses_futuros (docente, termino_clave, activo) VALUES
(71223344, 'Arquitectura de Software', 1),
(71223344, 'Cloud Computing', 1),
(88776655, 'Machine Learning', 1),
(88776655, 'Ciencia de Datos', 1),
(98765432, 'Ciberseguridad', 1),
(98765432, 'Internet de las Cosas', 1),
(11223344, 'Ciencia de Datos', 1),
(11223344, 'Machine Learning', 1),
(55667788, 'Ciberseguridad', 1),
(55667788, 'Cloud Computing', 1);
GO

INSERT INTO dbo.red_docente (red, docente, fecha_inicio, fecha_fin, act_destacadas, activo) VALUES
(1, 71223344, '2018-03-10', NULL, 'Miembro del comité técnico de ingeniería de software.', 1),
(2, 71223344, '2016-05-15', NULL, 'Ponente principal en el Congreso Colombiano de Computación.', 1),
(2, 88776655, '2019-04-20', NULL, 'Coordinador del simposio de inteligencia artificial.', 1),
(3, 98765432, '2021-08-12', NULL, 'Autora destacada en transacciones internacionales de redes.', 1),
(4, 98765432, '2022-02-01', NULL, 'Delegada de cooperación científica internacional.', 1),
(1, 11223344, '2014-01-10', NULL, 'Senior Member IEEE y evaluador de proyectos.', 1),
(5, 55667788, '2020-09-05', NULL, 'Participante en talleres de ciberdefensa aplicada.', 1);
GO

INSERT INTO dbo.estudio_ac (estudio, area_conocimiento, activo) VALUES
(501, '1A03', 1),
(502, '1A02', 1),
(503, '1A01', 1),
(504, '1A02', 1),
(504, '2A01', 1),
(505, '1A01', 1);
GO

-- 6.3 Seguridad y Roles (V3)
INSERT INTO dbo.rol (nombre, descripcion, activo) VALUES
('Administrador', 'Control total de lectura, escritura y gestión de usuarios.', 1),
('Consulta', 'Acceso exclusivo de lectura al catálogo profesoral y al dashboard analítico.', 1);
GO

-- Contraseñas hasheadas con BCrypt coste 11 (Contraseña: PasswordSegura123!)
-- Hash: $2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.
INSERT INTO dbo.usuario (username, password, email, nombre_completo, activo) VALUES
('admin', '$2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.', 'admin@itm.edu.co', 'Administrador General del Sistema', 1),
('lector', '$2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.', 'lector@itm.edu.co', 'Auditor de Consulta Académica', 1);
GO

DECLARE @AdminId INT = (SELECT id FROM dbo.usuario WHERE username = 'admin');
DECLARE @RolAdminId INT = (SELECT id FROM dbo.rol WHERE nombre = 'Administrador');
IF @AdminId IS NOT NULL AND @RolAdminId IS NOT NULL
BEGIN
    INSERT INTO dbo.rol_usuario (usuario_id, rol_id) VALUES (@AdminId, @RolAdminId);
END;

DECLARE @LectorId INT = (SELECT id FROM dbo.usuario WHERE username = 'lector');
DECLARE @RolLectorId INT = (SELECT id FROM dbo.rol WHERE nombre = 'Consulta');
IF @LectorId IS NOT NULL AND @RolLectorId IS NOT NULL
BEGIN
    INSERT INTO dbo.rol_usuario (usuario_id, rol_id) VALUES (@LectorId, @RolLectorId);
END;
GO

PRINT 'Esquema completo y semillas de Gestión Profesoral V4 desplegados exitosamente.';
GO
