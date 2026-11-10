# Especificación Versión 3 (v3): Seguridad, JWT y Control de Acceso (RBAC)

> **Módulo:** Gestión Profesoral  
> **Estado:** En curso  
> **Metodología:** Spec-Driven Development (SDD)  
> **Lead de Autenticación & JWT:** Jose Manuel Pulgarin (Integrante 1)  

---

## 1. Propósito de la Versión

Blindar y gobernar el Módulo de **Gestión Profesoral** implementando una capa integral de **Seguridad, Autenticación (AuthN), Control de Acceso Basado en Roles (AuthZ / RBAC) y Gestión de Usuarios**. 

Tras haber completado exitosamente las 16 entidades de negocio en la **v1** (5 tablas maestras) y la **v2** (11 tablas relacionales), la **v3** asegura que:
1. Ninguna operación protegida pueda ejecutarse de forma anónima sin un token **JWT** emitido y firmado por la API (`Authorization: Bearer <token>`).
2. Se diferencien estrictamente los privilegios del sistema según el rol del usuario (`Administrador` vs `Consulta`).
3. Todas las contraseñas se almacenen de forma segura e irreversible mediante el algoritmo de derivación de claves con sal **BCrypt** (coste ≥ 11), erradicando el almacenamiento en texto plano.
4. Se incorporen al modelo relacional las 3 tablas de usuarios (`rol`, `usuario`, `rol_usuario`), totalizando **19 tablas operativas**.
5. Ningún secreto ni credencial sensible viva en el código fuente, gestionándose mediante variables de entorno (`.env` ignorado, `.env.example` público).
6. Se garantice la **no regresión acumulativa** sobre las 16 entidades previas entregadas en la v1 y v2.

---

## 2. Alcance del Sistema y Nuevas Entidades

### 2.1 Módulo de Identidad y Autenticación (Lead: Jose)
* **Emisión de Tokens JWT:** Algoritmo HMAC-SHA256 firmado con clave secreta (`JWT_SECRET`), con tiempo de expiración y claims semánticos:
  * `sub`: Identificador numérico del usuario (`id`).
  * `name` / `unique_name`: Nombre de usuario (`username`).
  * `email`: Correo electrónico institucional.
  * `role`: Rol(es) asignados al usuario (`ClaimTypes.Role`).
* **Verificación Criptográfica:** Hashing y verificación con `BCrypt.Net-Next` para validar contraseñas sin exponerlas jamás.
* **Controlador de Autenticación (`AuthController`):**
  * `POST /api/login`: Endpoint público para autenticación y obtención de JWT.
  * `GET /api/auth/perfil`: Endpoint protegido para recuperar los claims del usuario activo.
  * `POST /api/logout`: Endpoint autenticado de confirmación de cierre de sesión.
* **Frontend:** Pantalla/Modal de Login, guardado en `localStorage`, inyección automática de cabecera `Authorization: Bearer <token>` en llamadas `fetch`, y botón de Logout.

### 2.2 Módulo de Gestión de Usuarios y Roles (Lead: Integrante 2)
Incorporación de las 3 tablas finales del script del curso:
1. **`rol`**: Catálogo de roles del sistema (`Administrador`, `Consulta`).
2. **`usuario`**: Cuentas de usuario con contraseña hasheada y campos de auditoría (`fecha_creacion`, `fecha_actualizacion`, `activo`).
3. **`rol_usuario`**: Tabla puente N:M para vinculación de roles a usuarios.
* CRUD administrativo protegido con `[Authorize(Roles = "Administrador")]`.

### 2.3 Blindaje RBAC, Menú Dinámico y Regresión (Lead: Integrante 3)
* Decorador `[Authorize]` en los 16 controladores de negocio.
* Políticas de acceso:
  * Operaciones `GET`: Permitidas a `Administrador` y `Consulta`.
  * Operaciones de escritura (`POST`, `PUT`, `PATCH`, `DELETE`): Exclusivas de `Administrador`.
* Menú de navegación dinámico en Frontend y suite de no regresión (v1 + v2).

---

## 3. Modelo de Roles y Matriz RBAC

| Recurso / Endpoints | Acción HTTP | Rol `Administrador` | Rol `Consulta` | Anónimo (Sin Token) |
|---|---|:---:|:---:|:---:|
| `/api/login` | `POST` | Permitido (200) | Permitido (200) | **Permitido (Público)** |
| `/api/auth/perfil` | `GET` | Permitido (200) | Permitido (200) | 401 Unauthorized |
| `/api/auth/logout` | `POST` | Permitido (200) | Permitido (200) | 401 Unauthorized |
| **16 Tablas de Negocio (v1 + v2)** | `GET` (Listar / Detalle) | Permitido (200) | Permitido (200) | 401 Unauthorized |
| **16 Tablas de Negocio (v1 + v2)** | `POST`, `PUT`, `PATCH`, `DELETE` | **Permitido** (201/200/204) | **403 Forbidden** | 401 Unauthorized |
| `/api/usuario` y `/api/rol` | `GET` (Consultar) | Permitido (200) | **403 Forbidden** | 401 Unauthorized |
| `/api/usuario` y `/api/rol` | `POST`, `PUT`, `PATCH`, `DELETE` | **Permitido** (201/200/204) | **403 Forbidden** | 401 Unauthorized |
| `/api/usuario/{id}/roles` | Gestión de Roles | **Permitido** | **403 Forbidden** | 401 Unauthorized |

---

## 4. Historias de Usuario (User Stories)

### HU01: Inicio de Sesión y Emisión de Token JWT (Lead: Jose)
* **Como** usuario del sistema (Administrador o Consulta),  
* **Quiero** ingresar mi nombre de usuario y contraseña en el formulario de inicio de sesión,  
* **Para** obtener un token JWT que me permita interactuar con las operaciones de la API autorizadas para mi rol.  
* **Criterios de Aceptación:**
  1. Si las credenciales son válidas y el usuario está activo (`activo = 1`), la API responde `200 OK` con el token JWT, la fecha de expiración y el objeto con datos del usuario y sus roles.
  2. Si el usuario no existe, la contraseña no coincide con el hash BCrypt, o el usuario está inactivo (`activo = 0`), la API responde estrictamente con `401 Unauthorized` (`{ estado: 401, mensaje: "Credenciales inválidas." }`).
  3. Si la solicitud carece de `username` o `password`, responde `422 Unprocessable Entity`.
  4. En el Frontend, el token recibido se guarda en `localStorage` y se habilita la interfaz del dashboard.

### HU02: Inyección de Token y Consulta de Perfil Autenticado (Lead: Jose)
* **Como** usuario autenticado en la plataforma,  
* **Quiero** que mis peticiones HTTP viajen con mi credencial de autorización y poder consultar mi perfil actual,  
* **Para** que la API reconozca mi identidad de forma segura en cada llamada.  
* **Criterios de Aceptación:**
  1. El cliente HTTP adjunta automáticamente el encabezado `Authorization: Bearer <token>` en cada invocación saliente.
  2. El endpoint `GET /api/auth/perfil` lee los claims del token decodificado y retorna el `id`, `username`, `email` y `roles` del usuario autenticado.
  3. Si el token está ausente, manipulado o vencido, la API responde `401 Unauthorized`.

### HU03: Cierre de Sesión Seguro (Lead: Jose)
* **Como** usuario autenticado,  
* **Quiero** disponer de un botón de "Cerrar Sesión" (Logout),  
* **Para** invalidar mi sesión en el cliente y evitar que otra persona use mi cuenta en el mismo navegador.  
* **Criterios de Aceptación:**
  1. Al presionar "Cerrar Sesión", el frontend borra el token JWT y los datos de usuario de `localStorage`.
  2. Opcionalmente se notifica al endpoint `POST /api/logout`.
  3. La interfaz redirige o despliega inmediatamente la vista/modal de Login, bloqueando el acceso a los datos de negocio hasta una nueva autenticación.

### HU04: Restricción de Operaciones a Usuarios con Rol Consulta (RBAC 403)
* **Como** usuario con rol `Consulta`,  
* **Quiero** poder listar y consultar la información de las 16 entidades de gestión profesoral,  
* **Pero** no debo tener permitido crear, editar ni eliminar registros de ninguna entidad.  
* **Criterios de Aceptación:**
  1. Las peticiones `GET` a cualquiera de las 16 tablas responden `200 OK` con los datos correspondientes.
  2. Cualquier intento de enviar `POST`, `PUT`, `PATCH` o `DELETE` a cualquiera de las 16 tablas debe ser rechazado inmediatamente por el backend con código **`403 Forbidden`**.
  3. Cualquier intento de consultar `/api/usuario` o `/api/rol` debe ser rechazado inmediatamente con código **`403 Forbidden`**.

### HU05: Gestión Administrativa de Usuarios y Asignación de Roles
* **Como** usuario con rol `Administrador`,  
* **Quiero** registrar nuevos usuarios, inactivarlos y asignarles roles,  
* **Para** controlar quién accede a la plataforma y qué permisos ostenta.  
* **Criterios de Aceptación:**
  1. Al crear un usuario mediante `POST /api/usuario`, la contraseña enviada se hashea con BCrypt antes de ser insertada en la base de datos (nunca texto plano).
  2. El endpoint `POST /api/usuario/{id}/roles/{rolId}` permite vincular un rol a un usuario en la tabla puente `rol_usuario`.
  3. La inactivación (`DELETE /api/usuario/{id}`) ejecuta borrado lógico (`activo = 0`).

### HU06: Cero Secretos en Repositorio
* **Como** auditor del sistema y evaluador,  
* **Quiero** comprobar que ninguna contraseña, clave secreta de JWT ni cadena de conexión esté quemada en el código fuente,  
* **Para** certificar que el repositorio cumple con los más altos estándares de seguridad.  
* **Criterios de Aceptación:**
  1. El archivo `.env` está registrado en `.gitignore` y no existe en el historial de Git.
  2. Se provee un archivo `.env.example` público con las variables requeridas (`DB_CONNECTION_STRING`, `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE`).

---

## 5. Exclusiones Deliberadas (YAGNI para v3)

Siguiendo el principio de simplicidad y no anticipación de la Constitución:
* **No incluye:** Autenticación de doble factor (2FA) o recuperación de clave mediante envío de correos SMTP reales.
* **No incluye:** Esquema de refresh tokens con rotación asíncrona en base de datos (la sesión se gobierna mediante la vigencia configurada del JWT).
* **No incluye:** Migración a PostgreSQL o soporte multi-motor (alcance exclusivo de la **Versión 4**).

---

## 6. Criterios de Aceptación Globales y Definición de Terminado (DoD)

### Para el Subsistema de Autenticación de Jose (DoD - PR 1):
- [ ] Paquetes `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next` instalados e integrados.
- [ ] Middleware JWT configurado en `Program.cs` leyendo variables de entorno.
- [ ] Swagger UI configurado con definición de seguridad Bearer (botón Authorize funcional).
- [ ] Script inicial `db/gestion_profesoral_v3.sql` con DDL de tablas `rol`, `usuario`, `rol_usuario` y usuarios iniciales (`admin` y `lector`) con hashes válidos de BCrypt.
- [ ] `IServicioAuth` y `ServicioAuth` con validación de credenciales contra BD y generación de token firmado con claims (`sub`, `name`, `email`, `role`).
- [ ] `AuthController` con `POST /api/login`, `GET /api/auth/perfil` y `POST /api/logout`.
- [ ] Pantalla/modal de Login en `wwwroot/index.html` y `gestion-profesoral-crud.html`.
- [ ] Guardado del token en `localStorage` e interceptor automático en peticiones `fetch`.
- [ ] Botón de Logout funcional con purga de estado.
- [ ] Pruebas con `curl` y Swagger validando 200 OK con credenciales correctas y 401 Unauthorized ante credenciales erróneas.

### Para el Cierre Total de la Versión 3 (DoD - Tag v3):
- [ ] CRUD administrativo de usuarios y roles 100% operativo y protegido para `Administrador`.
- [ ] Matriz RBAC verificada: rol `Consulta` recibe 403 Forbidden en endpoints de escritura y módulo de usuarios.
- [ ] Suite de regresión acumulativa (v1 + v2) ejecutada con éxito mediante token Bearer.
- [ ] Tag formal `v3` sobre la rama `main` tras la integración de los 3 PRs.
