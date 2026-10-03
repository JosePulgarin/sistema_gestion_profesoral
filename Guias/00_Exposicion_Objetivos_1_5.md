# Guía de Exposición — Objetivos 1 al 5

## Módulo: Gestión Profesoral | Proyecto: API REST en C#/ASP.NET Core

**Autor:** Jose Pulgarin  
**Fecha:** 24 de septiembre de 2026  
**Curso:** Aplicación y Servicios Web — ITM

---

## ORDEN DE EXPOSICIÓN (8 minutos total)

| # | Tema | Qué decir | Qué mostrar | Tiempo |
|---|------|-----------|-------------|--------|
| 1 | Intro | Qué es el proyecto | `GET /` en navegador | 1 min |
| 2 | Stack | Tecnologías usadas | `.csproj` | 1 min |
| 3 | Arquitectura | Patrón de capas | `Program.cs` | 1.5 min |
| 4 | Objetivo 1 | Spec Kit | Estructura de carpetas | 1 min |
| 5 | Objetivo 2-3 | BD + columna activo | Comando SQL | 1 min |
| 6 | Objetivo 4 | Datos semilla | `SELECT COUNT(*)` | 1 min |
| 7 | Objetivo 5 | Cableado completo | `dotnet build` + `dotnet run` | 1 min |
| 8 | Cierre | Reglas y resumen | Resumen verbal | 0.5 min |

---

## 1. INTRODUCCIÓN (1 minuto)

### Qué decir:

> "Buenos días. Mi nombre es Jose Pulgarin y voy a presentar el módulo de Gestión Profesoral,
> que es parte del proyecto de curso de Aplicación y Servicios Web.
>
> Es una API REST construida en C# con ASP.NET Core que permite gestionar información
> académica: áreas de conocimiento, líneas de investigación, términos clave, programas
> académicos y redes de investigación.
>
> La API está conectada a una base de datos SQL Server 2022 que corre en Docker,
> y sigue una arquitectura por capas con inyección de dependencias."

### Qué mostrar en pantalla:

Abrir el navegador y mostrar `http://localhost:5156/` con este JSON:

```json
{
  "mensaje": "API Gestión Profesoral funcionando",
  "version": "v1",
  "modulos": ["linea_investigacion"]
}
```

### Comando de demostración:

```bash
# Si la API no está corriendo, iniciarla:
cd equipo-api/ApiGestionProfesoral
dotnet run --launch-profile http
```

Luego abrir `http://localhost:5156/` en el navegador.

---

## 2. STACK TECNOLÓGICO (1 minuto)

### Qué decir:

> "Para construir esta API utilizamos:
>
> - **C# con ASP.NET Core** en la versión 10 de .NET, que es la última estable.
> - **SQL Server 2022** como motor de base de datos, corriendo en un contenedor Docker.
> - **DotNetEnv** para manejar variables de entorno desde un archivo `.env`, lo cual
>   nos permite no guardar secretos en el código.
> - **OpenAPI** para documentación automática de los endpoints.
> - **Arquitectura por capas** con interfaces, lo que facilita el mantenimiento
>   y permite cambiar componentes sin romper el resto del sistema.
>
> NO usamos Entity Framework ni Dapper: todo el acceso a datos es SQL crudo
> parametrizado con Microsoft.Data.SqlClient."

### Qué mostrar en pantalla:

Abrir el archivo `ApiGestionProfesoral/ApiGestionProfesoral.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="DotNetEnv" Version="3.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.11" />
    <PackageReference Include="Microsoft.Data.SqlClient" Version="7.0.2" />
  </ItemGroup>
</Project>
```

### Explicación de cada paquete:

| Paquete | Versión | Para qué sirve |
|---------|---------|----------------|
| `DotNetEnv` | 3.2.0 | Carga variables de entorno desde `.env` |
| `Microsoft.AspNetCore.OpenApi` | 10.0.11 | Documentación OpenAPI de los endpoints |
| `Microsoft.Data.SqlClient` | 7.0.2 | Conexión directa a SQL Server (sin ORM) |

---

## 3. ARQUITECTURA POR CAPAS (1.5 minutos)

### Qué decir:

> "El proyecto sigue un patrón de arquitectura por capas con 4 niveles:
>
> 1. **Controllers** — Reciben las peticiones HTTP y devuelven respuestas JSON.
>    Aquí no hay lógica de negocio ni SQL.
>
> 2. **Servicios** — Contienen la lógica de negocio: validaciones, reglas,
>    transformaciones. Reciben el request del controller y deciden qué hacer.
>
> 3. **Repositorios** — Acceden directamente a la base de datos con SQL parametrizado.
>    Aquí se ejecutan los SELECT, INSERT, UPDATE.
>
> 4. **Modelos** — Las clases que representan las tablas de la base de datos.
>
> Todo se conecta con **Inyección de Dependencias** (DI): Program.cs es el
> 'ensamblador' que registra qué clase concreta se usa cuando alguien pide
> una interfaz. Esto permite cambiar componentes sin modificar el resto del código."

### Qué mostrar en pantalla:

**Archivo: `ApiGestionProfesoral/Program.cs`** (sección de DI):

```csharp
// Cadena de conexión desde .env
var cadenaConexion = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? throw new InvalidOperationException("Falta la variable de entorno DB_CONNECTION_STRING en .env");

// Registrar dependencias
builder.Services.AddScoped<ILineaInvestigacionRepositorio>(
    _ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));
builder.Services.AddScoped<ILineaInvestigacionServicio, ServicioLineaInvestigacion>();
```

### Diagrama de la arquitectura (mostrar en pantalla):

```
┌─────────────────────────────────────────────────────────┐
│                    CLIENTE (Postman/navegador)           │
└─────────────────────────┬───────────────────────────────┘
                          │ HTTP (GET, POST, PUT, PATCH, DELETE)
                          ▼
┌─────────────────────────────────────────────────────────┐
│  CONTROLLER  ←→  LineaInvestigacionController.cs        │
│  (HTTP)         Recibe petición, delega al servicio     │
└─────────────────────────┬───────────────────────────────┘
                          │ Llama a _servicio.ObtenerAsync()
                          ▼
┌─────────────────────────────────────────────────────────┐
│  SERVICIO    ←→  ServicioLineaInvestigacion.cs          │
│  (Negocio)      Validaciones, reglas, excepciones       │
└─────────────────────────┬───────────────────────────────┘
                          │ Llama a _repositorio.ObtenerPorIdAsync()
                          ▼
┌─────────────────────────────────────────────────────────┐
│  REPOSITORIO ←→  RepositorioLineaInvestigacionSqlServer │
│  (Datos)         SQL parametrizado con SqlClient        │
└─────────────────────────┬───────────────────────────────┘
                          │ SELECT, INSERT, UPDATE
                          ▼
┌─────────────────────────────────────────────────────────┐
│  BASE DE DATOS ←→ SQL Server 2022 (Docker, puerto 11467)│
└─────────────────────────────────────────────────────────┘
```

### Qué archivos mostrar (en orden):

1. `Controllers/LineaInvestigacionController.cs` — línea 30-48 (constructor con DI)
2. `Servicios/ServicioLineaInvestigacion.cs` — línea 10-18 (recibe repositorio)
3. `Repositorios/RepositorioLineaInvestigacionSqlServer.cs` — línea 15-24 (recibe cadena)

---

## 4. OBJETIVO 1: SPEC KIT (1 minuto)

### Qué decir:

> "El primer paso fue documentar TODO antes de escribir una sola línea de código.
> Creamos lo que llamamos el 'Spec Kit', que son 5 documentos de especificación:
>
> 1. **1_constitucion.md** — Las reglas permanentes que NUNCA se rompen:
>    borrado lógico, secretos en .env, todo en español, etc.
>
> 2. **2_spec.md** — El alcance exacto de la versión 1: qué entidades,
>    qué endpoints, qué criterios de aceptación.
>
> 3. **3_plan.md** — La arquitectura por capas que ya les mostré.
>
> 4. **5_data_model.md** — El modelo de datos: tablas, columnas, tipos.
>
> 5. **6_contracts.md** — Los contratos HTTP exactos: cada endpoint con
>    su ruta, método, cuerpo de petición y respuesta esperada.
>
> Esto es importante porque el profesor nos exige seguir los contratos
> al pie de la letra."

### Qué mostrar en pantalla:

```bash
# Mostrar la estructura de carpetas del Spec Kit:
tree equipo-api/docs/spec_kit/
```

Salida esperada:
```
equipo-api/docs/spec_kit/
├── 1_constitucion.md
└── versiones/
    └── v1_gestion_profesoral/
        ├── 2_spec.md
        ├── 3_plan.md
        ├── 5_data_model.md
        └── 6_contracts.md
```

### Cambios importantes que documentamos:

| Tabla | Campo | Cambio | Por qué |
|-------|-------|--------|---------|
| `area_conocimiento` | `id` | `VARCHAR(10)` en vez de `INT` | Los códigos son tipo `1A01` |
| `area_conocimiento` | `disciplina` | `VARCHAR(200)` en vez de `VARCHAR(60)` | 19 textos del Excel superan 60 |
| `programa` | `nombre` | `VARCHAR(150)` en vez de `VARCHAR(60)` | 25 nombres superan 60 |
| Todas las 5 tablas | `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico |

---

## 5. OBJETIVOS 2 Y 3: BASE DE DATOS (1 minuto)

### Qué decir:

> "Con el spec listo, procedimos a crear la base de datos.
>
> El profesor nos proporcionó un script SQL llamado `gestion_profesoral.ss.sql`
> que crea las 19 tablas del sistema. Nosotros lo ejecutamos en nuestro
> contenedor Docker de SQL Server.
>
> Luego, agregamos la columna `activo` como `BIT NOT NULL DEFAULT 1`
> en las 5 tablas de la versión 1: area_conocimiento, termino_clave,
> linea_investigacion, programa y red.
>
> Esta columna es la base del borrado lógico: cuando eliminamos un registro,
> no hacemos DELETE físico, sino un UPDATE SET activo = 0."

### Comandos de demostración (copiar y pegar en terminal):

```bash
# Verificar que el contenedor de SQL Server está corriendo:
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"
```

```bash
# Verificar las 19 tablas de la base:
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME;" -W
```

```bash
# Verificar la columna activo en area_conocimiento:
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='area_conocimiento' AND COLUMN_NAME='activo';" -W
```

### Qué debe salir:

```
COLUMN_NAME  DATA_TYPE  IS_NULLABLE  COLUMN_DEFAULT
------------ ---------- ------------ --------------
activo       bit        NO           ((1))
```

---

## 6. OBJETIVO 4: DATOS SEMILLA (1 minuto)

### Qué decir:

> "El siguiente paso fue cargar los datos iniciales desde un archivo Excel
> que el profesor nos proporcionó: 'Base de Datos v6.xlsx'.
>
> Cargamos 218 registros de áreas de conocimiento y 191 registros de programas
> académicos. Las otras tres tablas (término clave, línea de investigación y red)
> quedaron en 0 filas, porque el criterio de aceptación no las exige para la V1.
>
> Es importante notar que algunos campos de `programa` están vacíos a propósito:
> el Excel solo trae id, nombre, tipo y facultad. Las demás columnas quedaron
> como cadenas vacías o NULL. Esto es intencional, no es un error."

### Comandos de demostración:

```bash
# Contar registros de area_conocimiento (debe ser 218):
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT COUNT(*) AS Total FROM area_conocimiento;" -W
```

```bash
# Contar registros de programa (debe ser 191):
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT COUNT(*) AS Total FROM programa;" -W
```

```bash
# Verificar que linea_investigacion está vacía (0 filas):
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT COUNT(*) AS Total FROM linea_investigacion;" -W
```

```bash
# Mostrar algunas áreas de conocimiento:
docker exec proyecto_aplicacion_y_servicios_web-sqlserver-1 \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT TOP 5 id, nombre, disciplina FROM area_conocimiento;" -W
```

---

## 7. OBJETIVO 5: CABLEADO DEL PROYECTO (1 minuto)

### Qué decir:

> "Finalmente, cableamos el proyecto .NET para que funcionara correctamente.
>
> 1. **Program.cs** carga las variables de entorno desde `.env` usando DotNetEnv.
>    La cadena de conexión NUNCA está en el código ni en appsettings.json.
>
> 2. **Validación 422 personalizada**: cuando el cliente envía un body con errores
>    de formato, el API responde con un 422 y la lista de errores en lugar del
>    formato genérico de ASP.NET.
>
> 3. **Excepción personalizada** `NoEncontradoExcepcion` para el caso 404.
>
> 4. **Endpoint de diagnóstico** en `GET /` que confirma que la API está funcionando.
>
> 5. **.gitignore** configurado para que `.env`, `bin/` y `obj/` nunca se suban a Git.
>
> El proyecto compila sin errores y corre en el puerto 5156."

### Comando de demostración:

```bash
# Compilar el proyecto (debe decir "Compilación correcta, 0 errores"):
cd equipo-api && dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

```bash
# Verificar que .env no está versionado:
git check-ignore equipo-api/.env
# Debe retornar: equipo-api/.env
```

```bash
# Mostrar contenido de .env.example (sin secretos):
cat equipo-api/.env.example
```

### Qué archivos son clave:

| Archivo | Ubicación | Propósito |
|---------|-----------|-----------|
| `Program.cs` | `ApiGestionProfesoral/` | Punto de entrada, ensamblador DI |
| `.env` | `equipo-api/` | Variables de entorno (NO versionado) |
| `.env.example` | `equipo-api/` | Plantilla de variables |
| `.gitignore` | `equipo-api/` | Excluye .env, bin/, obj/ |
| `NoEncontradoExcepcion.cs` | `ApiGestionProfesoral/Excepciones/` | Excepción para 404 |

---

## 8. CIERRE (30 segundos)

### Qué decir:

> "Para resumir, en los objetivos 1 al 5:
>
> - Documentamos todo en el Spec Kit (5 documentos)
> - Creamos la base de datos con 19 tablas
> - Agregamos la columna `activo` para borrado lógico
> - Cargamos 218 áreas y 191 programas
> - Cableamos el proyecto con DI, validación 422 y .env
>
> Las reglas más importantes que seguimos son:
> 1. **Borrado lógico**: siempre UPDATE SET activo = 0, nunca DELETE
> 2. **Secretos en .env**: nunca cadena de conexión en código
> 3. **SQL parametrizado**: sin EF ni Dapper, SQL crudo con SqlClient
> 4. **Todo en español**: código, comentarios, carpetas
>
> Los objetivos 6, 7 y 8 (CRUD de las entidades y pruebas)
> los completarán mis compañeros de equipo.
>
> Muchas gracias."

---

## POSIBLES PREGUNTAS DEL PROFESOR Y CÓMO RESPONDERLAS

### P1: ¿Por qué no usaron Entity Framework?

> "El profesor especificó en la constitución que NO se usa Entity Framework
> ni Dapper. Quería que usáramos SQL crudo parametrizado con Microsoft.Data.SqlClient
> para que entendiéramos cómo funciona el acceso a datos a bajo nivel."

### P2: ¿Qué es el borrado lógico?

> "Cuando eliminamos un registro, no lo borramos físicamente de la base de datos.
> En su lugar, cambiamos la columna `activo` de 1 a 0. Así el registro sigue
> existiendo pero ya no aparece en las consultas. Esto es útil para auditorías
> y para poder recuperar datos si es necesario."

### P3: ¿Por qué la columna `activo` es BIT y no INT?

> "En SQL Server, BIT es el tipo más eficiente para valores verdadero/falso.
> Solo ocupa 1 byte y es más rápido que un INT para comparaciones."

### P4: ¿Qué es la inyección de dependencias?

> "Es un patrón de diseño donde las clases no crean sus propias dependencias,
> sino que las reciben por constructor. Por ejemplo, el controller recibe
> el servicio ya construido, y el servicio recibe el repositorio ya construido.
> Program.cs es el único que sabe qué clase concreta usar."

### P5: ¿Por qué `.env` no se sube a Git?

> "Porque contiene la contraseña de la base de datos. Si lo subiéramos,
> cualquiera con acceso al repositorio podría verla. El `.gitignore` se
> encarga de excluirlo automáticamente."

### P6: ¿Qué pasa si el registro ya está inactivo y lo intentan eliminar?

> "El repositorio hace un `UPDATE SET activo = 0 WHERE id = @id AND activo = 1`.
> Si el registro ya estaba inactivo, el WHERE no encuentra filas y devuelve 0.
> El servicio interpreta eso como un 404."

### P7: ¿Cuál es la diferencia entre PUT y PATCH?

> "PUT es reemplazo completo: el cliente envía TODOS los campos y se guardan todos.
> PATCH es actualización parcial: el cliente envía solo los campos que quiere cambiar.
> En PUT, si falta un campo, se responde 422. En PATCH, el body vacío se responde 400."

### P8: ¿Por qué usaron Docker para SQL Server?

> "Docker nos permite tener una instancia de SQL Server aislada sin necesidad
> de instalarla en nuestra máquina. El profesor configuró el contenedor con
> el puerto 11467 y las credenciales estándar."

### P9: ¿Qué es OpenAPI?

> "Es un estándar para documentar APIs REST. Con una sola línea de configuración,
> .NET genera un JSON con todos los endpoints, sus parámetros y respuestas.
> Esto permite que herramientas como Swagger UI muestren una interfaz interactiva."

### P10: ¿Cuántos endpoints tiene la API hasta ahora?

> "Actualmente solo tenemos los 6 endpoints de `linea_investigacion`.
> Cuando estén las 5 entidades completas, serán 30 endpoints
> (6 rutas × 5 entidades)."

---

## ARCHIVOS QUE MOSTRAR EN LA EXPOSICIÓN

### Orden sugerido para abrir en el editor:

1. `ApiGestionProfesoral/ApiGestionProfesoral.csproj` — Paquetes NuGet
2. `ApiGestionProfesoral/Program.cs` — Punto de entrada y DI
3. `ApiGestionProfesoral/Modelos/LineaInvestigacion.cs` — Modelo de entidad
4. `ApiGestionProfesoral/Peticiones/LineaInvestigacionCrear.cs` — DTO para POST
5. `ApiGestionProfesoral/Repositorios/RepositorioLineaInvestigacionSqlServer.cs` — SQL parametrizado
6. `ApiGestionProfesoral/Servicios/ServicioLineaInvestigacion.cs` — Lógica de negocio
7. `ApiGestionProfesoral/Controllers/LineaInvestigacionController.cs` — Endpoints HTTP
8. `ApiGestionProfesoral/Excepciones/NoEncontradoExcepcion.cs` — Excepción personalizada

### Comandos para abrir todo de golpe:

```bash
# En VS Code:
code equipo-api/ApiGestionProfesoral/ApiGestionProfesoral.csproj
code equipo-api/ApiGestionProfesoral/Program.cs
code equipo-api/ApiGestionProfesoral/Controllers/LineaInvestigacionController.cs
code equipo-api/ApiGestionProfesoral/Repositorios/RepositorioLineaInvestigacionSqlServer.cs
code equipo-api/ApiGestionProfesoral/Servicios/ServicioLineaInvestigacion.cs
```

---

## CHECKLIST PRE-EXPOSICIÓN

- [ ] La API está corriendo en `http://localhost:5156/`
- [ ] Docker está corriendo con el contenedor SQL Server
- [ ] `dotnet build` compila sin errores
- [ ] El `GET /` responde el JSON de diagnóstico
- [ ] Los comandos SQL funcionan (verificar con `docker exec`)
- [ ] `.env` no está versionado (verificar con `git check-ignore`)
- [ ] Los archivos del Spec Kit existen en `docs/spec_kit/`
