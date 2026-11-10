# Plan Técnico Versión 3 (v3): Diseño e Inventario de Arquitectura

> **Módulo:** Gestión Profesoral  
> **Patrón:** Arquitectura en Capas con Inyección de Dependencias, Autenticación JWT y RBAC (C# / ASP.NET Core)  
> **Metodología:** Spec-Driven Development (SDD)  

---

## 1. Arquitectura de Software y Pipeline de Seguridad

Se mantiene la arquitectura limpia por capas de la v1 y v2, incorporando el middleware de seguridad de ASP.NET Core antes del enrutamiento a los controladores:

```text
HTTP Request
     │
     ▼
[UseCors("PermitirTodo")]
     │
     ▼
[UseAuthentication()] ──> Valida token JWT Bearer (Firma HMAC-SHA256, Issuer, Audience, Lifetime)
     │
     ▼
[UseAuthorization()]  ──> Evalúa Roles y Políticas ([Authorize], [Authorize(Roles = "Administrador")])
     │
     ▼
Controllers (HTTP) ──> Servicios (Negocio, Hashing BCrypt, Generación JWT) ──> Repositorios (ADO.NET / SQL) ──> SQL Server
```

### Principios Fundamentales en la v3:
1. **Pipeline de Seguridad Estricto:** `app.UseAuthentication()` debe ejecutarse **antes** de `app.UseAuthorization()`, garantizando que `HttpContext.User` contenga los claims antes de evaluar las políticas RBAC.
2. **Cero Secretos en Código:** La clave simétrica `JWT_SECRET`, emisor `JWT_ISSUER`, audiencia `JWT_AUDIENCE` y `DB_CONNECTION_STRING` se obtienen exclusivamente desde variables de entorno (`.env` local, `.env.example` en repo).
3. **Hashing con Sal Irreversible:** Ninguna contraseña se manipula en texto plano en la capa de datos. Todo hash se computa con `BCrypt.Net-Next` (factor de coste ≥ 11).
4. **Respeto a la Arquitectura por Capas:** Controladores libres de consultas SQL; lógica de emisión de JWT y verificación en servicios dedicados (`ServicioAuth`).

---

## 2. Inventario de Archivos que se Crean y Modifican

### 2.1 Archivos que se Crean

#### A. Capa de Modelos de Dominio (`Modelos/`)
1. `Rol.cs` (id, nombre, descripcion, activo, fecha_creacion)
2. `Usuario.cs` (id, username, password, email, nombre_completo, activo, fecha_creacion, fecha_actualizacion, roles)
3. `RolUsuario.cs` (usuario_id, rol_id)

#### B. Capa de DTOs y Peticiones (`Peticiones/`)
1. `LoginPeticion.cs` (username, password)
2. `LoginRespuesta.cs` (token, expiracion, usuario)
3. `UsuarioCrear.cs` (username, password, email, nombre_completo, rol_id)
4. `UsuarioActualizar.cs` (email, nombre_completo, password)
5. `RolCrear.cs` (nombre, descripcion)
6. `RolActualizar.cs` (nombre, descripcion)

#### C. Capa de Repositorios (`Repositorios/`)
1. `IRepositorioUsuario.cs` y `RepositorioUsuarioSqlServer.cs`
2. `IRepositorioRol.cs` y `RepositorioRolSqlServer.cs`

#### D. Capa de Servicios (`Servicios/`)
1. `IServicioAuth.cs` y `ServicioAuth.cs` (login, validación BCrypt, generación token JWT, claims)
2. `IServicioUsuario.cs` y `ServicioUsuario.cs`
3. `IServicioRol.cs` y `ServicioRol.cs`

#### E. Capa de Controladores (`Controllers/`)
1. `AuthController.cs` (`POST /api/login`, `GET /api/auth/perfil`, `POST /api/logout`)
2. `UsuarioController.cs` (CRUD administrativo, `[Authorize(Roles = "Administrador")]`)
3. `RolController.cs` (CRUD administrativo, `[Authorize(Roles = "Administrador")]`)

#### F. Base de Datos (`db/`)
1. `db/gestion_profesoral_v3.sql` (DDL de `rol`, `usuario`, `rol_usuario` y semillas iniciales con hashes BCrypt).

---

### 2.2 Archivos que Crecen / se Modifican

1. **`Program.cs`:**
   * Registro del servicio de autenticación `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)`.
   * Registro del servicio de autorización `AddAuthorization()`.
   * Configuración de Swagger UI con soporte `Bearer` (`AddSecurityDefinition` y `AddSecurityRequirement`).
   * Activación de middlewares `app.UseAuthentication()` y `app.UseAuthorization()`.
   * Registro de inyección de dependencias para `IServicioAuth`, `IRepositorioUsuario`, `IServicioUsuario`, `IRepositorioRol`, `IServicioRol`.
2. **`ApiGestionProfesoral.csproj`:**
   * Instalación de paquetes `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next`.
3. **`.env.example`:**
   * Adición de claves `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE`.
4. **Controladores de las 16 entidades de negocio:**
   * Adición del atributo `[Authorize]` a nivel de controlador.
   * Restricción en verbos de escritura (`POST`, `PUT`, `PATCH`, `DELETE`) para exigir rol con permisos de escritura (`Administrador`).
5. **Frontend (`wwwroot/index.html` y `gestion-profesoral-crud.html`):**
   * Integración de pantalla/modal de Login.
   * Manejo de sesión con token en `localStorage`.
   * Interceptor global en `fetch` para enviar `Authorization: Bearer <token>`.
   * Botón de Logout.
   * Menú dinámico y ocultamiento de botones de acción para rol `Consulta`.
