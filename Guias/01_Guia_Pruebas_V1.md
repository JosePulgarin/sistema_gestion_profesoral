# Guía de Pruebas V1 — Gestión Profesoral

## ORDEN DE EJECUCIÓN

### Paso 1: Iniciar Docker Desktop

Abre Docker Desktop desde tu escritorio. Espera a que el icono esté **verde** (running).

### Paso 2: Levantar SQL Server

```bash
cd equipo-api
docker compose up -d
```

Verificar que esté corriendo:
```bash
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"
```

Debes ver:
```
NAMES                          STATUS       PORTS
gestion-profesoral-sqlserver   Up About     0.0.0.0:11467->1433/tcp
```

### Paso 3: Esperar a que SQL Server esté listo (15-20 segundos)

```bash
# Probar conexión a SQL Server:
docker exec gestion-profesoral-sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -Q "SELECT COUNT(*) FROM gestion_profesoral.area_conocimiento;" -W
```

Si responde `218`, SQL Server está listo.

### Paso 4: Compilar y correr la API

```bash
# Terminal 1 - Compilar:
cd equipo-api
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj

# Terminal 1 - Correr:
cd equipo-api/ApiGestionProfesoral
dotnet run --launch-profile http
```

La API debe iniciar en `http://localhost:5156/`.

### Paso 5: Abrir el Frontend

```bash
# Abrir el HTML del frontend:
xdg-open equipo-api/ApiGestionProfesoral/gestion-profesoral-crud.html
```

O simplemente haz doble clic en el archivo `gestion-profesoral-crud.html`.

---

## PRUEBAS CON POSTMAN (o curl)

### 1. Diagnóstico (GET /)

```bash
curl http://localhost:5156/
```

Esperado:
```json
{"mensaje":"API Gestión Profesoral funcionando","version":"v1","contratos":"docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md"}
```

---

### 2. PRUEBAS PARA CADA ENTIDAD (6 endpoints × 5 entidades = 30 endpoints)

---

## A) ÁREA DE CONOCIMIENTO (`/api/area_conocimiento`)

**Clave:** `id` VARCHAR(10), la envía el cliente

```bash
# GET lista (debe devolver 218 registros activos)
curl http://localhost:5156/api/area_conocimiento

# GET por ID
curl http://localhost:5156/api/area_conocimiento/1A01

# POST crear (retorna 201 con el id)
curl -X POST http://localhost:5156/api/area_conocimiento \
  -H "Content-Type: application/json" \
  -d '{"id":"ZZ99","nombre":"Área de prueba","disciplina":"Disciplina de prueba"}'

# PUT reemplazar (retorna 200)
curl -X PUT http://localhost:5156/api/area_conocimiento/ZZ99 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Área actualizada","disciplina":"Disciplina actualizada"}'

# PATCH actualización parcial (retorna 200)
curl -X PATCH http://localhost:5156/api/area_conocimiento/ZZ99 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Solo el nombre cambió"}'

# DELETE borrado lógico (retorna 204)
curl -X DELETE http://localhost:5156/api/area_conocimiento/ZZ99
```

---

## B) TÉRMINO CLAVE (`/api/termino_clave`)

**Clave:** `termino` VARCHAR(30) en la URL (no hay `id`)

```bash
# GET lista
curl http://localhost:5156/api/termino_clave

# GET por término
curl http://localhost:5156/api/termino_clave/mi_termino

# POST crear
curl -X POST http://localhost:5156/api/termino_clave \
  -H "Content-Type: application/json" \
  -d '{"termino":"mi_termino","descripcion":"Descripción del término"}'

# PUT reemplazar
curl -X PUT http://localhost:5156/api/termino_clave/mi_termino \
  -H "Content-Type: application/json" \
  -d '{"descripcion":"Descripción actualizada"}'

# PATCH actualización parcial
curl -X PATCH http://localhost:5156/api/termino_clave/mi_termino \
  -H "Content-Type: application/json" \
  -d '{"descripcion":"Solo cambia la descripción"}'

# DELETE borrado lógico
curl -X DELETE http://localhost:5156/api/termino_clave/mi_termino
```

---

## C) LÍNEA DE INVESTIGACIÓN (`/api/linea_investigacion`)

**Clave:** `id` INT, es identity (el POST no envía id, la respuesta 201 lo incluye)

```bash
# GET lista
curl http://localhost:5156/api/linea_investigacion

# GET por ID
curl http://localhost:5156/api/linea_investigacion/1

# POST crear (NO envías id, la API retorna el id generado)
curl -X POST http://localhost:5156/api/linea_investigacion \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Línea de prueba","descripcion":"Descripción de la línea"}'

# PUT reemplazar (reemplaza TODOS los campos)
curl -X PUT http://localhost:5156/api/linea_investigacion/1 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Línea actualizada","descripcion":"Nueva descripción","activo":true}'

# PATCH actualización parcial (solo envías lo que quieres cambiar)
curl -X PATCH http://localhost:5156/api/linea_investigacion/1 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Solo cambia el nombre"}'

# DELETE borrado lógico
curl -X DELETE http://localhost:5156/api/linea_investigacion/1
```

---

## D) PROGRAMA (`/api/programa`)

**Clave:** `id` INT, la envía el cliente

```bash
# GET lista
curl http://localhost:5156/api/programa

# GET por ID
curl http://localhost:5156/api/programa/1

# POST crear
curl -X POST http://localhost:5156/api/programa \
  -H "Content-Type: application/json" \
  -d '{"id":9999,"nombre":"Programa de prueba","tipo":"Pregrado","facultad":"Ingeniería"}'

# PUT reemplazar
curl -X PUT http://localhost:5156/api/programa/9999 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Programa actualizado","tipo":"Pregrado","facultad":"Ingeniería","nivel":"Alto","metodologia":"Presencial","numero_creditos":120,"duracion_semestres":10,"titulo_otorgado":"Ingeniero","estado":"Activo","fecha_creacion":"2020-01-15","fecha_cierre":null}'

# PATCH actualización parcial
curl -X PATCH http://localhost:5156/api/programa/9999 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Solo el nombre cambió"}'

# DELETE borrado lógico
curl -X DELETE http://localhost:5156/api/programa/9999
```

---

## E) RED (`/api/red`)

**Clave:** `idr` INT (se llama `idr`, no `id`)

```bash
# GET lista
curl http://localhost:5156/api/red

# GET por idr
curl http://localhost:5156/api/red/1

# POST crear
curl -X POST http://localhost:5156/api/red \
  -H "Content-Type: application/json" \
  -d '{"idr":9999,"nombre":"Red de prueba","descripcion":"Descripción de la red"}'

# PUT reemplazar
curl -X PUT http://localhost:5156/api/red/9999 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Red actualizada","descripcion":"Nueva descripción"}'

# PATCH actualización parcial
curl -X PATCH http://localhost:5156/api/red/9999 \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Solo el nombre"}'

# DELETE borrado lógico
curl -X DELETE http://localhost:5156/api/red/9999
```

---

## PRUEBAS DE CÓDIGOS HTTP

| Método | Ruta | Código esperado | Cuándo |
|--------|------|-----------------|--------|
| GET | `/api/{entidad}` | 200 | Siempre (retorna array) |
| GET | `/api/{entidad}/{clave}` | 200 | Si el registro existe y está activo |
| GET | `/api/{entidad}/{clave}` | 404 | Si no existe o está inactivo |
| POST | `/api/{entidad}` | 201 | Si el body es válido |
| POST | `/api/{entidad}` | 422 | Si falta un campo requerido |
| PUT | `/api/{entidad}/{clave}` | 200 | Si existe y el body está completo |
| PUT | `/api/{entidad}/{clave}` | 422 | Si falta algún campo requerido |
| PUT | `/api/{entidad}/{clave}` | 404 | Si no existe |
| PATCH | `/api/{entidad}/{clave}` | 200 | Si existe y hay al menos 1 campo |
| PATCH | `/api/{entidad}/{clave}` | 400 | Si el body está vacío |
| PATCH | `/api/{entidad}/{clave}` | 404 | Si no existe |
| DELETE | `/api/{entidad}/{clave}` | 204 | Si existe y está activo |
| DELETE | `/api/{entidad}/{clave}` | 404 | Si no existe o ya está inactivo |

---

## PRUEBAS DE SEGURIDAD

```bash
# Verificar que .env NO está en git:
git check-ignore equipo-api/.env
# Debe retornar: equipo-api/.env

# Verificar que NO hay secretos en el historial:
git log --all --diff-filter=A -- '*.env' -- '*.env.example'
# Solo debe aparecer .env.example

# Verificar que appsettings.json NO tiene cadena de conexión:
cat equipo-api/ApiGestionProfesoral/appsettings.json
# NO debe tener ConnectionStrings
```

---

## PRUEBAS DE BASE DE DATOS

```bash
# Contar registros de cada tabla:
docker exec gestion-profesoral-sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral -Q "
    SELECT 'area_conocimiento' AS tabla, COUNT(*) AS total FROM area_conocimiento
    UNION ALL SELECT 'programa', COUNT(*) FROM programa
    UNION ALL SELECT 'termino_clave', COUNT(*) FROM termino_clave
    UNION ALL SELECT 'linea_investigacion', COUNT(*) FROM linea_investigacion
    UNION ALL SELECT 'red', COUNT(*) FROM red;
  " -W
```

Resultado esperado:
```
tabla                   total
----------------------- -----
area_conocimiento       218
programa                191
termino_clave           0
linea_investigacion     0
red                     0
```

---

## VERIFICAR BORRADO LÓGICO

```bash
# Crear un registro, eliminarlo, verificar que sigue en la BD pero inactivo:
curl -X POST http://localhost:5156/api/linea_investigacion \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Test borrado","descripcion":"Para probar"}'

# Anotar el id retornado, luego eliminar:
curl -X DELETE http://localhost:5156/api/linea_investigacion/{id}

# Verificar en la BD que activo = 0:
docker exec gestion-profesoral-sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral \
  -Q "SELECT id, nombre, activo FROM linea_investigacion WHERE id = {id};" -W
```

---

## FRONTEND (HTML)

### Cómo usarlo:

1. Asegúrate de que la API esté corriendo en `http://localhost:5156`
2. Abre `gestion-profesoral-crud.html` en tu navegador
3. El panel muestra:
   - **Sidebar:** Selector de las 5 entidades
   - **Tabla:** Lista los registros activos
   - **Formulario:** Crear/Editar registros
   - **Botones:** Actualizar, Nuevo, Probar API, PATCH parcial, Borrado lógico

### Qué probar en el frontend:

| Acción | Resultado esperado |
|--------|-------------------|
| Clic en "Probar API" | Mensaje verde "La API respondió correctamente" |
| Clic en "Actualizar" | Se cargan los registros de la entidad actual |
| Seleccionar entidad | Se cambia la tabla y el formulario |
| Llenar formulario + "Guardar" | POST exitoso, registro aparece en la tabla |
| Clic "Editar" en una fila | Se carga el registro en el formulario |
| Cambiar campos + "Guardar" | PUT exitoso, registro actualizado |
| Clic "PATCH parcial" | PATCH con solo los campos modificados |
| Clic "Borrado lógico" | DELETE, registro desaparece de la tabla |

### Notas del frontend:

- CORS ya está configurado para `http://127.0.0.1:5500` y `http://localhost:5500`
- El frontend usa `snake_case` para los nombres de campo (coincide con la API)
- Soporta modo oscuro/claro (botón 🌙/☀️)
- Responsive para móviles

---

## CHECKLIST FINAL DE VERIFICACIÓN

```bash
# 1. Docker corriendo:
docker ps

# 2. SQL Server respondiendo:
docker exec gestion-profesoral-sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Paradigmas123!' -C \
  -d gestion_profesoral -Q "SELECT 1;" -W

# 3. API compilando:
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj

# 4. API respondiendo:
curl http://localhost:5156/

# 5. .env no versionado:
git check-ignore equipo-api/.env

# 6. 30 endpoints funcionando (probar con curl o Postman)

# 7. Frontend abierto y conectado:
xdg-open equipo-api/ApiGestionProfesoral/gestion-profesoral-crud.html
```
