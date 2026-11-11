## Guía de Entrega V1 — Módulo Gestión Profesoral

Proyecto: Equipo API — Gestión Profesoral

Estado actual: Objetivos 1–5 completados, 6–8 pendientes

Fecha: 22 de septiembre de 2026

## 1. Estado de los Objetivos

| # Objetivo Estado 1 Cerrar el spec COMPLETADO 2 Crear la base gestion_profesoral 3 Agregar activo a las 5 tablas v1 COMPLETADO | Observación equipo-api/docs/spec_kit/ COMPLETADO 19 tablas, script actualizado BIT NOT NULL DEFAULT 1 | listo |
| --- | --- | --- |
| 4 Cargar datos semilla | COMPLETADO 218 áreas + 191 programas |   |
| 5 Cablear proyecto (DotNetEnv, carpetas, 422) | COMPLETADO Compila y responde en | :5156 |
| 6 Primera rebanada: linea_investigacion 🔲 PENDIENTE | CRUD completo de 1 entidad |   |
| 7 Repetir molde en 4 entidades restantes 🔲 PENDIENTE | area, termino, programa, red |   |
| 8 Probar 30 endpoints + PR + tag v1 🔲 PENDIENTE | Cierre de versión |   |

## 2. Qué se hizo (pasos 1–5)

## 2.1 Spec Kit (objetivo 1)

Se crearon/corrigieron estos archivos en equipo-api/docs/spec_kit/ :

- 1_constitucion.md — reglas permanentes (borrado lógico, .env, SDD)

- versiones/v1_gestion_profesoral/2_spec.md — alcance y criterios de aceptación

- versiones/v1_gestion_profesoral/3_plan.md — arquitectura por capas

- versiones/v1_gestion_profesoral/5_data_model.md — modelo alineado con el SQL

- versiones/v1_gestion_profesoral/6_contracts.md — 6 rutas por entidad, formatos JSON

Cambios clave respecto al script original: - area_conocimiento.id → VARCHAR(10) (códigos como

1A01 ) - area_conocimiento.disciplina → VARCHAR(200) - programa.nombre → VARCHAR(150) - activo BIT NOT NULL DEFAULT 1 en las 5 tablas de la v1

## 2.2 Base de datos (objetivos 2, 3 y 4)

\# Copiar el script al contenedor docker cp ProyectosDeAula/db_scripts/sqlserver/gestion_profesoral.ss.sql \ proyecto_aplicacion_y_servicios_web-sqlserver-1:/tmp/gestion_profesoral.ss.sql

\# Ejecutar docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \


/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \ -i /tmp/gestion_profesoral.ss.sql -f 65001

El script gestion_profesoral.ss.sql es ahora la única fuente de la verdad: crea las 19 tablas, los

constraints y carga los 218+191 registros.

## 2.3 Cableado del proyecto (objetivo 5)

```
cd equipo-api dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

Archivos modificados/creados: - Program.cs — carga .env con DotNetEnv, 422 personalizado,

diagnóstico en / - Excepciones/NoEncontradoExcepcion.cs — excepción de negocio para 404 -

.env.example — plantilla de DB_CONNECTION_STRING - .gitignore — excluye .env , bin/ , obj/ ,

*.user , .vs/

## Para correr sin Docker:

cd equipo-api/ApiGestionProfesoral dotnet run --launch-profile http # Responde en http://localhost:5156/

## 3. Qué falta (pasos 6–8)

## 3.1 Objetivo 6: Primera rebanada vertical — linea_investigacion

Esta entidad es la más simple (3 columnas + activo ) y sirve de molde.

## Crear estos archivos en equipo-api/ApiGestionProfesoral/ :

| Carpeta | Archivo | Qué hace |   |   |
| --- | --- | --- | --- | --- |
|   |   | Clase entidad: | id | (int, identity), |
| Modelos/ | LineaInvestigacion.cs | nombre , | descripcion , | activo |
|   |   | POST: | nombre y | descripcion |
| Peticiones/ | LineaInvestigacionCrear.cs | requeridos |   |   |
| Peticiones/ | LineaInvestigacionReemplazo.cs | PUT: mismos campos obligatorios |   |   |
| Peticiones/ | LineaInvestigacionActualizar.cs |   | PATCH: campos opcionales |   |
| Repositorios/ | ILineaInvestigacionRepositorio.cs | Interfaz: 5 métodos async |   |   |
| Repositorios/ | RepositorioLineaInvestigacionSqlServer.cs | SQL parametrizado con Dapper |   |   |
| Servicios/ | ILineaInvestigacionServicio.cs | Interfaz |   |   |
| Servicios/ | ServicioLineaInvestigacion.cs | Validaciones de negocio |   |   |
| Controllers/ | LineaInvestigacionController.cs | 6 rutas HTTP |   |   |

Registrar en Program.cs (sección ensamblador):


```
builder.Services.AddScoped<ILineaInvestigacionRepositorio>(
_ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));
builder.Services.AddScoped<ILineaInvestigacionServicio, ServicioLineaInvestigacion>();
```

Contratos (desde 6_contracts.md ): - GET /api/linea_investigacion → 200 (solo activos) - GET

/api/linea_investigacion/{id} → 200 o 404 - POST /api/linea_investigacion → 201 (retorna el id generado) - PUT /api/linea_investigacion/{id} → 200, 404 o 422 - PATCH /api/linea_investigacion/{id} → 200, 400, 404 o 422 - DELETE /api/linea_investigacion/{id} →

204 o 404 (borrado lógico)

## 3.2 Objetivo 7: Repetir el molde

Copiar la estructura de linea_investigacion para las otras 4 entidades:

| Entidad | Clave |   | Diferencia del molde |   |
| --- | --- | --- | --- | --- |
| area_conocimiento | id | VARCHAR(10), la envía el cliente | Clave texto, no identity |   |
| termino_clave | termino | VARCHAR(30) en la URL | No hay | id , la clave es el texto |
| programa | id INT, la envía el cliente |   | 11 columnas de negocio, 6 vacías en semilla |   |
| red | idr | INT, la envía el cliente | Se llama | idr , no id |

## 3.3 Objetivo 8: Cierre

```
1. Probar los 30 endpoints (6 rutas × 5 entidades)
2. Comprobar códigos HTTP: 200, 201, 204, 400, 404, 422
3. Verificar que .env no entre al historial
4. Crear PR de rama-jose a main
5. Tag v1
```

## 4. Verificaciones

## 4.1 Base de datos

```
-- Verificar filas
SELECT COUNT(*) FROM area_conocimiento; -- debe ser 218
SELECT COUNT(*) FROM programa; -- debe ser 191
-- Verificar activo
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'area_conocimiento' AND COLUMN_NAME = 'activo';
-- Verificar que area_conocimiento.id es texto
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'area_conocimiento' AND COLUMN_NAME = 'id';
-- Debe ser: id | varchar | 10
-- Verificar FK preservada
SELECT fk.name, OBJECT_NAME(fk.parent_object_id) AS hija
```


FROM sys.foreign_keys fk

WHERE OBJECT_NAME(fk.referenced_object_id) = 'area_conocimiento';

## 4.2 Proyecto .NET

```
cd equipo-api
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
# Debe compilar con 0 errores
dotnet run --project ApiGestionProfesoral --launch-profile http
# GET http://localhost:5156/ → JSON con "mensaje", "version", "contratos"
```

## 4.3 Seguridad

```
\# Verificar que .env no está versionado
git check-ignore equipo-api/.env
# Debe retornar: equipo-api/.env
# Verificar que no hay secretos en el historial
git log --all --diff-filter=A -- '*.env' -- '*.env.example'
# Solo debe aparecer .env.example
```

## 4.4 Endpoints (después del objetivo 8)

Para cada una de las 5 entidades, probar:

| Método | Ruta esperada | Código esperado |
| --- | --- | --- |
| GET | /api/{entidad} | 200 |
| GET | /api/{entidad}/{clave} | 200 o 404 |
| POST | /api/{entidad} | 201 |
| PUT | /api/{entidad}/{clave} | 200 o 422 |
| PATCH | /api/{entidad}/{clave} | 200 |
| DELETE | /api/{entidad}/{clave} | 204 |

Total: 30 endpoints.

## 4.5 Restaurar la base desde cero

Si necesitas reconstruir la base (después de docker compose down -v ):

```
docker cp ProyectosDeAula/db_scripts/sqlserver/gestion_profesoral.ss.sql \
proyecto_aplicacion_y_servicios_web-sqlserver-1:/tmp/gestion_profesoral.ss.sql
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
-i /tmp/gestion_profesoral.ss.sql -f 65001
```


## 5. Archivos importantes

| Archivo | Ubicación | Propósito |
| --- | --- | --- |
|   |   | Fuente de |
| gestion_profesoral.ss.sql | ProyectosDeAula/db_scripts/sqlserver/ | verdad de la |
|   |   | BD |
|   |   | Secretos |
| .env | equipo-api/ | (NO |
|   |   | versionar) |
|   |   | Contratos |
| 6_contracts.md | equipo- | HTTP |
|   | api/docs/spec_kit/versiones/v1_gestion_profesoral/ | exactos |
|   | equipo- | Modelo de |
| 5_data_model.md | api/docs/spec_kit/versiones/v1_gestion_profesoral/ | datos |
|   |   | Punto de |
|   |   | entrada, |
| Program.cs | equipo-api/ApiGestionProfesoral/ | ensamblador |
|   |   | DI |
|   |   | Excepción |
| NoEncontradoExcepcion.cs | equipo-api/ApiGestionProfesoral/Excepciones/ | para 404 |
