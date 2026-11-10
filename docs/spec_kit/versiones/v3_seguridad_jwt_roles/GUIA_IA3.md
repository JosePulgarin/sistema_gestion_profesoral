# Guía de Asistencia con IA — Versión 3: Seguridad, JWT y Roles

> **Propósito:** Instrucciones de contexto y restricciones operativas para asistentes de Inteligencia Artificial (IA) durante la construcción de la Versión 3.  

---

## 1. Contexto del Proyecto

* **Repositorio:** `equipo-api/`
* **Proyecto .NET:** `equipo-api/ApiGestionProfesoral/ApiGestionProfesoral.csproj` (Target: `net9.0`, SDK: .NET 10).
* **Base de Datos:** SQL Server 2022 en Docker (`gestion_profesoral` en `localhost:11467`).
* **Metodología:** Spec-Driven Development (SDD). No programar nada que contradiga la especificación contenida en `docs/spec_kit/versiones/v3_seguridad_jwt_roles/`.

---

## 2. Reglas Estrictas e Innegociables para la IA

1. **Idioma y Nomenclatura:**
   - Código en C# (clases, métodos, propiedades, interfaces) en **español** con convención `PascalCase`.
   - Variables locales y parámetros en `camelCase`.
   - Propiedades serializadas a JSON estrictamente en **`snake_case`**.
   - Scripts y sentencias SQL en **español**.
2. **Criptografía y Contraseñas (Regla de Oro):**
   - **PROHIBIDO** almacenar contraseñas en texto claro o con algoritmos obsoletos (MD5, SHA-1, SHA-256 sin sal).
   - Utilizar siempre `BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11)` al registrar o actualizar usuarios.
   - Utilizar `BCrypt.Net.BCrypt.Verify(password, hash)` para validar contraseñas en el login.
3. **Pipeline de Seguridad en ASP.NET Core:**
   - En `Program.cs`, el orden de middlewares es crítico:
     ```csharp
     app.UseCors("PermitirTodo");
     app.UseAuthentication();
     app.UseAuthorization();
     app.MapControllers();
     ```
   - Nunca invertir el orden de `UseAuthentication()` y `UseAuthorization()`.
4. **Respuestas HTTP Semánticas de Seguridad:**
   - Si falta el token o las credenciales fallan: **`401 Unauthorized`**.
   - Si el usuario está autenticado pero su rol no tiene permiso: **`403 Forbidden`**.
   - Si los datos de entrada son inválidos o faltan campos obligatorios: **`422 Unprocessable Entity`**.
5. **Borrado Lógico Obligatorio:**
   - Jamás generar sentencias `DELETE FROM` físicas en BD.
   - Todo borrado es `UPDATE {tabla} SET activo = 0 WHERE {clave} = @clave AND activo = 1`.
   - Todo listado `GET` debe filtrar `WHERE activo = 1`.
6. **Cero Secretos en el Código:**
   - Leer credenciales y claves secretas desde variables de entorno (`DotNetEnv` / `Environment.GetEnvironmentVariable`).
   - Jamás quemar contraseñas de BD o claves JWT en código fuente o archivos versionados.

---

## 3. Mapa de Carpetas de Código

```text
ApiGestionProfesoral/
├── Controllers/         <- AuthController, UsuarioController, RolController y 16 de negocio
├── Modelos/             <- Clases de entidad (Usuario, Rol, RolUsuario, Docente, etc.)
├── Peticiones/          <- DTOs (LoginPeticion, UsuarioCrear, etc.)
├── Repositorios/        <- Interfaces e implementaciones SQL Server con ADO.NET
├── Servicios/           <- IServicioAuth, IServicioUsuario, IServicioRol y lógica de negocio
├── Excepciones/          <- Excepciones de dominio
├── wwwroot/             <- Interfaz SPA (index.html, gestion-profesoral-crud.html)
└── Program.cs           <- Configuración JWT, Swagger Bearer, DI y Middlewares
```
