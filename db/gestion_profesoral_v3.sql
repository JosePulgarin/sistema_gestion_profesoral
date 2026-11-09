-- =============================================================================
-- Base de datos: gestion_profesoral
-- Módulo: Gestión Profesoral V3 (Seguridad, JWT y Roles)
-- Tablas incluidas:
--   1. rol
--   2. usuario (contraseñas hasheadas con BCrypt coste >= 11)
--   3. rol_usuario (puente N:M)
-- =============================================================================

USE [gestion_profesoral];
GO

-- 1. Tabla: rol
IF OBJECT_ID('dbo.rol', 'U') IS NULL
BEGIN
    CREATE TABLE rol (
        id INT IDENTITY(1,1) PRIMARY KEY,
        nombre VARCHAR(100) NOT NULL UNIQUE,
        descripcion VARCHAR(MAX) NULL,
        activo BIT NOT NULL CONSTRAINT DF_rol_activo DEFAULT 1,
        fecha_creacion DATETIME NOT NULL CONSTRAINT DF_rol_fecha_creacion DEFAULT GETDATE()
    );
END
GO

-- 2. Tabla: usuario
IF OBJECT_ID('dbo.usuario', 'U') IS NULL
BEGIN
    CREATE TABLE usuario (
        id INT IDENTITY(1,1) PRIMARY KEY,
        username VARCHAR(100) NOT NULL UNIQUE,
        password VARCHAR(255) NOT NULL, -- Hasheada con BCrypt, JAMÁS texto plano
        email VARCHAR(150) NOT NULL UNIQUE,
        nombre_completo VARCHAR(200) NULL,
        activo BIT NOT NULL CONSTRAINT DF_usuario_activo DEFAULT 1,
        fecha_creacion DATETIME NOT NULL CONSTRAINT DF_usuario_fecha_creacion DEFAULT GETDATE(),
        fecha_actualizacion DATETIME NOT NULL CONSTRAINT DF_usuario_fecha_actualizacion DEFAULT GETDATE()
    );
END
GO

-- 3. Tabla: rol_usuario
IF OBJECT_ID('dbo.rol_usuario', 'U') IS NULL
BEGIN
    CREATE TABLE rol_usuario (
        usuario_id INT NOT NULL,
        rol_id INT NOT NULL,
        CONSTRAINT PK_rol_usuario PRIMARY KEY (usuario_id, rol_id),
        CONSTRAINT FK_rol_usuario_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
        CONSTRAINT FK_rol_usuario_rol FOREIGN KEY (rol_id) REFERENCES rol(id) ON DELETE CASCADE
    );
END
GO

-- =============================================================================
-- Semillas Iniciales Obligatorias (Seed Data)
-- =============================================================================

-- Inserción de roles base
IF NOT EXISTS (SELECT 1 FROM rol WHERE nombre = 'Administrador')
BEGIN
    INSERT INTO rol (nombre, descripcion, activo)
    VALUES ('Administrador', 'Acceso total de lectura, escritura y gestión de usuarios', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM rol WHERE nombre = 'Consulta')
BEGIN
    INSERT INTO rol (nombre, descripcion, activo)
    VALUES ('Consulta', 'Solo lectura sobre las 16 entidades de negocio', 1);
END
GO

-- Inserción de usuarios base (Contraseña: PasswordSegura123!)
-- Hash BCrypt (coste 11): $2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.
IF NOT EXISTS (SELECT 1 FROM usuario WHERE username = 'admin')
BEGIN
    INSERT INTO usuario (username, password, email, nombre_completo, activo)
    VALUES ('admin', '$2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.', 'admin@itm.edu.co', 'Administrador Principal', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM usuario WHERE username = 'lector')
BEGIN
    INSERT INTO usuario (username, password, email, nombre_completo, activo)
    VALUES ('lector', '$2a$11$Fj4I1Fzv8.PX5SceBd.6LeQFThJm6SYnZmMwWynBRWhxumlgcBBA.', 'lector@itm.edu.co', 'Auditor de Consulta', 1);
END
GO

-- Asignación de roles
-- Asignar rol Administrador a usuario 'admin'
DECLARE @AdminUserId INT = (SELECT id FROM usuario WHERE username = 'admin');
DECLARE @AdminRoleId INT = (SELECT id FROM rol WHERE nombre = 'Administrador');

IF @AdminUserId IS NOT NULL AND @AdminRoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM rol_usuario WHERE usuario_id = @AdminUserId AND rol_id = @AdminRoleId)
    BEGIN
        INSERT INTO rol_usuario (usuario_id, rol_id) VALUES (@AdminUserId, @AdminRoleId);
    END
END
GO

-- Asignar rol Consulta a usuario 'lector'
DECLARE @LectorUserId INT = (SELECT id FROM usuario WHERE username = 'lector');
DECLARE @ConsultaRoleId INT = (SELECT id FROM rol WHERE nombre = 'Consulta');

IF @LectorUserId IS NOT NULL AND @ConsultaRoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM rol_usuario WHERE usuario_id = @LectorUserId AND rol_id = @ConsultaRoleId)
    BEGIN
        INSERT INTO rol_usuario (usuario_id, rol_id) VALUES (@LectorUserId, @ConsultaRoleId);
    END
END
GO
