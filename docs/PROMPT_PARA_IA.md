# Prompt para IA — Módulo Gestión Profesoral (V1)

Copia y pega este prompt completo en una nueva sesión de IA (Gemini, ChatGPT, Claude, etc.) para continuar el trabajo de la V1 desde donde lo dejamos.

---

## CONTEXTO

Somos un equipo de estudiantes de ITM trabajando en el Módulo de Gestión Profesoral, parte del proyecto de curso "Aplicación y Servicios Web". El profesor nos dio un repo base con la especificación, el script SQL y un template .NET vacío. Nosotros debemos construir la API REST en C#/ASP.NET Core.

**Repositorio del profesor:** `https://github.com/ccastro2050/proyecto_aplicacion_y_servicios_web.git`
**Nuestro repo (equipo):** `https://github.com/JosePulgarin/equipo-api.git`
**Rama de trabajo:** `rama-jose` (nunca se trabaja en `main`)

## STACK

- C# / ASP.NET Core (.NET 10)
- SQL Server 2022 (Docker, puerto `localhost,11467`, usuario `sa`, contraseña `Paradigmas123!`)
- Base de datos: `gestion_profesoral`
- DotNetEnv para variables de entorno (`.env`)
- OpenAPI (no Swashbuckle)
- Arquitectura por capas: Controllers → Servicios → Repositorios con interfaces
- NO se usa Entity Framework ni Dapper (SQL crudo con `Microsoft.Data.SqlClient`)

## REGLAS INNEGOCIABLES (Constitución)

1. **Borrado lógico:** `DELETE` ejecuta `UPDATE SET activo = 0`. Nunca `DELETE` físico.
2. **GET de lista:** Filtra `activo = 1`. Los inactivos no se devuelven.
3. **Secretos en `.env`:** Nunca cadena de conexión en código ni en `appsettings.json`.
4. **Sin anticipación:** Solo lo que diga el spec de la v1. Nada de v2.
5. **Todo en español:** Código, comentarios, carpetas, variables, docs.
6. **Contratos estrictos:** Los endpoints y formatos están en `6_contracts.md`. Se siguen al pie de la letra.
7. **Git:** Nadie trabaja en `main`. Ramas personales. Integración por PR.

## ESTADO ACTUAL (lo que YA está hecho)

### ✅ Objetivo 1: Spec Kit cerrado

Los documentos de especificación están en `equipo-api/docs/spec_kit/`:

- `1_constitucion.md` — reglas permanentes
- `versiones/v1_gestion_profesoral/2_spec.md` — alcance y criterios de aceptación
- `versiones/v1_gestion_profesoral/3_plan.md` — arquitectura por capas
- `versiones/v1_gestion_profesoral/5_data_model.md` — modelo de datos
- `versiones/v1_gestion_profesoral/6_contracts.md` — contratos HTTP (6 rutas por entidad)

**Cambios importantes respecto al script SQL original:**
- `area_conocimiento.id` es `VARCHAR(10)`, no `INT`. El Excel usa códigos como `1A01`.
- `area_conocimiento.disciplina` es `VARCHAR(200)`, no `VARCHAR(60)` (19 textos del Excel superan 60).
- `programa.nombre` es `VARCHAR(150)`, no `VARCHAR(60)` (25 nombres superan 60).
- `activo BIT NOT NULL DEFAULT 1` en las 5 tablas de la v1.

### ✅ Objetivo 2: Base de datos creada

La base `gestion_profesoral` ya existe en el contenedor SQL Server con las 19 tablas.

### ✅ Objetivo 3: Columna `activo` agregada

`activo BIT NOT NULL DEFAULT 1` está en: `area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red`.

### ✅ Objetivo 4: Datos semilla cargados

- `area_conocimiento`: 218 registros (desde el Excel `Base de Datos v6.xlsx`)
- `programa`: 191 registros (columnas que el Excel no trae quedaron en `''` o `NULL`)
- `termino_clave`, `linea_investigacion`, `red`: 0 registros (el criterio no las exige)

### ✅ Objetivo 5: Proyecto cableado

- `Program.cs` carga `.env` con DotNetEnv (`Env.TraversePath().Load()`)
- Responde 422 personalizado cuando la validación falla
- Diagnóstico en `GET /`
- `Excepciones/NoEncontradoExcepcion.cs` creada
- Compila sin errores: `dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj`
- Corre en `http://localhost:5156/`

## LO QUE FALTA (objetivos 6, 7 y 8)

### 🔲 Objetivo 6: Primera rebanada vertical — `linea_investigacion`

Esta entidad es la más simple (solo `id` identity, `nombre`, `descripcion`, `activo`) y sirve de molde para las demás.

**Archivos a crear en `equipo-api/ApiGestionProfesoral/`:**

```
Modelos/LineaInvestigacion.cs
Peticiones/LineaInvestigacionCrear.cs
Peticiones/LineaInvestigacionReemplazo.cs
Peticiones/LineaInvestigacionActualizar.cs
Repositorios/ILineaInvestigacionRepositorio.cs
Repositorios/RepositorioLineaInvestigacionSqlServer.cs
Servicios/ILineaInvestigacionServicio.cs
Servicios/ServicioLineaInvestigacion.cs
Controllers/LineaInvestigacionController.cs
```

**Registrar en `Program.cs`:**
```csharp
builder.Services.AddScoped<ILineaInvestigacionRepositorio>(
    _ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));
builder.Services.AddScoped<ILineaInvestigacionServicio, ServicioLineaInvestigacion>();
```

**Contratos:**
- `GET /api/linea_investigacion` → 200
- `GET /api/linea_investigacion/{id}` → 200 o 404
- `POST /api/linea_investigacion` → 201 (retorna `id` generado)
- `PUT /api/linea_investigacion/{id}` → 200, 404 o 422
- `PATCH /api/linea_investigacion/{id}` → 200, 400, 404 o 422
- `DELETE /api/linea_investigacion/{id}` → 204 o 404

### 🔲 Objetivo 7: Repetir el molde en 4 entidades

| Entidad | Clave | Diferencia del molde |
|---|---|---|
| `area_conocimiento` | `id` VARCHAR(10), la envía el cliente | Clave texto, no identity |
| `termino_clave` | `termino` VARCHAR(30) en la URL | No hay `id`, la clave es el texto |
| `programa` | `id` INT, la envía el cliente | 11 columnas de negocio |
| `red` | `idr` INT, la envía el cliente | Se llama `idr`, no `id` |

### 🔲 Objetivo 8: Cierre

1. Probar los 30 endpoints (6 rutas × 5 entidades)
2. Verificar códigos HTTP: 200, 201, 204, 400, 404, 422
3. Verificar que `.env` no esté en el historial de git
4. Crear PR de `rama-jose` a `main`
5. Tag `v1`

## ALERTAS Y POSIBLES FALLAS

1. **`programa` tiene columnas vacías a propósito.** El Excel solo trae `id`, `nombre`, `tipo` y `facultad`. Las demás (`nivel`, `fecha_creacion`, etc.) se guardan como `''` y `fecha_cierre` como `NULL`. Esto es intencional, no es un error.

2. **`termino_clave`, `linea_investigacion` y `red` están en 0 filas.** El criterio de aceptación no las exige. Si las crean con POST, funcionan, pero no hay datos iniciales.

3. **La cadena de conexión en Docker usa el nombre del servicio.** En el contenedor es `sqlserver,1433`. Fuera de Docker es `localhost,11467`. El `.env` debe tener `localhost,11467`.

4. **`area_conocimiento.id` no es identity.** El POST debe enviar el `id` (texto como `1A01`). Si no lo envían, falla.

5. **`linea_investigacion.id` SÍ es identity.** El POST no envía `id`. La respuesta 201 lo incluye.

6. **`red` usa `idr`, no `id`.** Todas las rutas llevan `{idr}` en la URL, no `{id}`.

7. **`DELETE` es `UPDATE`.** Nunca hacer `DELETE FROM`. Siempre `UPDATE SET activo = 0`. Si el registro ya está inactivo, responder 404.

8. **PUT vs PATCH.** PUT exige todos los campos de negocio (422 si falta alguno). PATCH acepta parcial. El body vacío en PATCH es 400.

9. **`.env` nunca se versiona.** Si aparece en un commit, hay que sacarlo del historial con `git filter-branch` o BFG.

10. **El script SQL es la fuente de verdad.** Si necesitan reconstruir la base:
    ```bash
    docker cp ProyectosDeAula/db_scripts/sqlserver/gestion_profesoral.ss.sql \
      proyecto_aplicacion_y_servicios_web-sqlserver-1:/tmp/gestion_profesoral.ss.sql
    docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
      /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
      -i /tmp/gestion_profesoral.ss.sql -f 65001
    ```

11. **Los puertos.** La API del equipo corre en `5156`, no en `8036` (ese es del profesor). Sialgo no responde, verificar que no haya un contenedor viejo en ese puerto.

12. **Compilar antes de correr.** Siempre `dotnet build` antes de `dotnet run`. Si el build falla, no correr.

## COMANDOS ÚTILES

```bash
# Ver contenedores activos
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

# Verificar filas en la base
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral -Q "SELECT COUNT(*) FROM area_conocimiento;" -W

# Compilar el proyecto
cd equipo-api && dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj

# Correr la API
cd equipo-api/ApiGestionProfesoral && dotnet run --launch-profile http

# Verificar que .env no está versionado
git check-ignore equipo-api/.env

# Ver estado de git
git status -sb
git log --oneline -5
```

## INSTRUCCIÓN FINAL

Basándote en todo lo anterior, continúa con el **objetivo 6**: crea el CRUD completo de `linea_investigacion` en `equipo-api/ApiGestionProfesoral/`. Usa el patrón de capas del profesor ( revisa `api_facturas/` del repo del profesor como referencia). Todo en español, SQL parametrizado, borrado lógico, códigos HTTP correctos. Cuando termines, verifica que compila y que los 6 endpoints responden correctamente.
