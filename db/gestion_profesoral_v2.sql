-- =============================================================================
-- Base de datos: gestion_profesoral
-- Módulo: Gestión Profesoral V2
-- Tablas incluidas (11 con Claves Foráneas):
--   1. docente (Entidad Corazón)
--   2. estudios_realizados (1:N)
--   3. evaluacion_docente (1:N)
--   4. reconocimiento (1:N)
--   5. experiecia (1:N)
--   6. apoyo_profesoral (1:1)
--   7. beca (1:1)
--   8. docente_departamento (N:M)
--   9. intereses_futuros (N:M)
--  10. red_docente (N:M)
--  11. estudio_ac (N:M)
-- =============================================================================

USE [gestion_profesoral];
GO

-- 1. Tabla: docente
IF OBJECT_ID('dbo.docente', 'U') IS NULL
BEGIN
    CREATE TABLE docente (
        cedula INT NOT NULL,
        nombres VARCHAR(60) NOT NULL,
        apellidos VARCHAR(60) NOT NULL,
        genero VARCHAR(12) NOT NULL,
        cargo VARCHAR(30) NOT NULL,
        fecha_nacimiento DATE NOT NULL,
        correo VARCHAR(70) NOT NULL,
        telefono VARCHAR(20) NOT NULL,
        url_cvlac VARCHAR(128) NOT NULL,
        fecha_actualizacion DATE NOT NULL,
        escalafon VARCHAR(45) NOT NULL,
        perfil VARCHAR(MAX) NOT NULL,
        cat_minciencia VARCHAR(45) NULL,
        conv_minciencia VARCHAR(45) NOT NULL,
        nacionalidaad VARCHAR(45) NOT NULL,
        linea_investigacion_principal INT NULL,
        activo BIT NOT NULL CONSTRAINT DF_docente_activo DEFAULT 1,
        CONSTRAINT PK_docente PRIMARY KEY (cedula),
        CONSTRAINT FK_docente_linea_investigacion FOREIGN KEY (linea_investigacion_principal) REFERENCES linea_investigacion(id)
    );
END
GO

-- 2. Tabla: estudios_realizados
IF OBJECT_ID('dbo.estudios_realizados', 'U') IS NULL
BEGIN
    CREATE TABLE estudios_realizados (
        id INT NOT NULL,
        titulo VARCHAR(45) NOT NULL,
        universidad VARCHAR(50) NOT NULL,
        fecha DATE NOT NULL,
        tipo VARCHAR(45) NOT NULL,
        ciudad VARCHAR(45) NOT NULL,
        docente INT NOT NULL,
        ins_acreditada TINYINT NOT NULL,
        metodologia VARCHAR(45) NOT NULL,
        perfil_egresado VARCHAR(MAX) NOT NULL,
        pais VARCHAR(45) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_estudios_realizados_activo DEFAULT 1,
        CONSTRAINT PK_estudios_realizados PRIMARY KEY (id),
        CONSTRAINT FK_estudios_realizados_docente FOREIGN KEY (docente) REFERENCES docente(cedula)
    );
END
GO

-- 3. Tabla: evaluacion_docente
IF OBJECT_ID('dbo.evaluacion_docente', 'U') IS NULL
BEGIN
    CREATE TABLE evaluacion_docente (
        id INT IDENTITY(1,1) NOT NULL,
        calificacion REAL NOT NULL,
        semestre VARCHAR(45) NOT NULL,
        docente INT NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_evaluacion_docente_activo DEFAULT 1,
        CONSTRAINT PK_evaluacion_docente PRIMARY KEY (id),
        CONSTRAINT FK_evaluacion_docente_docente FOREIGN KEY (docente) REFERENCES docente(cedula)
    );
END
GO

-- 4. Tabla: reconocimiento
IF OBJECT_ID('dbo.reconocimiento', 'U') IS NULL
BEGIN
    CREATE TABLE reconocimiento (
        id INT IDENTITY(1,1) NOT NULL,
        tipo VARCHAR(45) NOT NULL,
        fecha DATE NOT NULL,
        institucion VARCHAR(45) NOT NULL,
        nombre VARCHAR(45) NOT NULL,
        ambito VARCHAR(45) NOT NULL,
        docente INT NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_reconocimiento_activo DEFAULT 1,
        CONSTRAINT PK_reconocimiento PRIMARY KEY (id),
        CONSTRAINT FK_reconocimiento_docente FOREIGN KEY (docente) REFERENCES docente(cedula)
    );
END
GO

-- 5. Tabla: experiecia
IF OBJECT_ID('dbo.experiecia', 'U') IS NULL
BEGIN
    CREATE TABLE experiecia (
        id INT IDENTITY(1,1) NOT NULL,
        nombre_cargo VARCHAR(45) NOT NULL,
        institucion VARCHAR(45) NOT NULL,
        tipo VARCHAR(45) NOT NULL,
        fecha_inicio DATE NOT NULL,
        fecha_fin DATE NULL,
        docente INT NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_experiecia_activo DEFAULT 1,
        CONSTRAINT PK_experiecia PRIMARY KEY (id),
        CONSTRAINT FK_experiecia_docente FOREIGN KEY (docente) REFERENCES docente(cedula)
    );
END
GO

-- 6. Tabla: apoyo_profesoral (1:1)
IF OBJECT_ID('dbo.apoyo_profesoral', 'U') IS NULL
BEGIN
    CREATE TABLE apoyo_profesoral (
        estudios INT NOT NULL,
        con_apoyo TINYINT NOT NULL,
        institucion VARCHAR(45) NOT NULL,
        tipo VARCHAR(45) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_apoyo_profesoral_activo DEFAULT 1,
        CONSTRAINT PK_apoyo_profesoral PRIMARY KEY (estudios),
        CONSTRAINT FK_apoyo_profesoral_estudios FOREIGN KEY (estudios) REFERENCES estudios_realizados(id)
    );
END
GO

-- 7. Tabla: beca (1:1)
IF OBJECT_ID('dbo.beca', 'U') IS NULL
BEGIN
    CREATE TABLE beca (
        estudios INT NOT NULL,
        tipo VARCHAR(45) NOT NULL,
        institucion VARCHAR(80) NOT NULL,
        fecha_inicio DATE NOT NULL,
        fecha_fin DATE NULL,
        activo BIT NOT NULL CONSTRAINT DF_beca_activo DEFAULT 1,
        CONSTRAINT PK_beca PRIMARY KEY (estudios),
        CONSTRAINT FK_beca_estudios FOREIGN KEY (estudios) REFERENCES estudios_realizados(id)
    );
END
GO

-- 8. Tabla: docente_departamento (N:M)
IF OBJECT_ID('dbo.docente_departamento', 'U') IS NULL
BEGIN
    CREATE TABLE docente_departamento (
        docente INT NOT NULL,
        departamento INT NOT NULL,
        dedicacion VARCHAR(15) NOT NULL,
        modalidad VARCHAR(45) NOT NULL,
        fecha_ingreso DATE NOT NULL,
        fecha_salida DATE NULL,
        activo BIT NOT NULL CONSTRAINT DF_docente_departamento_activo DEFAULT 1,
        CONSTRAINT PK_docente_departamento PRIMARY KEY (docente, departamento),
        CONSTRAINT FK_docente_departamento_docente FOREIGN KEY (docente) REFERENCES docente(cedula),
        CONSTRAINT FK_docente_departamento_programa FOREIGN KEY (departamento) REFERENCES programa(id)
    );
END
GO

-- 9. Tabla: intereses_futuros (N:M)
IF OBJECT_ID('dbo.intereses_futuros', 'U') IS NULL
BEGIN
    CREATE TABLE intereses_futuros (
        docente INT NOT NULL,
        termino_clave VARCHAR(30) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_intereses_futuros_activo DEFAULT 1,
        CONSTRAINT PK_intereses_futuros PRIMARY KEY (docente, termino_clave),
        CONSTRAINT FK_intereses_futuros_docente FOREIGN KEY (docente) REFERENCES docente(cedula),
        CONSTRAINT FK_intereses_futuros_termino_clave FOREIGN KEY (termino_clave) REFERENCES termino_clave(termino)
    );
END
GO

-- 10. Tabla: red_docente (N:M)
IF OBJECT_ID('dbo.red_docente', 'U') IS NULL
BEGIN
    CREATE TABLE red_docente (
        red INT NOT NULL,
        docente INT NOT NULL,
        fecha_inicio DATE NOT NULL,
        fecha_fin VARCHAR(45) NULL,
        act_destacadas VARCHAR(MAX) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_red_docente_activo DEFAULT 1,
        CONSTRAINT PK_red_docente PRIMARY KEY (red, docente),
        CONSTRAINT FK_red_docente_red FOREIGN KEY (red) REFERENCES red(idr),
        CONSTRAINT FK_red_docente_docente FOREIGN KEY (docente) REFERENCES docente(cedula)
    );
END
GO

-- 11. Tabla: estudio_ac (N:M)
IF OBJECT_ID('dbo.estudio_ac', 'U') IS NULL
BEGIN
    CREATE TABLE estudio_ac (
        estudio INT NOT NULL,
        area_conocimiento VARCHAR(10) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_estudio_ac_activo DEFAULT 1,
        CONSTRAINT PK_estudio_ac PRIMARY KEY (estudio, area_conocimiento),
        CONSTRAINT FK_estudio_ac_estudio FOREIGN KEY (estudio) REFERENCES estudios_realizados(id),
        CONSTRAINT FK_estudio_ac_area_conocimiento FOREIGN KEY (area_conocimiento) REFERENCES area_conocimiento(id)
    );
END
GO
