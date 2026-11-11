# Modelo de Datos Versión 3 (v3): Módulo de Seguridad y Usuarios

> **Módulo:** Gestión Profesoral  
> **Motor:** SQL Server 2022  
> **Regla transversal:** Soporte estricto de borrado lógico mediante `activo BIT DEFAULT 1`.  

---

## 1. Diagrama Entidad-Relación (ER) del Módulo de Seguridad

```mermaid
erDiagram
    usuario ||--o{ rol_usuario : "usuario_id"
    rol ||--o{ rol_usuario : "rol_id"

    usuario {
        int id PK "IDENTITY"
        varchar username UK "Nombre de usuario único"
        varchar password "Hash BCrypt irreversible (coste >= 11)"
        varchar email UK "Correo institucional único"
        varchar nombre_completo "Nombre y apellidos"
        bit activo "Borrado lógico (1=activo, 0=inactivo)"
        datetime fecha_creacion "Auditoría de alta"
        datetime fecha_actualizacion "Auditoría de última edición"
    }

    rol {
        int id PK "IDENTITY"
        varchar nombre UK "Nombre único (Administrador, Consulta)"
        varchar descripcion "Alcance del rol"
        bit activo "Borrado lógico (1=activo, 0=inactivo)"
        datetime fecha_creacion "Auditoría de alta"
    }

    rol_usuario {
        int usuario_id PK,FK "Referencia a usuario(id)"
        int rol_id PK,FK "Referencia a rol(id)"
    }
```

---

## 2. Definición Detallada de Entidades y Columnas

### 2.1 Tabla: `rol`
Almacena el catálogo de perfiles de autorización del sistema.

| Columna | Tipo de Dato | Nulabilidad | Restricción / Propiedad | Descripción |
|---|---|:---:|---|---|
| `id` | `INT` | NOT NULL | `PRIMARY KEY IDENTITY(1,1)` | Identificador autonumérico del rol. |
| `nombre` | `VARCHAR(100)` | NOT NULL | `UNIQUE` | Denominación del rol (`Administrador`, `Consulta`). |
| `descripcion` | `VARCHAR(MAX)` | NULL | - | Resumen de privilegios asignados. |
| `activo` | `BIT` | NOT NULL | `DEFAULT 1` | Indicador de borrado lógico. |
| `fecha_creacion` | `DATETIME` | NOT NULL | `DEFAULT GETDATE()` | Fecha y hora de registro en el sistema. |

---

### 2.2 Tabla: `usuario`
Almacena las credenciales y atributos de identidad de cada usuario.

| Columna | Tipo de Dato | Nulabilidad | Restricción / Propiedad | Descripción |
|---|---|:---:|---|---|
| `id` | `INT` | NOT NULL | `PRIMARY KEY IDENTITY(1,1)` | Identificador autonumérico del usuario. |
| `username` | `VARCHAR(100)` | NOT NULL | `UNIQUE` | Nombre de cuenta para inicio de sesión. |
| `password` | `VARCHAR(255)` | NOT NULL | Longitud para hash BCrypt | Cadena irreversible con sal (`$2a$11$...`). **Jamás texto plano**. |
| `email` | `VARCHAR(150)` | NOT NULL | `UNIQUE` | Correo electrónico de contacto institucional. |
| `nombre_completo` | `VARCHAR(200)` | NULL | - | Nombre real de la persona. |
| `activo` | `BIT` | NOT NULL | `DEFAULT 1` | Indicador de borrado lógico (1=activo, 0=bloqueado). |
| `fecha_creacion` | `DATETIME` | NOT NULL | `DEFAULT GETDATE()` | Fecha y hora de registro. |
| `fecha_actualizacion` | `DATETIME` | NOT NULL | `DEFAULT GETDATE()` | Fecha y hora de última modificación. |

---

### 2.3 Tabla Puente: `rol_usuario` (N:M)
Resuelve la relación muchos a muchos entre usuarios y roles.

| Columna | Tipo de Dato | Nulabilidad | Restricción / Propiedad | Descripción |
|---|---|:---:|---|---|
| `usuario_id` | `INT` | NOT NULL | `FK usuario(id) ON DELETE CASCADE` | Llave foránea hacia la tabla de usuarios. |
| `rol_id` | `INT` | NOT NULL | `FK rol(id) ON DELETE CASCADE` | Llave foránea hacia la tabla de roles. |

* **Llave Primaria Compuesta:** `PRIMARY KEY (usuario_id, rol_id)`.

---

## 3. Sentencia DDL Oficial (`db/gestion_profesoral_v3.sql`)

```sql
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
        password VARCHAR(255) NOT NULL,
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
```

---

## 4. Semillas Iniciales Obligatorias (Seed Data)

Para asegurar el inicio de pruebas sin dependencias externas:

1. **Roles del Sistema:**
   * ID 1: `Administrador` (Acceso total).
   * ID 2: `Consulta` (Solo lectura de las 16 tablas de negocio).
2. **Usuarios Iniciales:**
   * `admin` / Password: `PasswordSegura123!` (Asignado a rol `Administrador`).
   * `lector` / Password: `PasswordSegura123!` (Asignado a rol `Consulta`).
   * Ambas contraseñas insertadas directamente con su hash BCrypt de coste 11.

---

## 5. Correspondencia con la Implementación (Integrante 2)

### 5.1 Operaciones sobre el modelo

| Operación | Tabla(s) | Regla |
|---|---|---|
| Alta de usuario | `usuario` (+ `rol_usuario` opcional) | Transacción única; inserción de `rol_usuario` solo si llega `rol_id` válido y activo. |
| Reemplazo (PUT) | `usuario` | Actualiza `email`, `nombre_completo`, `password` (si viene) y `fecha_actualizacion`. |
| Actualización parcial (PATCH) | `usuario` | Construye el `SET` solo con los campos presentes y siempre refresca `fecha_actualizacion`. |
| Borrado lógico | `usuario`, `rol` | `UPDATE ... SET activo = 0`; nunca `DELETE` físico. |
| Asignación de rol | `rol_usuario` | `INSERT (usuario_id, rol_id)`; la PK compuesta evita duplicados. |
| Remoción de rol | `rol_usuario` | `DELETE` físico de la fila puente; el rol y el usuario permanecen activos. |

### 5.2 Consultas de lectura

* `GET /api/usuario` y `GET /api/usuario/{id}` usan `LEFT JOIN rol_usuario` + `LEFT JOIN rol` (`r.activo = 1`) y agrupan los roles por usuario en una sola lista.
* `GET /api/usuario` filtra `u.activo = 1`, consistente con el resto de entidades del sistema.
* `GET /api/rol` filtra `activo = 1` y ordena por `id`.
* `GET /api/usuario/{id}/roles` devuelve únicamente nombres de roles activos.

### 5.3 Integridad

* La PK compuesta `(usuario_id, rol_id)` garantiza la unicidad de la asignación; el intento de duplicado se traduce a `400`.
* Las claves foráneas con `ON DELETE CASCADE` solo actúan ante un borrado físico, que la API nunca ejecuta.
* Los duplicados en `usuario.username`, `usuario.email` y `rol.nombre` se traducen a `400` con mensaje legible.
