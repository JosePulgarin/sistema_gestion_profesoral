# Tareas — V1 Gestión Profesoral

> Regla: no avanzar de fase sin ejecutar y registrar su verificación.

## Fase 0 — Spec kit y estructura

- [x] Crear el repositorio del equipo
- [x] Crear la rama personal de trabajo
- [x] Crear la estructura de carpetas
- [x] Definir los documentos de especificación
- [x] Definir la arquitectura por capas

**Verificar:**

```powershell
Get-ChildItem .\docs\spec_kit\versiones\v1_gestion_profesoral\
```

Resultado esperado: documentos de la V1 presentes.

---

## Fase 1 — Infraestructura de base de datos

- [x] Crear `docker-compose.yml`
- [x] Configurar SQL Server 2022
- [x] Exponer SQL Server por el puerto `11467`
- [x] Crear `db/gestion_profesoral_v1.sql`
- [x] Definir las cinco tablas V1
- [x] Agregar la columna `activo`
- [x] Crear `.env.example`

**Verificar:**

```powershell
docker compose up -d
docker ps
```

Resultado esperado: SQL Server activo en `localhost:11467`.

---

## Fase 2 — Configuración de la API

- [x] Configurar `Program.cs`
- [x] Cargar variables de entorno desde `.env`
- [x] Obtener la cadena de conexión
- [x] Configurar respuestas personalizadas para validación 422
- [x] Crear la excepción `NoEncontradoExcepcion`
- [x] Configurar diagnóstico en `/`

**Verificar:**

```powershell
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

Resultado esperado:

```text
Build succeeded.
```

---

## Fase 3 — Primera rebanada vertical

Entidad: `linea_investigacion`.

- [x] Crear modelo
- [x] Crear peticiones de crear, reemplazar y actualizar
- [x] Crear interfaz de repositorio
- [x] Crear repositorio SQL Server
- [x] Crear interfaz de servicio
- [x] Crear servicio
- [x] Crear controlador
- [x] Registrar dependencias en `Program.cs`
- [x] Implementar GET, GET por id, POST, PUT, PATCH y DELETE

**Verificar:**

```powershell
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

Resultado esperado: compilación exitosa.

---

## Fase 4 — CRUD de área de conocimiento

- [x] Implementar CRUD de `area_conocimiento`
- [x] Usar `id VARCHAR(10)`
- [x] Validar códigos como `1A01`
- [x] Implementar borrado lógico
- [x] Filtrar registros activos

**Verificar:**

```powershell
Invoke-RestMethod http://localhost:5156/api/area_conocimiento
```

Resultado esperado: HTTP 200.

---

## Fase 5 — CRUD de término clave

- [x] Implementar CRUD de `termino_clave`
- [x] Usar `termino` como clave
- [x] Usar la clave de texto en la URL
- [x] Implementar borrado lógico

**Verificar:**

```powershell
Invoke-RestMethod http://localhost:5156/api/termino_clave
```

Resultado esperado: HTTP 200.

---

## Fase 6 — CRUD de programa

- [x] Implementar CRUD de `programa`
- [x] Implementar sus once campos de negocio
- [x] Usar `id` enviado por el cliente
- [x] Implementar borrado lógico

**Verificar:**

```powershell
Invoke-RestMethod http://localhost:5156/api/programa
```

Resultado esperado: HTTP 200.

---

## Fase 7 — CRUD de red

- [x] Implementar CRUD de `red`
- [x] Usar `idr` como clave
- [x] Confirmar que las rutas no usen `{id}`
- [x] Implementar borrado lógico

**Verificar:**

```powershell
Invoke-RestMethod http://localhost:5156/api/red
```

Resultado esperado: HTTP 200.

---

## Fase 8 — Pruebas y cierre

- [ ] Ejecutar el smoke test completo de `7_quickstart.md`
- [ ] Probar las 30 rutas: 6 rutas por cada una de las 5 entidades
- [ ] Verificar códigos 200, 201, 204, 400, 404 y 422
- [ ] Verificar el borrado lógico en las cinco tablas
- [ ] Verificar que PATCH vacío responda 400
- [ ] Verificar que PUT incompleto responda 422
- [ ] Verificar que `.env` esté ignorado
- [x] Crear Pull Request hacia `main`
- [ ] Revisar y aprobar el Pull Request
- [ ] Integrar el Pull Request a `main`
- [ ] Crear el tag `v1`

**Verificar:**

```powershell
git check-ignore .env
git status
git log --oneline -5
```

Resultado esperado:

- `.env` aparece como ignorado.
- No hay cambios pendientes.
- El historial contiene los commits de la V1.