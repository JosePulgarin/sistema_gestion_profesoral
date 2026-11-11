# Guía y Hoja de Ruta — Versión 3: Módulo Gestión Profesoral

> **Documento de referencia y planificación diaria para la Versión 3 (v3)** del módulo **Gestión Profesoral** en el marco del proyecto *Aplicación y Servicios Web (ITM)* bajo la metodología **Spec-Driven Development (SDD)**.
> 
> *Abre este archivo diariamente durante el desarrollo de la v3 para comprobar tareas, contratos, validaciones y criterios de aceptación.*

---

## 1. Contexto y Objetivos de la Versión 3

Habiendo concluido exitosamente la **v1** (5 tablas base sin FK) y la **v2** (11 tablas relacionales con FK, alcanzando 16 tablas operativas), el sistema cuenta ya con todo el dominio del negocio.

El objetivo central de la **v3** es blindar y gobernar el sistema mediante **Seguridad, Autenticación (AuthN), Control de Acceso Basado en Roles (RBAC / AuthZ) y Gestión de Usuarios**, asegurando que:
1. Nadie acceda a operaciones protegidas sin un token válido emitido por la API (**JWT**).
2. Se diferencien estrictamente los permisos según el rol del usuario (un usuario de consulta no puede modificar datos; solo un administrador puede gestionar cuentas).
3. Todas las contraseñas se almacenen de forma irreversible y segura (**hasheadas**, jamás en texto plano).
4. Ningún secreto ni credencial viva dentro del código fuente (**cero secretos en Git**).
5. Las 16 tablas previas (**v1 + v2**) sigan funcionando al 100% mediante **pruebas de regresión obligatorias**.

---

## 2. Tecnologías y Stack del Proyecto

| Capa / Componente | Tecnología Seleccionada | Lineamientos Clave |
|---|---|---|
| **Backend (API REST)** | **C# / ASP.NET Core (.NET 9 / SDK .NET 10)** | Arquitectura en capas limpia (`Controllers` → `Servicios` → `Repositorios` con interfaces), SQL parametrizado mediante `Microsoft.Data.SqlClient` (ADO.NET, sin Dapper ni ORM), inyección de dependencias nativa, endpoints específicos por entidad (nada de APIs genéricas). |
| **Seguridad Backend** | `Microsoft.AspNetCore.Authentication.JwtBearer` + `BCrypt.Net-Next` | Manejo de tokens JWT firmados con clave secreta (`HMAC-SHA256`) y hashing seguro con salt para contraseñas. Configuración de Swagger UI con soporte `Bearer` token para pruebas interactivas. |
| **Base de Datos** | **SQL Server** (Base: `gestion_profesoral`) | 19 tablas en total (16 de gestión profesoral + 3 de usuarios). Script base en `db/gestion_profesoral_v3.sql`. |
| **Frontend** | SPA Vanilla HTML/CSS/JS (`wwwroot/index.html` y `gestion-profesoral-crud.html`) | Consumo estricto por HTTP a la API REST (el front **NUNCA** se conecta a la BD). Manejo de token JWT en cabecera `Authorization: Bearer <token>`, persistencia en `localStorage`, interceptor global en `fetch`, renderizado condicional de menú y formularios. |
| **Secretos y Configuración** | Variables de Entorno (`.env` local, `.env.example` en repo) | `DB_CONNECTION_STRING`, `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE` inyectados por entorno; `.env` ignorado en `.gitignore`. |

---

## 3. Modelo de Roles Óptimo para la v3

Para cumplir con la rúbrica y las reglas de [0_METODOLOGIA.md](ProyectosDeAula/docs/0_METODOLOGIA.md) y [modulo_gestion_profesoral.md](ProyectosDeAula/docs/modulo_gestion_profesoral.md) de forma limpia y sin sobreingeniería (siguiendo el principio YAGNI de la constitución), se definen **dos roles fundamentales y obligatorios**:

```mermaid
flowchart TD
    subgraph Roles del Sistema
        A["Administrador"]
        C["Consulta"]
    end

    subgraph Permisos sobre Tablas v1 y v2 (16 tablas)
        L1["Lectura (GET)"]
        E1["Escritura (POST, PUT, PATCH, DELETE)"]
    end

    subgraph Módulo de Usuarios v3 (rol, usuario, rol_usuario)
        ADM["CRUD Completo de Usuarios y Roles"]
    end

    A --> L1
    A --> E1
    A --> ADM

    C --> L1
    C -- "403 Forbidden" --> E1
    C -- "403 Forbidden" --> ADM
```

### Matriz de Acceso RBAC:

1. **`Administrador` (Admin):**
   * **Módulo Profesoral (16 tablas):** Acceso total de lectura (`GET`) y escritura (`POST`, `PUT`, `PATCH`, `DELETE`).
   * **Módulo de Usuarios (3 tablas):** Exclusividad absoluta. Es el **único** rol autorizado a listar, crear, actualizar o desactivar usuarios y asignar roles.
2. **`Consulta` (Auditor / Visitante):**
   * **Módulo Profesoral (16 tablas):** Acceso permitido **únicamente a lectura (`GET`)**.
   * Cualquier intento de modificar o crear datos (`POST`, `PUT`, `PATCH`, `DELETE`) debe retornar inmediatamente **`403 Forbidden`**.
   * No tiene acceso al módulo de usuarios ni visualiza las opciones administrativas en la interfaz.

*(Opcional de conveniencia para pruebas: un rol intermedio `Docente` o `Gestor` que permita escribir en las 16 tablas del módulo profesoral pero no tenga acceso al módulo de usuarios/roles).*

---

## 4. Las 3 Nuevas Tablas del Modelo de Datos (v3)

Se incorporan a la API las 3 tablas de gestión de usuarios mediante el script `db/gestion_profesoral_v3.sql`:

```sql
USE [gestion_profesoral];
GO

-- 1. Tabla de roles
IF OBJECT_ID('dbo.rol', 'U') IS NULL
BEGIN
    CREATE TABLE rol (
        id INT IDENTITY(1,1) PRIMARY KEY,
        nombre VARCHAR(100) NOT NULL UNIQUE,
        descripcion VARCHAR(MAX),
        activo BIT DEFAULT 1,
        fecha_creacion DATETIME DEFAULT GETDATE()
    );
END
GO

-- 2. Tabla de usuarios
IF OBJECT_ID('dbo.usuario', 'U') IS NULL
BEGIN
    CREATE TABLE usuario (
        id INT IDENTITY(1,1) PRIMARY KEY,
        username VARCHAR(100) NOT NULL UNIQUE,
        password VARCHAR(255) NOT NULL, -- Hasheada, JAMÁS texto plano
        email VARCHAR(150) NOT NULL UNIQUE,
        nombre_completo VARCHAR(200),
        activo BIT DEFAULT 1,
        fecha_creacion DATETIME DEFAULT GETDATE(),
        fecha_actualizacion DATETIME DEFAULT GETDATE()
    );
END
GO

-- 3. Tabla puente usuario-rol (N:M)
IF OBJECT_ID('dbo.rol_usuario', 'U') IS NULL
BEGIN
    CREATE TABLE rol_usuario (
        usuario_id INT NOT NULL,
        rol_id INT NOT NULL,
        PRIMARY KEY (usuario_id, rol_id),
        FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
        FOREIGN KEY (rol_id) REFERENCES rol(id) ON DELETE CASCADE
    );
END
GO
```

> [!CAUTION]
> **Regla de oro sobre contraseñas:** Guardar contraseñas en texto plano reprueba automáticamente el criterio de seguridad de la rúbrica. Se debe utilizar un algoritmo de derivación de claves con sal (`BCrypt` con coste ≥ 11).
> El script `db/gestion_profesoral_v3.sql` incluirá las semillas con contraseñas pre-hasheadas para `admin` (rol `Administrador`) y `lector` (rol `Consulta`).

---

## 5. Nuevos Endpoints y Contratos de la v3

### A. Autenticación y Sesión (`AuthController`)

| Verbo | Ruta | Permiso | Descripción |
|---|---|---|---|
| `POST` | `/api/login` | **Público** (Sin token) | Recibe `{ username, password }`. Valida credenciales contra `usuario` y `rol_usuario`. Si es válido, devuelve `{ token, expiracion, usuario: { id, username, email, nombre_completo, roles: [...] } }`. Si es erróneo → **401 Unauthorized**. |
| `POST` | `/api/logout` | **Autenticado** | Cierre de sesión (en frontend remueve el token almacenado; la API puede registrar auditoría o simplemente confirmar). |
| `GET` | `/api/auth/perfil` | **Autenticado** | Devuelve la información del usuario autenticado a partir de los claims del token JWT. |

### B. Gestión de Usuarios y Roles (Exclusivo `Administrador`)

Todos estos endpoints exigen cabecera `Authorization: Bearer <token>` y rol `Administrador` (de lo contrario responden **403 Forbidden**):

* **Roles:**
  * `GET /api/rol` — Listado de roles activos.
  * `GET /api/rol/{id}` — Detalle de rol.
  * `POST /api/rol` — Crear rol.
  * `PUT /api/rol/{id}` / `PATCH /api/rol/{id}` — Actualizar rol.
  * `DELETE /api/rol/{id}` — Borrado lógico (`activo = 0`).
* **Usuarios:**
  * `GET /api/usuario` — Listado de usuarios activos con sus roles asociados.
  * `GET /api/usuario/{id}` — Detalle del usuario.
  * `POST /api/usuario` — Registrar usuario (hashea la contraseña antes de insertar en BD).
  * `PUT /api/usuario/{id}` — Reemplazar datos del usuario.
  * `PATCH /api/usuario/{id}` — Modificación parcial (cambio de correo, nombre, o cambio de contraseña opcional).
  * `DELETE /api/usuario/{id}` — Borrado lógico (`activo = 0`).
* **Asignación de Roles (`rol_usuario`):**
  * `GET /api/usuario/{id}/roles` — Lista de roles del usuario.
  * `POST /api/usuario/{id}/roles/{rolId}` — Asignar rol a usuario.
  * `DELETE /api/usuario/{id}/roles/{rolId}` — Remover rol a usuario.

### C. Protección de las 16 Tablas de Negocio (v1 + v2)

* **Endpoints de Consulta (`GET`):** Requieren usuario autenticado (con rol `Administrador` o `Consulta`).
* **Endpoints de Modificación (`POST`, `PUT`, `PATCH`, `DELETE`):** Requieren rol `Administrador` (o rol con permisos de escritura). Si un usuario `Consulta` los invoca → **403 Forbidden**.

---

## 6. Organización del `spec_kit` para la v3

Siguiendo la metodología SDD ([0_METODOLOGIA.md](ProyectosDeAula/docs/0_METODOLOGIA.md)), **no se programa una sola línea de código sin antes tener su especificación cerrada**:

```
docs/spec_kit/
├── 1_constitution.md                       ← PERMANENTE: no se toca
└── versiones/
    ├── 0_mapa_versiones.md                 ← Se actualiza: v2 pasa a "Cerrada (tag v2)", v3 a "En curso"
    ├── v1_tablas_sin_fk/                   ← CONGELADA (tag v1)
    ├── v2_tablas_con_fk/                   ← CONGELADA (tag v2)
    └── v3_seguridad_jwt_roles/             ← NUEVA ESPECIFICACIÓN (el delta de la v3):
        ├── 2_spec.md                       ← Historias de usuario, alcance y criterios de aceptación (Login, RBAC, 403, etc.)
        ├── 3_plan.md                       ← Inventario de archivos (AuthController, UsuarioController, Middlewares, etc.)
        ├── 4_research.md                   ← Decisiones técnicas: BCrypt vs PBKDF2, expiración de tokens, estructura de Claims
        ├── 5_data_model.md                 ← Definición de rol, usuario y rol_usuario (campos, índices, claves)
        ├── 6_contracts.md                  ← Contratos exactos: /api/login, códigos 200, 401, 403, 422, JSON de respuesta
        ├── 7_quickstart.md                 ← Smoke test de seguridad con comandos curl paso a paso + regresión v1-v2
        ├── 8_tasks.md                      ← Tareas ordenadas: Tablas → Auth → RBAC → Front → Regresión
        ├── 9_checklist.md                  ← Verificación previa a programar
        └── GUIA_IA3.md                     ← Instrucciones para asistencia por IA
```

---

## 7. Qué cambia en la v3 con respecto a la v2

| Aspecto | En la v2 (Tablas con FK) | En la v3 (Seguridad, JWT y Roles) |
|---|---|---|
| **Acceso a la API** | Todos los endpoints eran públicos y anónimos. | **Endpoints protegidos**; se exige `Authorization: Bearer <token>` para operar. |
| **Manejo de Usuarios** | No existía el concepto de identidad ni usuarios. | Tabla `usuario`, `rol` y asignación `rol_usuario`. |
| **Almacenamiento de Claves** | No aplicaba. | Contraseñas **hasheadas con BCrypt**, nunca texto plano. |
| **Control de Permisos** | Todos podían ejecutar cualquier verbo. | **RBAC:** `Consulta` solo ejecuta `GET` (escritura da **403**); `Administrador` tiene control total. |
| **Frontend - Navegación** | Menú fijo con acceso abierto a las 16 entidades. | **Menú dinámico:** Muestra opciones según el rol; módulo de usuarios visible solo para `Administrador`. |
| **Frontend - Sesión** | Sin inicio de sesión ni estado de usuario. | Pantalla de **Login**, almacenamiento del token y botón de **Cerrar Sesión (Logout)**. |
| **Secretos** | Solo cadena de conexión a BD. | Cadena de conexión + **`JWT_SECRET`** obligatoriamente en variables de entorno. |
| **Volumen Total** | 16 entidades de negocio. | **16 entidades + 3 de usuarios (19 tablas en total) + módulo de Auth**. |
| **Pruebas de Regresión** | Se verificaba no romper las 5 tablas de la v1. | **Regresión acumulativa:** Las 16 tablas de v1 y v2 deben seguir operando correctamente con el token JWT. |

---

## 8. Lista de Tareas y Objetivos Específicos para el Día a Día

### Objetivo General
Implementar la versión 3 del módulo **Gestión Profesoral**, dotando al sistema de un mecanismo robusto de autenticación basada en tokens JWT, almacenamiento seguro de credenciales con hashing, control de acceso basado en roles (RBAC) para perfiles `Administrador` y `Consulta`, CRUD administrativo para las tablas de usuarios y roles, y menú adaptativo en el frontend, garantizando la regresión total de las 16 entidades de las versiones anteriores.

---

### Checklists de Implementación Diaria

#### Fase 1: Especificación y Base de Datos
* [ ] Crear la carpeta `docs/spec_kit/versiones/v3_seguridad_jwt_roles/` y redactar los documentos del 2 al 8.
* [ ] Actualizar `0_mapa_versiones.md` (v1 y v2 cerradas, v3 en curso).
* [ ] Crear el script `db/gestion_profesoral_v3.sql` con las 3 tablas (`rol`, `usuario`, `rol_usuario`) y semillas iniciales (`admin` y `lector`) con contraseñas hasheadas en BCrypt.
* [ ] Verificar que las tablas `rol`, `usuario` y `rol_usuario` estén creadas y pobladas en la base de datos `gestion_profesoral`.
* [ ] Actualizar el archivo `.env.example` en el repositorio incluyendo `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE` y `DB_CONNECTION_STRING`.
* [ ] Comprobar que `.env` esté debidamente listado en `.gitignore`.

#### Fase 2: Backend (C# / ASP.NET Core .NET 9 / SDK .NET 10)
* [ ] Instalar paquetes necesarios: `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next`.
* [ ] Configurar el servicio de autenticación JWT y autorización en `Program.cs` leyendo la clave secreta desde variables de entorno.
* [ ] Configurar Swagger UI en `Program.cs` para soportar autenticación por token `Bearer` (botón Authorize).
* [ ] Crear las entidades, peticiones e interfaces para `Usuario`, `Rol` y `RolUsuario`.
* [ ] Implementar `RepositorioUsuarioSqlServer`, `RepositorioRolSqlServer` y sus respectivos servicios.
* [ ] Implementar el servicio de generación y validación de tokens JWT (`IServicioAuth`, emitiendo claims de `sub`, `name`, `email` y `role`).
* [ ] Crear `AuthController` con los endpoints `POST /api/login` (emisión de token), `GET /api/auth/perfil` y `POST /api/logout`.
* [ ] Crear `UsuarioController` y `RolController` con sus operaciones CRUD protegidas exclusivamente con `[Authorize(Roles = "Administrador")]`.
* [ ] Configurar los controladores de las 16 tablas del dominio profesoral con `[Authorize]`, permitiendo `GET` a `Administrador` y `Consulta`, y restringiendo `POST/PUT/PATCH/DELETE` a roles con permisos de escritura.

#### Fase 3: Frontend (SPA Vanilla HTML/JS en `wwwroot/index.html` y `gestion-profesoral-crud.html`)
* [ ] Diseñar y construir la vista/modal de **Login** conectada a `POST /api/login`.
* [ ] Almacenar el token JWT recibido en el almacenamiento del navegador (`localStorage`).
* [ ] Implementar interceptor o cabecera global HTTP para adjuntar `Authorization: Bearer <token>` en cada petición `fetch`.
* [ ] Implementar la funcionalidad de **Logout**: limpiar el token almacenado y mostrar la vista de login.
* [ ] Sincronizar los cambios tanto en `index.html` como en `gestion-profesoral-crud.html`.
* [ ] Adaptar el **menú de navegación**:
  * Ocultar el módulo de gestión de usuarios/roles para usuarios con rol `Consulta`.
  * Mostrar las opciones de administración de usuarios y roles únicamente si el token contiene el rol `Administrador`.
* [ ] Crear las vistas para el CRUD de `usuario` y asignación de `rol` (solo accesibles para el administrador).
* [ ] Manejar respuestas `401 Unauthorized` (redirigir al login si el token expira) y `403 Forbidden` (mostrar alerta de permiso denegado en lugar de romper la app).

#### Fase 4: Pruebas, Regresión y Cierre Git
* [ ] **Prueba de Hasheo:** Verificar directamente en SQL Server que la columna `password` de `usuario` guarde un hash irreconocible (ej. `$2a$11$...`) y jamás la contraseña en texto claro.
* [ ] **Prueba de Control de Acceso (Smoke Test v3):**
  * Iniciar sesión como `Consulta` → verificar que puede consultar docentes, programas y estudios.
  * Con ese mismo usuario `Consulta`, intentar crear un registro mediante `POST` o `DELETE` → comprobar que la API responda **`403 Forbidden`**.
  * Con ese mismo usuario `Consulta`, intentar acceder a `/api/usuario` → comprobar que responda **`403 Forbidden`**.
  * Iniciar sesión como `Administrador` → verificar que puede crear usuarios, asignar roles y modificar cualquiera de las 16 tablas.
* [ ] **Suite de Regresión Acumulativa (v1 + v2):** Ejecutar las pruebas completas sobre las 16 tablas previas verificando que sigan operando correctamente con la autenticación activada.
* [ ] Realizar todo el trabajo en ramas personales de Git; abrir Pull Request hacia `main`.
* [ ] El encargado del main realiza revisión y merge del PR.
* [ ] Crear el tag formal de cierre: **`git tag v3`** sobre `main`.

---

## 9. Smoke Test Diario para la Terminal (Comandos `curl`)

Utiliza estos comandos en tu terminal para validar el backend en cualquier momento durante la construcción. Para la suite estricta que recorre las 16 entidades y falla si un endpoint no responde `200`, consulta [`7_quickstart.md`](spec_kit/versiones/v3_seguridad_jwt_roles/7_quickstart.md). La API local debe ejecutarse en `http://localhost:5156`.

```bash
# 1. Login exitoso como Administrador
ADMIN_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordSegura123!"}' | jq -r .token)

echo "Token Admin: $ADMIN_TOKEN"

# 2. Login como Usuario Consulta
CONSULTA_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"lector","password":"PasswordSegura123!"}' | jq -r .token)

echo "Token Consulta: $CONSULTA_TOKEN"

# 3. Usuario Consulta lee datos de v1 (Debe responder 200 OK)
curl -s -X GET http://localhost:5156/api/programa \
  -H "Authorization: Bearer $CONSULTA_TOKEN"

# 4. Usuario Consulta intenta escribir en v2 (DEBE responder 403 Forbidden)
curl -s -o /dev/null -w "%{http_code}\n" -X POST http://localhost:5156/api/docente \
  -H "Authorization: Bearer $CONSULTA_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"cedula":999999,"nombres":"Infiltrado"}'
# Esperado: 403

# 5. Usuario Consulta intenta ver usuarios (DEBE responder 403 Forbidden)
curl -s -o /dev/null -w "%{http_code}\n" -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $CONSULTA_TOKEN"
# Esperado: 403

# 6. Administrador gestiona usuarios (Debe responder 200 OK)
curl -s -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $ADMIN_TOKEN"

# 7. Regresión v1 y v2 con Admin (Debe responder 200 OK)
curl -s -X GET http://localhost:5156/api/area_conocimiento \
  -H "Authorization: Bearer $ADMIN_TOKEN"
curl -s -X GET http://localhost:5156/api/docente \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

---

> [!TIP]
> Recuerda: La entrega de la v3 se sustenta demostrando el funcionamiento de Swagger y Frontend con credenciales, la respuesta adecuada frente a accesos indebidos (`401` y `403`), y la evidencia de commits continuos en cada una de sus ramas personales.
