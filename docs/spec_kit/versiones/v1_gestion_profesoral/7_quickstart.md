# Quickstart — V1 Gestión Profesoral

> Guía para levantar la base de datos, ejecutar la API y verificar los criterios principales.

## 1. Requisitos

- Docker Desktop iniciado
- .NET SDK instalado
- Archivo `.env` configurado
- Puerto `11467` disponible para SQL Server
- Puerto `5156` disponible para la API

## 2. Estructura esperada

```text
equipo-api/
├── ApiGestionProfesoral/
├── db/
│   └── gestion_profesoral_v1.sql
├── docker-compose.yml
├── .env
└── .env.example
```

## 3. Configurar `.env`

Crear `.env` en la raíz del proyecto:

```env
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=Paradigmas123!;TrustServerCertificate=True;
```

> No subir `.env` a Git.

## 4. Levantar SQL Server

Desde la raíz de `equipo-api`:

```powershell
docker compose up -d
```

Verificar que el contenedor esté activo:

```powershell
docker ps
```

Resultado esperado: el contenedor `gestion-profesoral-sqlserver` debe estar en estado `Up` y publicar:

```text
11467->1433
```

## 5. Crear la base de datos

Este paso se realiza una sola vez por volumen Docker nuevo.

```powershell
docker cp .\db\gestion_profesoral_v1.sql `
    gestion-profesoral-sqlserver:/tmp/gestion_profesoral_v1.sql
```

```powershell
docker exec gestion-profesoral-sqlserver `
    /opt/mssql-tools18/bin/sqlcmd `
    -S localhost `
    -U sa `
    -P "Paradigmas123!" `
    -C `
    -i /tmp/gestion_profesoral_v1.sql `
    -f 65001
```

Verificar las tablas:

```powershell
docker exec gestion-profesoral-sqlserver `
    /opt/mssql-tools18/bin/sqlcmd `
    -S localhost `
    -U sa `
    -P "Paradigmas123!" `
    -C `
    -d gestion_profesoral `
    -Q "SELECT name FROM sys.tables ORDER BY name;" `
    -W
```

Resultado esperado:

```text
area_conocimiento
linea_investigacion
programa
red
termino_clave
```

## 6. Compilar y ejecutar

Desde la raíz:

```powershell
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

Resultado esperado:

```text
Build succeeded.
```

Ejecutar la API:

```powershell
cd ApiGestionProfesoral
dotnet run --launch-profile http
```

La API debe quedar disponible en:

```text
http://localhost:5156
```

## 7. Smoke test

Abrir una segunda terminal y ejecutar los comandos siguientes.

### 7.1 Diagnóstico

```powershell
Invoke-RestMethod http://localhost:5156/
```

Esperado: respuesta HTTP 200 y mensaje de API funcionando.

### 7.2 Línea de investigación: ciclo CRUD

Crear:

```powershell
Invoke-RestMethod `
    -Method POST `
    -Uri http://localhost:5156/api/linea_investigacion `
    -ContentType "application/json" `
    -Body '{"nombre":"Inteligencia Artificial","descripcion":"Estudio y aplicación de sistemas inteligentes"}'
```

Esperado: `201 Created` y un `id` generado.

Listar:

```powershell
Invoke-RestMethod http://localhost:5156/api/linea_investigacion
```

Esperado: HTTP 200 y el registro creado.

Consultar por id:

```powershell
Invoke-RestMethod http://localhost:5156/api/linea_investigacion/1
```

Esperado: HTTP 200.

Reemplazar con PUT:

```powershell
Invoke-RestMethod `
    -Method PUT `
    -Uri http://localhost:5156/api/linea_investigacion/1 `
    -ContentType "application/json" `
    -Body '{"nombre":"IA Aplicada","descripcion":"Aplicación de inteligencia artificial"}'
```

Esperado: HTTP 200.

Actualizar parcialmente con PATCH:

```powershell
Invoke-RestMethod `
    -Method PATCH `
    -Uri http://localhost:5156/api/linea_investigacion/1 `
    -ContentType "application/json" `
    -Body '{"nombre":"IA y Ciencia de Datos"}'
```

Esperado: HTTP 200.

Eliminar lógicamente:

```powershell
Invoke-RestMethod `
    -Method DELETE `
    -Uri http://localhost:5156/api/linea_investigacion/1
```

Esperado: HTTP 204.

Consultar el eliminado:

```powershell
Invoke-WebRequest `
    -Uri http://localhost:5156/api/linea_investigacion/1 `
    -SkipHttpErrorCheck
```

Esperado: HTTP 404.

### 7.3 Validaciones

PUT incompleto:

```powershell
Invoke-WebRequest `
    -Method PUT `
    -Uri http://localhost:5156/api/linea_investigacion/999 `
    -ContentType "application/json" `
    -Body '{"nombre":"Solo nombre"}' `
    -SkipHttpErrorCheck
```

Esperado: HTTP 422.

PATCH vacío:

```powershell
Invoke-WebRequest `
    -Method PATCH `
    -Uri http://localhost:5156/api/linea_investigacion/999 `
    -ContentType "application/json" `
    -Body '{}' `
    -SkipHttpErrorCheck
```

Esperado: HTTP 400.

GET inexistente:

```powershell
Invoke-WebRequest `
    -Uri http://localhost:5156/api/linea_investigacion/99999 `
    -SkipHttpErrorCheck
```

Esperado: HTTP 404.

## 8. Cierre

La V1 está lista cuando:

- La API compila sin errores.
- SQL Server funciona en Docker.
- Las cinco tablas existen.
- Los CRUD de las cinco entidades responden correctamente.
- POST devuelve 201.
- DELETE devuelve 204 y realiza borrado lógico.
- PUT incompleto devuelve 422.
- PATCH vacío devuelve 400.
- GET inexistente devuelve 404.
- `.env` está ignorado por Git.