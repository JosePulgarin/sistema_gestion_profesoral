# Plan de Tareas de Construcción — V3 Seguridad, JWT y Roles

> **Flujo:** Metodología SDD — Flujo de Trabajo en 3 Frentes Integrados (**Jose**, **Integrante 2**, **Integrante 3**).  
> **Regla innegociable:** No se avanza a la programación sin antes tener la especificación cerrada (Spec Kit completo).

---

## Fase 0 — Especificación y Gobernanza (Spec Kit v3)
- [x] Actualizar `docs/spec_kit/versiones/0_mapa_versiones.md` (v3 en curso).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/2_spec.md` (Alcance, historias de usuario, RBAC).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/3_plan.md` (Arquitectura, pipeline, inventario de archivos).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/4_research.md` (Decisiones ADR: BCrypt, JWT, claims, expiración).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/5_data_model.md` (Modelo ER de usuario, rol, rol_usuario, DDL y semillas).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/6_contracts.md` (Contratos JSON, /api/login, códigos 401 y 403).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/7_quickstart.md` (Smoke test con curl y regresión).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/8_tasks.md` (Desglose de tareas por fases).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/9_checklist.md` (Compuerta 3 de revisión).
- [x] Redactar `docs/spec_kit/versiones/v3_seguridad_jwt_roles/GUIA_IA3.md` (Directrices para copilotos de IA).

---

## Fase 1 — Infraestructura y Base de Datos Inicial
- [x] Crear el script `db/gestion_profesoral_v3.sql` con la creación de `rol`, `usuario`, `rol_usuario` y columna `activo`.
- [x] Incorporar en el script las semillas iniciales con hashes BCrypt para `admin` (Administrador) y `lector` (Consulta).
- [x] Aplicar el script en el contenedor Docker de SQL Server y verificar la existencia de las 19 tablas operativas.

---

## Fase 2 — Bloque de Jose (Integrante 1): Núcleo de Autenticación & JWT (PR 1)
- [x] Instalar paquetes NuGet: `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next`.
- [x] Actualizar `.env.example` con variables `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE`.
- [x] Configurar autenticación y autorización en `Program.cs` (`AddAuthentication`, `AddJwtBearer`, `AddAuthorization`).
- [x] Configurar Swagger UI en `Program.cs` para admitir autenticación `Bearer` (botón Authorize).
- [x] Activar middlewares `app.UseAuthentication()` y `app.UseAuthorization()`.
- [x] Crear DTOs de autenticación (`LoginPeticion`, `LoginRespuesta`).
- [x] Implementar `IServicioAuth` y `ServicioAuth`:
  - Validación de existencia de usuario activo en SQL Server.
  - Verificación de contraseña mediante `BCrypt.Verify`.
  - Generación de token JWT firmado (HMAC-SHA256) con claims `sub`, `name`, `email` y `role`.
- [x] Crear `AuthController` con rutas:
  - `POST /api/login` (público).
  - `GET /api/auth/perfil` (autenticado).
  - `POST /api/logout` (autenticado).
- [x] **Frontend (Jose):**
  - Diseñar modal/pantalla de Login en `wwwroot/index.html` y sincronizar en `gestion-profesoral-crud.html`.
  - Almacenar token en `localStorage`.
  - Implementar interceptor HTTP en las llamadas `fetch` para enviar `Authorization: Bearer <token>`.
  - Añadir botón de "Cerrar Sesión" (Logout) con purga de estado.
- [x] Ejecutar smoke test de login y verificar compilación limpia (`dotnet build`).
- [x] Abrir Pull Request hacia `main` (PR 1: Núcleo de Auth).

---

## Fase 3 — Bloque de Integrante 2: Módulo Administrativo de Usuarios y Roles (PR 2)
- [x] Implementar modelos de entidad `Usuario`, `Rol`, `RolUsuario`.
- [x] Crear DTOs de creación y actualización para usuarios y roles.
- [x] Implementar `IRepositorioUsuario` / `RepositorioUsuarioSqlServer` e `IRepositorioRol` / `RepositorioRolSqlServer` con SQL parametrizado mediante ADO.NET.
- [x] Implementar `IServicioUsuario` / `ServicioUsuario` asegurando el hasheo de contraseñas con `BCrypt.HashPassword` al crear usuarios.
- [x] Crear `UsuarioController` y `RolController` protegidos con `[Authorize(Roles = "Administrador")]`.
- [x] Implementar endpoints de asignación y remoción de roles (`POST/DELETE /api/usuario/{id}/roles/{rolId}`).
- [x] **Frontend (Integrante 2):**
  - Construir pantallas de administración de usuarios (listado, creación, edición, asignación de roles).
- [x] Verificar el CRUD y las restricciones por rol con SQL Server y pruebas HTTP.
- [x] Abrir Pull Request hacia `main` (PR 2: Módulo Administrativo).

---

## Fase 4 — Bloque de Integrante 3: RBAC 16 Tablas, Menú Dinámico y Regresión (PR 3)
- [x] Proteger los 16 controladores de negocio con `[Authorize]`.
- [x] Configurar restricción en operaciones de escritura (`POST`, `PUT`, `PATCH`, `DELETE`) para responder estrictamente **`403 Forbidden`** al rol `Consulta`.
- [x] **Frontend (Integrante 3):**
  - Adaptar menú de navegación para ocultar módulo de usuarios a usuarios con rol `Consulta`.
  - Ocultar o deshabilitar botones de crear, editar y eliminar para el rol `Consulta`.
  - Manejo amigable de alertas ante errores `401` y `403`.
- [x] Ejecutar la suite completa de no regresión sobre las 16 tablas originales.
- [x] Abrir Pull Request hacia `main` (PR 3: RBAC y Regresión).

---

## Fase 5 — Cierre y Tag v3 en Git
- [x] Revisión final en `main` integrando los 3 PRs.
- [x] Generación del tag formal: `git tag v3`.
