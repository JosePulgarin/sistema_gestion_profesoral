-- =============================================================================
-- Base de datos: gestion_profesoral
-- Módulo: Gestión Profesoral V1
-- Tablas incluidas:
--   1. area_conocimiento
--   2. termino_clave
--   3. linea_investigacion
--   4. programa
--   5. red
-- =============================================================================

IF DB_ID(N'gestion_profesoral') IS NULL
BEGIN
    CREATE DATABASE [gestion_profesoral];
END
GO

USE [gestion_profesoral];
GO

-- =============================================================================
-- Tabla: area_conocimiento
-- id es texto: admite códigos como 1A01
-- =============================================================================

CREATE TABLE area_conocimiento
(
    id VARCHAR(10) NOT NULL,
    gran_area VARCHAR(60) NOT NULL,
    area VARCHAR(60) NOT NULL,
    disciplina VARCHAR(200) NOT NULL,
    activo BIT NOT NULL
        CONSTRAINT DF_area_conocimiento_activo DEFAULT 1,

    CONSTRAINT PK_area_conocimiento
        PRIMARY KEY (id)
);
GO

-- =============================================================================
-- Tabla: termino_clave
-- =============================================================================

CREATE TABLE termino_clave
(
    termino VARCHAR(30) NOT NULL,
    termino_ingles VARCHAR(30) NULL,
    activo BIT NOT NULL
        CONSTRAINT DF_termino_clave_activo DEFAULT 1,

    CONSTRAINT PK_termino_clave
        PRIMARY KEY (termino)
);
GO

-- =============================================================================
-- Tabla: linea_investigacion
-- id generado automáticamente por SQL Server
-- =============================================================================

CREATE TABLE linea_investigacion
(
    id INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(45) NOT NULL,
    descripcion VARCHAR(256) NOT NULL,
    activo BIT NOT NULL
        CONSTRAINT DF_linea_investigacion_activo DEFAULT 1,

    CONSTRAINT PK_linea_investigacion
        PRIMARY KEY (id)
);
GO

-- =============================================================================
-- Tabla: programa
-- =============================================================================

CREATE TABLE programa
(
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
    activo BIT NOT NULL
        CONSTRAINT DF_programa_activo DEFAULT 1,

    CONSTRAINT PK_programa
        PRIMARY KEY (id)
);
GO

-- =============================================================================
-- Tabla: red
-- La clave se llama idr, no id
-- =============================================================================

CREATE TABLE red
(
    idr INT NOT NULL,
    nombre VARCHAR(45) NOT NULL,
    url VARCHAR(45) NOT NULL,
    pais VARCHAR(45) NOT NULL,
    activo BIT NOT NULL
        CONSTRAINT DF_red_activo DEFAULT 1,

    CONSTRAINT PK_red
        PRIMARY KEY (idr)
);
GO

PRINT 'Base gestion_profesoral y 5 tablas V1 creadas correctamente.';
GO