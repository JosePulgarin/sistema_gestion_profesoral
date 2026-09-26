# Investigación y decisiones — V1 Gestión Profesoral

> Este documento registra las decisiones de arquitectura de la V1.  
> Su propósito es evitar volver a discutir decisiones ya tomadas sin una razón nueva.

## D1 — Arquitectura por capas

**Contexto.** La API debe manejar cinco entidades y crecer sin concentrar toda la lógica en los controladores.

**Alternativas evaluadas.**

- API mínima con toda la lógica en `Program.cs`
- Controlador conectado directamente a SQL Server
- Controller → Servicio → Repositorio con interfaces

**Decisión.** Se usa la arquitectura:

```text
Controllers → Servicios → Repositorios → SQL Server
```

Cada capa tiene una responsabilidad:

- El controlador recibe la petición HTTP y devuelve respuestas HTTP.
- El servicio aplica las reglas de negocio.
- El repositorio ejecuta SQL Server.
- Las interfaces desacoplan servicios y repositorios.

**Razón.** Permite mantener el código organizado, probar la lógica sin depender directamente de SQL Server y repetir el patrón en las cinco entidades.

**Alternativas descartadas.**

- Minimal APIs: simplifican el inicio, pero no siguen el patrón de capas exigido.
- SQL dentro de controladores: mezcla HTTP, negocio y datos en una sola clase.

---

## D2 — SQL Server en Docker

**Contexto.** La API necesita una base de datos reproducible para todo el equipo.

**Alternativas evaluadas.**

- SQL Server instalado directamente en Windows
- SQLite
- SQL Server 2022 dentro de Docker

**Decisión.** Se usa SQL Server 2022 en Docker.

**Configuración local.**

```text
Host: localhost,11467
Base de datos: gestion_profesoral
Usuario: sa
```

**Razón.** Docker evita diferencias entre computadores y permite levantar la misma infraestructura con `docker compose up -d`.

**Alternativas descartadas.**

- SQL Server local: cada integrante puede tener versiones, credenciales o configuraciones diferentes.
- SQLite: no representa el motor SQL Server requerido por el proyecto.

---

## D3 — Script SQL V1 propio

**Contexto.** No se tenía disponible el script original completo del curso.

**Decisión.** Se creó `db/gestion_profesoral_v1.sql` para la V1.

**Alcance del script.**

Crea únicamente las cinco tablas usadas por la API:

- `area_conocimiento`
- `termino_clave`
- `linea_investigacion`
- `programa`
- `red`

**Razón.** La API V1 solo expone CRUD para estas entidades; crear tablas no utilizadas aumentaría el alcance sin aportar a los criterios de aceptación.

**Correcciones frente al script original.**

- `area_conocimiento.id` usa `VARCHAR(10)` porque admite códigos como `1A01`.
- `area_conocimiento.disciplina` usa `VARCHAR(200)`.
- `programa.nombre` usa `VARCHAR(150)`.
- Las cinco tablas incluyen `activo BIT NOT NULL DEFAULT 1`.

---

## D4 — Borrado lógico

**Contexto.** El proyecto debe conservar los registros eliminados.

**Alternativas evaluadas.**

- `DELETE FROM tabla`
- `UPDATE tabla SET activo = 0`

**Decisión.** Los endpoints DELETE hacen borrado lógico:

```sql
UPDATE tabla
SET activo = 0
WHERE clave = @clave
  AND activo = 1;
```

**Razón.** Conserva el historial y evita la pérdida definitiva de información.

**Consecuencias.**

- Las consultas de lista deben filtrar `activo = 1`.
- Consultar o eliminar nuevamente un registro inactivo responde `404`.
- No se debe usar `DELETE FROM` en los repositorios de V1.

---

## D5 — Validación por petición

**Contexto.** POST, PUT y PATCH tienen reglas diferentes.

**Decisión.** Se usan clases de petición separadas para crear, reemplazar y actualizar parcialmente.

```text
EntidadCrear.cs
EntidadReemplazo.cs
EntidadActualizar.cs
```

**Razón.**

- POST crea un registro.
- PUT exige todos los campos de negocio.
- PATCH acepta solo los campos que se desean modificar.
- PATCH con body vacío devuelve `400`.
- Datos inválidos devuelven `422`.

---

## D6 — PUT y PATCH no son iguales

**Decisión.**

- `PUT` reemplaza todos los campos de negocio.
- `PATCH` actualiza parcialmente.

**Ejemplo.**

Un body como este:

```json
{
  "nombre": "Nuevo nombre"
}
```

- En PUT debe fallar con `422` si faltan campos obligatorios.
- En PATCH debe funcionar si `nombre` es un campo actualizable.

---

## D7 — Seguridad de la conexión

**Decisión.** La cadena de conexión vive en `.env`.

```text
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=Paradigmas123!;TrustServerCertificate=True;
```

**Razón.** Las credenciales no deben estar en `Program.cs` ni en `appsettings.json`.

**Regla.**

- `.env` no se versiona.
- `.env.example` sí se puede versionar, sin secretos reales.

---

## D8 — Flujo Git

**Decisión.**

- Los compañeros trabajan en una rama personal.
- Los cambios se envían por Pull Request hacia `main`.
- No se trabaja directamente sobre `main`.

**Razón.** El Pull Request permite revisión del equipo antes de integrar los cambios.