# Equipo API — Módulo Gestión Profesoral (v4 — Final)

API REST del módulo **Gestión Profesoral** construida con ASP.NET Core (`.NET 9` / SDK `.NET 10`)
y **ADO.NET puro** (`Microsoft.Data.SqlClient`, sin ORM). Expone **19 tablas operativas**
(16 tablas de dominio profesoral + 3 tablas de seguridad y usuarios) y un **Dashboard Analítico con 10 consultas multitabla complejas** (mínimo 4 tablas por consulta), gobernadas mediante:
- **Autenticación (AuthN):** Tokens JWT firmados con clave secreta (`HMAC-SHA256`).
- **Control de Acceso Basado en Roles (RBAC / AuthZ):** Roles `Administrador` (control total y gestión de usuarios) y `Consulta` (lectura de entidades y acceso al dashboard analítico).
- **Almacenamiento Seguro:** Contraseñas hasheadas con salt mediante `BCrypt.Net-Next` (coste 11). Cero texto plano.
- **Identidad Corporativa y Accesibilidad:** Respaldada por `docs/MANUAL_DE_MARCA.md` y centralizada en `ApiGestionProfesoral/wwwroot/css/marca.css` con contraste WCAG AA verificado.
- **Frontend SPA / PWA:** Portal unificado con páginas públicas (Home, Servicios, Sobre Nosotros, Soporte, Contacto), consola de gestión de 19 tablas y Dashboard interactivo con Chart.js.
- **Swagger UI:** Documentación interactiva con soporte Bearer token (`Authorize`).

> 🌐 **Aplicación Web Desplegada en Producción:** [https://apigestionprofesoral-josepulgarin.runasp.net](https://apigestionprofesoral-josepulgarin.runasp.net)  
> 📑 **Swagger UI en Producción:** [https://apigestionprofesoral-josepulgarin.runasp.net/swagger](https://apigestionprofesoral-josepulgarin.runasp.net/swagger)  
> 🏷️ **Estado:** **Versión 4 (v4 Final) Completada y Desplegada en la Nube** (19 tablas operativas, 10 consultas analíticas complejas $\ge 4$ tablas con gráficos interactivos, manual de marca con WCAG AA, portal institucional y API en producción con HTTPS/SSL).

---

## Tabla de contenidos

- [Stack](#stack)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Requisitos previos](#requisitos-previos)
- [Configuración (.env)](#configuración-env)
- [Levantar la base de datos](#levantar-la-base-de-datos)
- [Ejecutar la API](#ejecutar-la-api)
- [Autenticación y Roles (RBAC)](#autenticación-y-roles-rbac)
- [Endpoints](#endpoints)
- [Contrato HTTP](#contrato-http)
- [Arquitectura](#arquitectura)
- [Pruebas](#pruebas)
- [Documentación](#documentación)

---

## Stack

| Herramienta / Paquete | Versión | Uso |
|---|---|---|
| ASP.NET Core Web API | net9.0 (SDK net10.0) | Framework de la API REST |
| ADO.NET (`Microsoft.Data.SqlClient`) | 6.1.4 | Acceso a datos (SQL parametrizado, sin ORM) |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 9.0.11 | Autenticación y validación de tokens JWT |
| `BCrypt.Net-Next` | 4.0.3 | Hashing criptográfico irreversible de contraseñas (coste 11) |
| `DotNetEnv` | 3.1.1 | Carga de variables de entorno (.env) |
| `Swashbuckle.AspNetCore` | 7.2.0 | Swagger UI con soporte Bearer Token |
| SQL Server | 2022 (Docker) | Motor de base de datos relacional (puerto 11467) |
| System.Text.Json | — | Serialización con `JsonNamingPolicy.SnakeCaseLower` |
| Frontend SPA | Vanilla HTML/CSS/JS | Interfaz gráfica servida desde `wwwroot/` |

---

## Estructura del repositorio

```
equipo-api/
├── ApiGestionProfesoral/        # La API
│   ├── Controllers/             # 5 controllers (6 rutas cada uno)
│   ├── Modelos/                 # Entidades de negocio
│   ├── Peticiones/              # DTOs Crear / Reemplazo / Actualizar
│   ├── Repositorios/            # Interfaz + implementación ADO.NET (SQL parametrizado)
│   ├── Servicios/               # Interfaz + implementación (validaciones de negocio)
│   ├── Excepciones/             # NoEncontradoExcepcion y manejos
│   ├── Program.cs               # Configuración, DI, manejo de errores
│   └── ApiGestionProfesoral.http# Kit de peticiones de prueba (30 endpoints)
├── db/
│   └── gestion_profesoral_v1.sql# Esquema de las 5 tablas (sin semilla)
├── docs/
│   ├── spec_kit/                # Guía, especificación, modelo de datos y contratos
│   │   └── versiones/v1_gestion_profesoral/
│   │       ├── 5_data_model.md  # Modelo de datos
│   │       ├── 6_contracts.md   # Contratos de la API (códigos HTTP + JSON)
│   │       └── 7_quickstart.md  # Puesta en marcha
│   ├── auditoria_v1.md          # Auditoría de secretos y verificación
│   └── liberacion_v1.md         # Checklist y comandos de cierre de v1
├── .env.example                 # Plantilla (no versionar .env)
├── docker-compose.yml           # SQL Server 2022 (puerto 11467)
└── .gitignore
```

---

## Requisitos previos

- **.NET SDK 10** (`dotnet --version` → `10.x`). La API usa `net10.0`.
- **SQL Server** disponible por alguna de estas vías:

  - **Opción A (recomendada): Docker** — levantar el contenedor del
    `docker-compose.yml` (puerto `11467`).
  - **Opción B: LocalDB** pedida por la cadena de conexión local
    (`Server=(localdb)\MSSQLLocalDB;...`).

- **git** y cliente de GitHub (`gh`) para la integración (opcional para correr local).

---

## Configuración (.env)

1. Copie la plantilla:

```bash
cp .env.example .env
```

2. Complete los valores reales:

```dotenv
# SQL Server en Docker (localhost:11467)
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=TU_CONTRASENA_AQUI;TrustServerCertificate=True;

# Contraseña del usuario sa para el contenedor docker-compose
MSSQL_SA_PASSWORD=TU_CONTRASENA_AQUI

# Configuración de Seguridad y Tokens JWT (V3)
JWT_SECRET=clave_secreta_super_segura_de_mas_de_32_caracteres_itm_2026!
JWT_ISSUER=ApiGestionProfesoral
JWT_AUDIENCE=GestionProfesoralApp
```

> ⚠️ `.env` está en `.gitignore`: **nunca se versiona**. `Program.cs` valida que existan estas variables al arrancar; si falta alguna, arroja una excepción explicativa inmediata.

---

## Levantar la base de datos

### 1. Iniciar SQL Server en Docker

```bash
docker compose up -d
```

### 2. Aplicar los scripts de migración (19 tablas)

Para inicializar la base de datos completa con las 19 tablas y usuarios semilla:

```bash
# 1. Esquema base V1 (5 tablas iniciales)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TU_CONTRASENA" -C -i /db/gestion_profesoral_v1.sql

# 2. Esquema relacional V2 (11 tablas con FK)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TU_CONTRASENA" -C -i /db/gestion_profesoral_v2.sql

# 3. Módulo de Seguridad V3 (tablas rol, usuario, rol_usuario y semillas hasheadas)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TU_CONTRASENA" -C -i /db/gestion_profesoral_v3.sql
```

Las semillas iniciales crean dos usuarios con contraseña `PasswordSegura123!` (hasheada en BCrypt coste 11):
- `admin` (Rol: `Administrador`)
- `lector` (Rol: `Consulta`)

---

## Ejecutar la API

```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj --launch-profile http
```

La API queda en `http://localhost:5156`.
- **Frontend SPA:** `http://localhost:5156/index.html` (o `http://localhost:5156/`)
- **Swagger UI:** `http://localhost:5156/swagger` (con botón `Authorize` para token Bearer)
- **Diagnóstico:** `http://localhost:5156/api`

Respuesta esperada de `/api`:

```json
{
  "mensaje": "API Gestión Profesoral funcionando",
  "version": "v3",
  "frontend": "http://localhost:5156/index.html",
  "contratos": "docs/spec_kit/versiones/v3_seguridad_jwt_roles/6_contracts.md"
}
```

En desarrollo, la documentación OpenAPI está disponible en:

```
http://localhost:5156/openapi/v1.json
```

---

## Endpoints

Cinco recursos, **6 rutas cada uno** (30 endpoints en total):

| Recurso | Clave en la URL | GET lista | GET por clave | POST | PUT | PATCH | DELETE |
|---|---|---|---|---|---|---|---|
| `area_conocimiento` | `id` (texto, ej. `1A01`) | `GET /api/area_conocimiento` | `GET /api/area_conocimiento/{id}` | `POST /api/area_conocimiento` | `PUT /api/area_conocimiento/{id}` | `PATCH /api/area_conocimiento/{id}` | `DELETE /api/area_conocimiento/{id}` |
| `termino_clave` | `termino` (texto) | `GET /api/termino_clave` | `GET /api/termino_clave/{termino}` | `POST /api/termino_clave` | `PUT /api/termino_clave/{termino}` | `PATCH /api/termino_clave/{termino}` | `DELETE /api/termino_clave/{termino}` |
| `linea_investigacion` | `id` (identity) | `GET /api/linea_investigacion` | `GET /api/linea_investigacion/{id}` | `POST /api/linea_investigacion` | `PUT /api/linea_investigacion/{id}` | `PATCH /api/linea_investigacion/{id}` | `DELETE /api/linea_investigacion/{id}` |
| `programa` | `id` (INT) | `GET /api/programa` | `GET /api/programa/{id}` | `POST /api/programa` | `PUT /api/programa/{id}` | `PATCH /api/programa/{id}` | `DELETE /api/programa/{id}` |
| `red` | `idr` (INT) | `GET /api/red` | `GET /api/red/{idr}` | `POST /api/red` | `PUT /api/red/{idr}` | `PATCH /api/red/{idr}` | `DELETE /api/red/{idr}` |

Ejemplos de cuerpo (snake_case):

```json
POST /api/area_conocimiento
{
  "id": "1A01",
  "gran_area": "Ingeniería",
  "area": "Sistemas",
  "disciplina": "Software"
}
```

```json
POST /api/linea_investigacion
{
  "nombre": "Ingeniería de software",
  "descripcion": "Métodos de construcción de software"
}
```

---

## Contrato HTTP

Reglas comunes de `docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md`:

- `GET` de lista: solo `activo = 1`. Lista vacía → `200` y `[]`.
- `GET` por clave inexistente **o inactiva** → `404`.
- `POST` y `PUT` con obligatorio ausente o inválido → `422`.
- `PUT`: reemplaza todas las columnas de negocio; la clave va en la URL; cuerpo parcial → `422`.
- `PATCH`: actualiza solo los campos presentes; cuerpo vacío → `400`.
- `DELETE`: borrado lógico (`activo = 0`) → `204`; clave inexistente o inactiva → `404`.
- Clave duplicada en `POST` → `400`.
- Un registro creado nace con `activo = 1`.

Formato de errores (manejado en `Program.cs`):

```json
{ "estado": 422, "mensaje": "Datos inválidos.", "errores": ["La gran área es obligatoria."] }
```

```json
{ "estado": 404, "mensaje": "No existe un área de conocimiento activa con id 'ZZ99'." }
```

---

## Arquitectura

Capas por entidad (patrón **molde** definido con `linea_investigacion`):

```
Controller → Servicio → Repositorio → SQL Server
```

- **Controller**: recibe la petición, decide el código HTTP (200/201/204/400/404/422).
- **Servicio**: validaciones de negocio y orquestación.
- **Repositorio**: ADO.NET puro (clase `SqlConnection`/`SqlCommand`/`SqlDataReader`
  con **SQL parametrizado**) — sin ORM.
- **DI**: cada repositorio y servicio se registra por su interfaz en `Program.cs`
  (`AddScoped`). Cada repositorio crea su propia conexión desde
  `DB_CONNECTION_STRING`.

Claves particulares respetadas (diferencias frente al molde):

| Entidad | Particularidad |
|---|---|
| `area_conocimiento` | `id` VARCHAR(10) que envía el cliente (`1A01`); duplicado → 400 |
| `termino_clave` | No hay `id`; la clave es el texto `termino` en la URL |
| `programa` | `id` INT que envía el cliente; 11 columnas de negocio |
| `red` | La clave se llama `idr` en la URL |

---

## Decisiones de diseño

- **ADO.NET puro (sin ORM)**: decisión del equipo para control total del SQL;
  no se usa Dapper, aunque el proyecto de referencia lo haya usado.
- **Serialización `snake_case`**: los DTO son PascalCase en C#, pero el JSON de
  entrada/salida usa `snake_case` (`gran_area`, `cant_graduados`,
  `termino_ingles`), configurado con `JsonNamingPolicy.SnakeCaseLower` en
  `Program.cs`. Sin esto, los campos no enlazaban y los POST/PUT válidos
  devolvían `422`.
- **Borrado lógico**: `DELETE` pone `activo = 0`; las listas y los por-clave
  filtran por `activo = 1`.
- **Manejo de errores centralizado**: `NoEncontradoExcepcion` → 404,
  `ArgumentException` → 400, cualquier otra → 500 (aplicado vía
  `UseExceptionHandler`).
- **Cero secretos en el repo**: `.env` ignorado; `.env.example` sin credenciales
  reales (ver `docs/auditoria_v1.md`).

---

## Pruebas

### Kit de peticiones

`ApiGestionProfesoral/ApiGestionProfesoral.http` contiene las **30 peticiones**
del contrato (6 rutas × 5 entidades). Se ejecuta desde Visual Studio Code con la
extensión *REST Client* o desde *JetBrains Rider*.

### Suite automatizada

Se verificó la v1 con una suite local (`37/37` casos OK) contra una BD LocalDB
recreada desde cero:

| Caso | Resultado |
|---|---|
| GET lista por entidad (200, solo activos) | ✔ |
| GET por clave inexistente (404) | ✔ |
| POST 201, duplicado 400 (cuando aplica), inválido 422 | ✔ |
| PUT 200 / parcial 422 | ✔ |
| PATCH 200 / cuerpo vacío 400 | ✔ |
| DELETE 204 / repetido 404 | ✔ |
| Semilla: 218 áreas y 191 programas activos | ✔ |

---

## Documentación

- `docs/spec_kit/versiones/v1_gestion_profesoral/1_constitucion.md` .. `8_tasks.md`
  — navegación, especificación, plan, investigación, modelo de datos y contratos.
- `docs/auditoria_v1.md` — auditoría de secretos y verificación de la v1.
- `docs/liberacion_v1.md` — checklist de cierre, comandos de PR/tag y cierre de issues.

---

## Cierre y liberación

Proceso documentado en `docs/liberacion_v1.md`:

1. Publicar la rama de integración y abrir PR a `main`.
2. Revisión/approval de un compañero (nadie mergea su propio PR).
3. Merge y crear el tag:

```bash
git checkout main
git pull origin main
git tag -a v1 -m "Versión 1 - Gestión Profesoral"
git push origin v1
```

4. (Opcional) Release notes:

```bash
gh release create v1 --title "Gestión Profesoral v1" --notes "CRUD de 5 tablas, borrado lógico, respuestas HTTP estándar."
```

5. Cerrar las issues #2, #3, #4 y #5 al confirmar la liberación.

---

## Versión 3 — Seguridad, Autenticación JWT y Roles (RBAC)

La V3 blinda todo el sistema incorporando seguridad perimetral, gestión de identidad y control de acceso basado en roles sobre las **19 entidades** del sistema:

| Grupo | Entidades | Acceso Rol Administrador | Acceso Rol Consulta |
|---|---|:---:|:---:|
| **Catálogos Base (v1)** | `area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red` | Lectura / Escritura | Solo Lectura (`GET`) |
| **Docente y Relaciones (v2)** | `docente`, `estudios_realizados`, `evaluacion_docente`, `reconocimiento`, `experiecia`, `apoyo_profesoral`, `beca`, `docente_departamento`, `intereses_futuros`, `red_docente`, `estudio_ac` | Lectura / Escritura | Solo Lectura (`GET`) |
| **Seguridad y Usuarios (v3)** | `usuario`, `rol`, `rol_usuario` | Control Total Exclusivo | Denegado (`403 Forbidden`) |

### Reglas de Seguridad y Criptografía
- **Autenticación Stateless (JWT):** Encabezado HTTP `Authorization: Bearer <token>` obligatorio para todas las operaciones protegidas.
- **Hashing Irreversible (BCrypt):** Contraseñas hasheadas mediante algoritmo BCrypt con coste 11 y sal criptográfica (`BCrypt.Net-Next`). Cero texto plano.
- **Respuestas Semánticas:**
  - `401 Unauthorized`: Token no enviado, expirado o credenciales inválidas.
  - `403 Forbidden`: Token válido pero el usuario no posee el rol necesario para la operación.
  - `422 Unprocessable Entity`: Cuerpos JSON incompletos o tipos incompatibles.
  - `400 Bad Request`: Violación de llaves foráneas (SQL Server 547) o duplicados.
  - `204 No Content`: Eliminación lógica exitosa (`activo = 0`).

---

## Ejecutar la versión actual (Windows / Linux)

### 1. Variables de entorno (.env)

Copie `.env.example` a `.env` y configure:

```dotenv
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=TU_CONTRASENA_AQUI;TrustServerCertificate=True;
MSSQL_SA_PASSWORD=TU_CONTRASENA_AQUI
JWT_SECRET=clave_secreta_super_segura_de_mas_de_32_caracteres_itm_2026!
JWT_ISSUER=ApiGestionProfesoral
JWT_AUDIENCE=GestionProfesoralApp
```

### 2. Iniciar SQL Server con Docker

```bash
docker compose up -d
```

Asegúrese de aplicar las migraciones en orden si es una base de datos nueva:
1. `db/gestion_profesoral_v1.sql`
2. `db/gestion_profesoral_v2.sql`
3. `db/gestion_profesoral_v3.sql` (Crea las tablas `rol`, `usuario`, `rol_usuario` y las semillas con hash BCrypt).

### 3. Iniciar la API REST

```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj --launch-profile http
```

La API escuchará en `http://localhost:5156`.
- Interfaz gráfica: [http://localhost:5156/index.html](http://localhost:5156/index.html)
- Swagger con Authorize: [http://localhost:5156/swagger](http://localhost:5156/swagger)
- Diagnóstico: [http://localhost:5156/api](http://localhost:5156/api)

Credenciales semilla para pruebas:
- **Administrador:** `admin` / `PasswordSegura123!`
- **Consulta:** `lector` / `PasswordSegura123!`

---

## Versión 4 — Dashboard Analítico, Identidad de Marca y Despliegue (v4 Final)

La V4 transforma el sistema en un producto de software integral listo para producción:
1. **10 Consultas Multitabla (≥ 4 tablas cada una):**
   - `GET /api/analitica/docentes-becados-programa`
   - `GET /api/analitica/formacion-area-conocimiento`
   - `GET /api/analitica/rendimiento-historico-programa`
   - `GET /api/analitica/redes-internacionales-programa`
   - `GET /api/analitica/alineacion-intereses-investigacion`
   - `GET /api/analitica/reconocimientos-programa`
   - `GET /api/analitica/apoyos-profesorales-inversion`
   - `GET /api/analitica/experiencia-vs-escalafon`
   - `GET /api/analitica/becarios-linea-investigacion`
   - `GET /api/analitica/distinciones-vs-evaluacion`
2. **Dashboard Visual con Chart.js:** Gráficos de barras, líneas, donas y tarjetas KPI interactivos.
3. **Manual de Identidad de Marca:** Documento [docs/MANUAL_DE_MARCA.md](docs/MANUAL_DE_MARCA.md) y tokens CSS en `ApiGestionProfesoral/wwwroot/css/marca.css` con contraste accesible WCAG AA.
4. **Páginas Institucionales Públicas:** Home, Productos/Servicios, Sobre Nosotros, Soporte/FAQ y Formulario de Contacto.
5. **PWA:** Soporte de instalación con `manifest.json`.
