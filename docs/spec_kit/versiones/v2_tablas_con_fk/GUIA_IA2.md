# Guía de Asistencia con IA — Versión 2: Tablas con Claves Foráneas

> **Propósito:** Instrucciones de contexto y restricciones operativas para asistentes de Inteligencia Artificial (IA) durante la construcción de la Versión 2.

---

## 1. Contexto del Proyecto

* **Repositorio:** `equipo-api/`
* **Proyecto .NET:** `equipo-api/ApiGestionProfesoral/ApiGestionProfesoral.csproj`
* **Base de Datos:** SQL Server 2022 en Docker (`gestion_profesoral` en `localhost:11467`).
* **Metodología:** Spec-Driven Development (SDD). No programar nada que contradiga la especificación de `docs/spec_kit/versiones/v2_tablas_con_fk/`.

---

## 2. Reglas Estrictas para la IA

1. **Idioma y Nomenclatura:**
   - Código en C# (clases, métodos, propiedades, interfaces) en **español** con convención `PascalCase`.
   - Variables locales y parámetros en `camelCase`.
   - Propiedades serializadas a JSON estrictamente en **`snake_case`**.
   - Scripts y sentencias SQL en **español**.
2. **Cero Anticipación (YAGNI):**
   - **PROHIBIDO** crear tablas o endpoints de `usuario`, `rol`, `rol_usuario`.
   - **PROHIBIDO** implementar autenticación JWT, bcrypt, Identity o tokens. Todo esto pertenece a la V3.
3. **Borrado Lógico Obligatorio:**
   - Jamás generar sentencias `DELETE FROM` físicas.
   - Todo borrado es `UPDATE {tabla} SET activo = 0 WHERE {clave} = @clave AND activo = 1`.
   - Todo listado `GET` debe filtrar `WHERE activo = 1`.
4. **Seguridad e Inyección SQL:**
   - Usar siempre consultas parametrizadas con `SqlParameter`.
   - Jamás concatenar valores en cadenas SQL.
5. **Manejo de Errores FK:**
   - Capturar `SqlException` con número `547` y devolver `400 Bad Request` amigable.

---

## 3. Mapa de Carpetas de Código

```text
ApiGestionProfesoral/
├── Controllers/         <- Controladores REST
├── Modelos/             <- Clases de entidad de dominio
├── Peticiones/          <- DTOs (Crear, Reemplazo, Actualizar)
├── Repositorios/        <- Interfaces e implementaciones con ADO.NET
├── Servicios/           <- Interfaces e implementaciones con lógica de negocio
├── Excepciones/          <- Excepciones de dominio (ej. NoEncontradoExcepcion)
├── wwwroot/             <- Interfaz de usuario web (HTML + JS)
└── Program.cs           <- Inyección de dependencias y middlewares
```
