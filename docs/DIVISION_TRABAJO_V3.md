# Plan de División de Trabajo — Versión 3 (v3): Módulo Gestión Profesoral

> **Documento de asignación y coordinación de equipo (3 integrantes)** para la **Versión 3 (v3)** bajo la metodología **Spec-Driven Development (SDD)**.
> 
> *Basado en los objetivos y requerimientos de [GUIA_V3.md](GUIA_V3.md), [0_METODOLOGIA.md](ProyectosDeAula/docs/0_METODOLOGIA.md) y la rúbrica de evaluación.*

---

## 1. Principios de la División del Trabajo

Para garantizar el éxito del equipo y asegurar que **todos obtengan la máxima calificación en la sustentación individual (10% individual + 10% equipo)**:

1. **Rebanadas Verticales Completas:** Cada integrante asume tareas de **Backend (.NET 10)**, **Frontend** y **Documentación (Spec Kit)**. Nadie se queda programando solo una capa ni haciendo únicamente documentación.
2. **Entregables Cerrados y Autónomos:** Cada persona es dueña de un subsistema bien delimitado, evitando bloqueos mutuos y minimizando los conflictos de merge en Git.
3. **Flujo Estricto de Ramas:**
   * Cada integrante trabaja **únicamente en su rama** (`rama-jose`, `rama-integrante2`, `rama-integrante3`).
   * Nadie hace commits directos a `main`.
   * La integración a `main` se realiza mediante Pull Requests (PRs) revisados y probados.
4. **Evidencia Individual de Commits:** Commits pequeños, frecuentes y con mensajes descriptivos en español, demostrando la autoría de cada parte.

---

## 2. Gran Tabla Comparativa de Asignación

| Integrante | Rol en la v3 | Responsabilidad Backend (.NET 9 / SDK .NET 10) | Responsabilidad Frontend (SPA en `wwwroot/`) | Aporte al Spec Kit (`docs/spec_kit/`) | Criterio de "Terminado" (DoD) |
|---|---|---|---|---|---|
| **Integrante 1 (Jose)** | **Lead de Autenticación Core & JWT** | • Configuración de JwtBearer y variables de entorno en `Program.cs`.<br>• Configuración de Swagger UI con soporte `Bearer` (botón Authorize).<br>• Script inicial `db/gestion_profesoral_v3.sql` con 3 tablas y semillas con hash BCrypt.<br>• Servicio de emisión/validación de tokens (`IServicioAuth`).<br>• Servicio de hashing seguro (`BCrypt.Net-Next`).<br>• `AuthController` (`POST /api/login`, `GET /api/auth/perfil`, `POST /api/logout`). | • Pantalla/Modal de Login con validaciones en `index.html` y `gestion-profesoral-crud.html`.<br>• Almacenamiento seguro del token JWT en el cliente (`localStorage`).<br>• Interceptor/Cabecera HTTP global `Authorization: Bearer <token>` en todas las peticiones `fetch`.<br>• Botón y lógica de Logout (cierre de sesión). | • `2_spec.md` (Historias de usuario y criterios de aceptación de login/auth).<br>• `6_contracts.md` (Contratos de `/api/login` y respuestas 200, 401).<br>• `0_mapa_versiones.md` (Actualización de estados). | Login funcional de punta a punta. Swagger y Frontend autentican con JWT. El cliente almacena y envía el token Bearer automáticamente. |
| **Integrante 2** | **Lead de Gestión de Usuarios y Roles** | • Semillas en el script compartido `db/gestion_profesoral_v3.sql` con roles (`Administrador`, `Consulta`) y usuarios con hash BCrypt.<br>• Repositorios y servicios con SQL parametrizado mediante `Microsoft.Data.SqlClient` (ADO.NET) para `Usuario` y `Rol`.<br>• `UsuarioController` y `RolController` con CRUD completo.<br>• Asignación de roles (`rol_usuario`).<br>• Restricción estricta `[Authorize(Roles = "Administrador")]`. | • Vistas del módulo administrativo (CRUD de usuarios).<br>• Formulario para crear/editar usuarios y cambiar contraseña.<br>• Selector para asignar rol (`Administrador` / `Consulta`).<br>• Tabla listado de usuarios con badges de estado y roles. | • `3_plan.md` (Inventario de archivos creados y modificados).<br>• `5_data_model.md` (Especificación técnica de `rol`, `usuario` y `rol_usuario`). | Módulo administrativo de usuarios y roles 100% operativo en API y Front. Solo accesible por el rol `Administrador`. |
| **Integrante 3** | **Lead de RBAC, Menú Dinámico y Regresión** | • Proteger las 16 tablas del módulo profesoral (v1 y v2) con `[Authorize]`.<br>• Configurar políticas RBAC: `GET` permitido a `Administrador` y `Consulta`; escritura (`POST/PUT/PATCH/DELETE`) solo para administradores.<br>• Garantizar respuesta **`403 Forbidden`** ante escrituras no autorizadas. | • Menú de navegación dinámico según roles del token.<br>• Ocultar módulo de usuarios a usuarios con rol `Consulta`.<br>• Ocultar botones de crear/editar/eliminar para usuarios `Consulta`.<br>• Manejo visual amigable de errores `401 Unauthorized` y `403 Forbidden`. | • `4_research.md` (Decisiones técnicas de seguridad y RBAC).<br>• `7_quickstart.md` (Smoke test con comandos `curl`).<br>• `8_tasks.md` (Fases de ejecución).<br>• `9_checklist.md` (Control de calidad). | Las 16 tablas protegidas. Un usuario `Consulta` navega y lee pero no puede modificar (recibe 403). Regresión v1 y v2 en verde. |

---

## 3. Detalle Exhaustivo de Tareas por Integrante

### 👤 Integrante 1 (Jose): Arquitectura de Autenticación & Flujo de Login
*Objetivo:* Proporcionar el motor de identidad y el mecanismo con el que todo el sistema se autentica.

#### Tareas Base de Datos & Backend:
1. **Base de Datos & Semillas Iniciales:**
   * Crear el script base `db/gestion_profesoral_v3.sql` con la definición DDL de las 3 tablas (`rol`, `usuario`, `rol_usuario`) y semillas iniciales con contraseñas hasheadas (`BCrypt` coste 11) para `admin` (rol `Administrador`) y `lector` (rol `Consulta`).
2. **Instalación y Configuración:**
   * Instalar `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next`.
   * Configurar autenticación JWT en `Program.cs` extrayendo `JWT_SECRET`, `JWT_ISSUER` y `JWT_AUDIENCE` desde variables de entorno.
   * Configurar Swagger UI en `Program.cs` para admitir autenticación con token Bearer (`AddSecurityDefinition` / `AddSecurityRequirement`).
   * Actualizar archivo `.env.example` en la raíz con valores de referencia y verificar que `.env` esté ignorado en `.gitignore`.
3. **Lógica de Negocio y Seguridad:**
   * Crear interfaz `IServicioAuth` e implementarla en `ServicioAuth`.
   * Implementar consulta de credenciales contra la base de datos (usuario activo y sus roles asociados).
   * Implementar método de verificación de contraseñas (`BCrypt.Verify`).
   * Implementar método para generar token JWT firmado que incluya claims: `sub` (id), `name` (username), `email`, y los roles del usuario (`ClaimTypes.Role`).
4. **Controlador:**
   * Implementar `AuthController`:
     * `POST /api/login`: Valida usuario y contraseña; retorna 200 con el token y datos básicos del usuario, o 401 si las credenciales fallan.
     * `GET /api/auth/perfil`: Retorna los datos y roles del usuario logueado leyendo el token Bearer.
     * `POST /api/logout`: Endpoint descriptivo para cierre de sesión.

#### Tareas Frontend:
1. **Interfaz de Login:**
   * Crear la pantalla o modal de Login con campos de `username` y `password`, validaciones de formulario y mensajes de error claros ante un 401.
   * Sincronizar el diseño en `wwwroot/index.html` y `gestion-profesoral-crud.html`.
2. **Gestión del Estado de Autenticación:**
   * Al recibir la respuesta del login, almacenar el token en `localStorage`.
   * Configurar un interceptor HTTP en las funciones de `fetch` para adjuntar automáticamente el encabezado `Authorization: Bearer <token>` en todas las peticiones salientes.
   * Manejar respuestas `401 Unauthorized` limpiando el token y desplegando el login.
3. **Cierre de Sesión:**
   * Implementar botón de "Cerrar Sesión" en la barra de navegación que limpie el token y redirija al login.

---

### 👤 Integrante 2: Módulo Administrativo de Usuarios y Asignación de Roles
*Objetivo:* Construir el CRUD completo de las 3 tablas de usuarios y la asignación de perfiles, exclusivo para administradores.

#### Tareas Base de Datos & Backend:
1. **Base de Datos:**
   * Verificar en SQL Server la creación de las tablas `rol`, `usuario` y `rol_usuario` según el script oficial.
   * Mantener las semillas de los roles `Administrador` y `Consulta` y de los usuarios iniciales dentro del script oficial `db/gestion_profesoral_v3.sql`, evitando duplicar las inserciones en un segundo script.
2. **Capa de Datos y Negocio:**
   * Crear modelos y DTOs de peticiones: `UsuarioCrear`, `UsuarioActualizar`, `UsuarioRespuesta`, `RolCrear`, etc.
   * En `UsuarioCrear`, asegurar que la contraseña se hashee con `BCrypt.HashPassword` antes de guardarla en la base de datos (nunca texto claro).
   * Implementar interfaces, repositorios con SQL parametrizado mediante `Microsoft.Data.SqlClient` (ADO.NET) y servicios para:
     * `IRepositorioUsuario` / `RepositorioUsuarioSqlServer`
     * `IRepositorioRol` / `RepositorioRolSqlServer`
3. **Controladores:**
   * `UsuarioController` y `RolController` con sus rutas REST estándar:
     * Listar, obtener por ID, crear, actualizar y borrado lógico (`activo = 0`).
     * Endpoints de asignación: `POST /api/usuario/{id}/roles/{rolId}` y `DELETE /api/usuario/{id}/roles/{rolId}`.
   * Proteger todos estos endpoints con el atributo `[Authorize(Roles = "Administrador")]`. Si otro rol intenta consumirlos, la API debe responder `403 Forbidden`.

#### Tareas Frontend:
1. **Vistas de Administración:**
   * Crear la pantalla de listado de usuarios con tabla que muestre: username, nombre completo, email, estado (activo/inactivo) y roles asociados.
   * Formulario para crear nuevo usuario con validaciones de campos requeridos y formato de email.
   * Modal o vista para asignar/remover roles a un usuario.
2. **Protección de Rutas en Front:**
   * Restringir el acceso a estas pantallas únicamente a usuarios con rol `Administrador`.

---

### 👤 Integrante 3: Control de Acceso (RBAC), Menú Dinámico y Regresión
*Objetivo:* Blindar las 16 entidades previas, adaptar la interfaz según el rol del usuario y garantizar que nada de v1 y v2 se haya roto.

#### Tareas Backend:
1. **Blindaje de las 16 Tablas (v1 + v2):**
   * Abrir los controladores de las 16 entidades de negocio existentes (`DocenteController`, `ProgramaController`, `EstudiosRealizadosController`, etc.).
   * Añadir el decorador `[Authorize]` a nivel de controlador.
   * Configurar políticas de acceso:
     * Endpoints de lectura (`GET`): Accesibles para roles `Administrador` y `Consulta`.
     * Endpoints de escritura (`POST`, `PUT`, `PATCH`, `DELETE`): Exclusivos para `Administrador` (o roles con privilegios de escritura).
     * Validar que si un usuario con rol `Consulta` intenta ejecutar un `POST` o `DELETE`, la API responda inmediatamente **`403 Forbidden`**.

#### Tareas Frontend:
1. **Menú de Navegación Reactivo / Dinámico:**
   * Decodificar el token JWT para leer los roles del usuario activo.
   * Si el usuario es `Consulta`:
     * Ocultar del menú el acceso al módulo de administración de usuarios/roles.
     * En las vistas de las 16 tablas del módulo profesoral, ocultar o deshabilitar los botones de "Crear Nuevo", "Editar" y "Eliminar".
   * Si el usuario es `Administrador`:
     * Mostrar la totalidad de las opciones de menú y botones de acción.
2. **Manejo Global de Errores HTTP:**
   * Capturar respuestas `401 Unauthorized` (token inválido o expirado) para redirigir automáticamente al login con un mensaje informativo.
   * Capturar respuestas `403 Forbidden` para mostrar una alerta amigable ("No tienes permisos para realizar esta acción") sin romper la pantalla.

#### Tareas de Calidad y Pruebas:
1. **Suite de Regresión Acumulativa (v1 + v2):**
   * Ejecutar y documentar las pruebas sobre las 16 tablas originales demostrando que siguen respondiendo 200 OK cuando se incluye el token Bearer.
2. **Smoke Test Automatizado:**
   * Elaborar el script de pruebas rápidas con `curl` (documentado en `7_quickstart.md` y `GUIA_V3.md`) para validar el ciclo completo en menos de 2 minutos.

---

## 4. Cronograma y Orden de Integración (Sin Bloqueos)

Para evitar que los compañeros se queden esperando, el trabajo se sincroniza en 4 fases:

```mermaid
sequenceDiagram
    autonumber
    participant I1 as Integrante 1 (Jose - Auth)
    participant I2 as Integrante 2 (Usuarios/Roles)
    participant I3 as Integrante 3 (RBAC/Regresión)
    participant M as Rama Main

    Note over I1,I3: Fase 1: Especificación y Contratos Acordados
    I1->>I1: Configura JWT, BCrypt y AuthController
    I2->>I2: Crea CRUD Usuario/Rol con password hasheada
    I3->>I3: Prepara políticas de autorización y tests curl

    Note over I1,M: Fase 2: Primera Integración a Main
    I1->>M: PR 1: Núcleo de Autenticación y Login
    M-->>I2: Pull de main (obtiene JWT y Auth funcional)
    M-->>I3: Pull de main (obtiene middleware de Auth)

    Note over I2,M: Fase 3: Integración del Módulo Administrativo
    I2->>M: PR 2: CRUD de Usuarios y Roles protegidos
    M-->>I3: Pull de main

    Note over I3,M: Fase 4: Cierre, RBAC y Regresión
    I3->>M: PR 3: Blindaje 16 tablas, menú y regresión
    Note over M: Cierre formal: Tag v3 sobre main
```

### Reglas para no bloquearse durante el desarrollo:
* **Base Común:** El script DDL `db/gestion_profesoral_v3.sql` provee las 3 tablas y usuarios semilla iniciales con BCrypt, permitiendo que el login de Jose funcione de inmediato contra la base de datos sin depender de que el Integrante 2 termine su CRUD.
* **El Integrante 2** toma como base ese mismo esquema de base de datos para construir los modelos, DTOs, repositorios con SQL parametrizado mediante `Microsoft.Data.SqlClient` (ADO.NET) y controladores (`UsuarioController`, `RolController`) con protección `[Authorize(Roles = "Administrador")]`.
* **El Integrante 3** puede preparar la lógica de protección de rutas de las 16 tablas y las pruebas de `curl` utilizando el contrato de token definido en `GUIA_V3.md`.
* Una vez que **Jose (Integrante 1)** termine el PR 1 de autenticación, los demás hacen `git pull origin main` hacia sus ramas para tener los tokens reales listos y la seguridad activa en el pipeline.

---

## 5. Preparación para la Sustentación Individual (10% de la Nota)

Durante la sustentación con el profesor **Carlos Arturo Castro (`ccastro2050`)**, cada estudiante sustenta de forma individual respondiendo por su propia rama de Git:

* **Qué defiende el Integrante 1 (Jose):**
  * Explica cómo se valida el token JWT en el middleware de ASP.NET Core y cómo se configuran las variables de entorno sin quemar secretos en código.
  * Muestra el código del `AuthController` y cómo se usa `BCrypt` para verificar contraseñas.
  * Demuestra en el Frontend cómo se almacena el token y cómo viaja en el encabezado `Authorization: Bearer`.
* **Qué defiende el Integrante 2:**
  * Abre la base de datos SQL Server y demuestra que las contraseñas en la tabla `usuario` están hasheadas (nunca texto plano).
  * Muestra los repositorios de usuarios y roles con consultas SQL parametrizadas y la asignación en `rol_usuario`.
  * Demuestra en Swagger y en Frontend que un usuario sin rol `Administrador` recibe `403 Forbidden` si intenta invocar cualquier endpoint de usuarios o roles.
* **Qué defiende el Integrante 3:**
  * Demuestra la matriz RBAC: inicia sesión con el usuario `Consulta` y muestra que puede listar docentes (200 OK), pero al intentar crear o editar uno, la API responde inmediatamente `403 Forbidden`.
  * Muestra cómo el menú del Frontend reacciona dinámicamente ocultando opciones administrativas y botones de edición.
  * Ejecuta el smoke test / suite de regresión demostrando que las 16 tablas de v1 y v2 funcionan perfectamente.
