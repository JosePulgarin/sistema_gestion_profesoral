# Equipo API — Módulo Gestión Profesoral (v1)

API REST del módulo **Gestión Profesoral** construida con ASP.NET Core (`.NET 10`)
y **ADO.NET puro** (sin ORM). Expone un CRUD completo de 5 tablas con borrado
lógico, respuestas HTTP estándar y serialización `snake_case`.

> Estado: **v1 cerrada y verificada** (build 0 errores, suite de pruebas 37/37).
> Integración final vía PR a `main` según `docs/liberacion_v1.md`.

---

## Tabla de contenidos

- [Stack](#stack)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Requisitos previos](#requisitos-previos)
- [Configuración (.env)](#configuracion-env)
- [Levantar la base de datos](#levantar-la-base-de-datos)
- [Cargar la semilla](#cargar-la-semilla)
- [Ejecutar la API](#ejecutar-la-api)
- [Endpoints](#endpoints)
- [Contrato HTTP](#contrato-http)
- [Arquitectura](#arquitectura)
- [Decisiones de diseño](#decisiones-de-diseño)
- [Pruebas](#pruebas)
- [Documentación](#documentación)
- [Cierre y liberación](#cierre-y-liberación)

---

## Stack

| Herramienta | Versión | Uso |
|---|---|---|
| ASP.NET Core Web API | net10.0 | Framework de la API |
| ADO.NET (`Microsoft.Data.SqlClient`) | 7.0.2 | Acceso a datos (SQL parametrizado, sin ORM) |
| `DotNetEnv` | 3.2.0 | Carga de `.env` (cadena de conexión) |
| `Microsoft.AspNetCore.OpenApi` | 10.0.11 | Documentación OpenAPI (desarrollo) |
| SQL Server | 2022 (Docker) o LocalDB | Motor de base de datos |
| System.Text.Json | — | Serialización con `JsonNamingPolicy.SnakeCaseLower` |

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
```

Para LocalDB (desarrollo local sin Docker):

```dotenv
DB_CONNECTION_STRING=Server=(localdb)\MSSQLLocalDB;Database=gestion_profesoral;Integrated Security=true;TrustServerCertificate=True;
```

> ⚠️ `.env` está en `.gitignore`: **nunca se versiona**. `docker-compose.yml`
> lee `MSSQL_SA_PASSWORD` de `.env`; si falta, el contenedor no arranca.

---

## Levantar la base de datos

### Opción A: SQL Server en Docker

```bash
docker compose up -d
```

### Opción B: LocalDB (Windows)

```powershell
SqlLocalDB.exe start MSSQLLocalDB
```

### Crear las 5 tablas

Ejecute el script de esquema dentro de la BD `gestion_profesoral`:

```bash
# La DB se crea sola si no existe; el script crea las 5 tablas
# (area_conocimiento, termino_clave, linea_investigacion, programa, red)
```

El script `db/gestion_profesoral_v1.sql` se puede ejecutar desde SQL Server
Management Studio o desde la propia conexión (por ejemplo, con `sqlcmd` o el
equivalente de su herramienta).

---

## Cargar la semilla

La semilla **no está incluida en el script SQL** (decisión documentada). Contiene
los datos oficiales del Excel `Base de Datos v6.xlsx` del proyecto:

- `area_conocimiento`: **218 registros** (por ejemplo `1A01` Matemáticas).
- `programa`: **191 registros** (por ejemplo `10101` Administración de Empresas).

Para reproducir la BD con datos, la semilla se carga manualmente (INSERTs
generados a partir del Excel oficial). El resto de tablas nacen vacías.

---

## Ejecutar la API

```bash
cd ApiGestionProfesoral
dotnet run --launch-profile http
```

La API queda en `http://localhost:5156`. Compruebe el estado:

```bash
curl http://localhost:5156/
```

Respuesta esperada:

```json
{
  "mensaje": "API Gestión Profesoral funcionando",
  "version": "v1",
  "contratos": "docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md"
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

## Versión 2 — Tablas con claves foráneas

La V2 conserva los cinco catálogos de la V1 y añade once tablas relacionadas. La API expone endpoints REST para administrar las entidades, valida la integridad referencial y el frontend usa listas desplegables para seleccionar registros relacionados. En total, el módulo contempla dieciséis tablas.

| Grupo | Entidades |
|---|---|
| Catálogos V1 | `area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red` |
| Docente y relaciones 1:N | `docente`, `estudios_realizados`, `evaluacion_docente`, `reconocimiento`, `experiecia` |
| Relaciones 1:1 | `apoyo_profesoral`, `beca` |
| Relaciones N:M | `docente_departamento`, `intereses_futuros`, `red_docente`, `estudio_ac` |

Las relaciones N:M usan claves compuestas; los errores de integridad referencial de SQL Server se traducen a HTTP 400. La V2 mantiene el borrado lógico y excluye autenticación, usuarios y JWT, reservados para una versión futura.

La especificación completa está en [`docs/spec_kit/versiones/v2_tablas_con_fk/`](docs/spec_kit/versiones/v2_tablas_con_fk/), en particular el [modelo de datos](docs/spec_kit/versiones/v2_tablas_con_fk/5_data_model.md), los [contratos HTTP](docs/spec_kit/versiones/v2_tablas_con_fk/6_contracts.md) y el [quickstart y smoke test](docs/spec_kit/versiones/v2_tablas_con_fk/7_quickstart.md).

## Ejecutar la versión actual (Windows)

Siga estos pasos desde la raíz del repositorio. La API requiere **.NET SDK 9** (`ApiGestionProfesoral.csproj` apunta a `net9.0`), Docker Desktop y una base SQL Server.

### 1. Configurar las credenciales locales

En PowerShell:

```powershell
Copy-Item .\.env.example .\.env
notepad .\.env
```

Edite `.env` y configure la misma contraseña segura para SQL Server en ambas variables. Ejemplo de formato:

```dotenv
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=SU_CONTRASENA;TrustServerCertificate=True;
MSSQL_SA_PASSWORD=SU_CONTRASENA
```

Reemplace `SU_CONTRASENA` por un valor local que cumpla los requisitos de SQL Server. No comparta ni versione `.env`.

### 2. Iniciar SQL Server con Docker

Inicie Docker Desktop y espere a que el motor esté disponible. Después, desde la raíz del repositorio:

```powershell
docker compose up -d
docker compose ps
```

Compruebe que `gestion-profesoral-sqlserver` está en ejecución y publica el puerto `11467`.

### 3. Crear el esquema de base de datos

Con SQL Server Management Studio (SSMS), conéctese a `localhost,11467` usando autenticación SQL Server y el usuario `sa`. Abra y ejecute los scripts en este orden:

1. `db/gestion_profesoral_v1.sql` — crea la base `gestion_profesoral` y los cinco catálogos iniciales. **Solo ejecútelo si va a crear la base desde cero**; no lo vuelva a aplicar sobre tablas existentes.
2. `db/gestion_profesoral_v2.sql` — crea las once tablas V2 y sus claves foráneas. El script usa `IF OBJECT_ID`, por lo que las tablas ya existentes no se vuelven a crear.

Los scripts crean el esquema, pero no cargan la semilla oficial de catálogos. Para probar los selects y las relaciones, cargue los datos de referencia en las tablas V1. También puede probar primero los CRUD de catálogos para crear registros válidos. Sin registros padre, los selects aparecerán vacíos y no se podrán probar las relaciones que los requieren.

### 4. Iniciar la API

Abra una nueva ventana de PowerShell en la raíz del repositorio:

```powershell
dotnet --version
dotnet run --project .\ApiGestionProfesoral\ApiGestionProfesoral.csproj --launch-profile http
```

La API escucha en `http://localhost:5156`. Mantenga esta terminal abierta. Para comprobarla desde otra ventana:

```powershell
Invoke-RestMethod http://localhost:5156/api/area_conocimiento
```

En entorno de desarrollo, Swagger está disponible en `http://localhost:5156/swagger`.

### 5. Abrir el frontend y detener los servicios

Abra `http://localhost:5156/` en el navegador; el middleware de archivos estáticos sirve `ApiGestionProfesoral/wwwroot/index.html`. El frontend y la API comparten origen, por lo que los formularios llaman directamente a los endpoints locales.

Para apagar la API, use `Ctrl+C` en su terminal. Para detener SQL Server sin borrar la base ni su volumen:

```powershell
docker compose stop
```

Para iniciarlo de nuevo, use `docker compose start`. Evite `docker compose down -v` salvo que quiera eliminar también el volumen y **borrar todos los datos**.
