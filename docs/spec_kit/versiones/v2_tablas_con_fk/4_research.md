# Investigación y Registro de Decisiones de Arquitectura (ADR) — V2

> **Módulo:** Gestión Profesoral  
> **Propósito:** Justificar formalmente las decisiones técnicas adoptadas para las 11 entidades con claves foráneas.

---

## ADR-01: Tratamiento de Errores por Violación de Integridad Referencial (FK)

* **Contexto:** Al insertar o modificar un registro con una clave foránea inexistente (o al intentar alterar una relación con dependencias activas), SQL Server genera una `SqlException` con el número de error `547`. Sin control, la API respondería con error no controlado `500 Internal Server Error`, violando las buenas prácticas REST.
* **Alternativas:**
  1. Validar manualmente cada FK con consultas previas `SELECT COUNT(*)` antes de cada `INSERT`/`UPDATE`.
  2. Capturar `SqlException` con `Number == 547` en un Middleware global / filtro de excepciones y mapearlo a una respuesta HTTP estandarizada.
* **Decisión:** Capturar `SqlException` (error `547`) mediante Middleware / Exception Handler en ASP.NET Core y retornar **`400 Bad Request`** con un objeto JSON descriptivo:
  ```json
  {
    "error": "Violación de integridad referencial",
    "mensaje": "La entidad padre especificada no existe o el registro posee dependencias asociadas."
  }
  ```
* **Justificación:** Reduce el sobrecosto de red y base de datos (evita round-trips adicionales de verificación previa) delegando la validación atómica en el motor de base de datos, entregando un mensaje limpio y comprensible al cliente.

---

## ADR-02: Carga de Datos para Selectores Desplegables en Frontend

* **Contexto:** El Frontend debe sustituir entradas de texto plano por listas desplegables (`<select>`) para todas las relaciones foráneas (ej. seleccionar docente por nombre en lugar de digitar su cédula a ciegas).
* **Alternativas:**
  1. Crear endpoints especiales de "combos ligeros" (ej. `/api/docente/combo` que retorne solo `{cedula, nombre_completo}`).
  2. Reutilizar directamente los endpoints existentes `GET /api/{entidad}` que ya devuelven las colecciones activas.
* **Decisión:** Reutilizar los endpoints estándar `GET /api/{entidad}` ya provistos por la API REST. El frontend mapea dinámicamente:
  * Docente: `<option value="{cedula}">{nombres} {apellidos} ({cedula})</option>`
  * Línea de Investigación: `<option value="{id}">{nombre}</option>`
  * Programa: `<option value="{id}">{nombre}</option>`
  * Red: `<option value="{idr}">{nombre} ({pais})</option>`
  * Área de Conocimiento: `<option value="{id}">{id} - {disciplina}</option>`
  * Estudios Realizados: `<option value="{id}">{titulo} - {universidad} (Docente: {docente})</option>`
* **Justificación:** Respeta el principio YAGNI y la arquitectura REST existente sin crear endpoints redundantes. El volumen de datos de prueba es moderado y el filtrado por `activo = 1` ya viene garantizado por la API.

---

## ADR-03: Mapeo de Identificadores y Erratas Históricas del Script

* **Contexto:** El script oficial de base de datos presenta discrepancias tipográficas y de tipos de datos:
  1. La tabla `experiecia` carece de la letra 'n' en su nombre.
  2. La columna `nacionalidaad` en `docente` posee doble 'a'.
  3. En `estudio_ac`, el script define `area_conocimiento INT`, pero en la tabla maestra `area_conocimiento.id` es `VARCHAR(10)` (códigos como `1A01`).
* **Decisión:**
  * Mantener exactamente los nombres del script: tabla `experiecia` y campo `nacionalidaad` para preservar compatibilidad con las especificaciones del aula.
  * Corregir el tipo en `estudio_ac.area_conocimiento` a `VARCHAR(10)` para empatar estrictamente con la clave primaria de `area_conocimiento`.
  * Mantener `docente.cedula` y `estudios_realizados.id` como `INT` ingresados por el cliente (no `IDENTITY`), mientras que `evaluacion_docente`, `reconocimiento` y `experiecia` son autoincrementales `INT IDENTITY(1,1)`.

---

## ADR-04: Implementación de Relaciones Uno a Uno (1:1)

* **Contexto:** Las entidades `apoyo_profesoral` y `beca` extienden a `estudios_realizados`. Su clave primaria `estudios` es simultáneamente su clave foránea (`PRIMARY KEY (estudios)`, `FOREIGN KEY (estudios) REFERENCES estudios_realizados(id)`).
* **Decisión:**
  * Al crear (`POST`), el cliente suministra `estudios` en el cuerpo.
  * La capa de servicio valida que el estudio exista y que no posea ya un registro de apoyo o beca asociado. Si ya existe, responde `400 Bad Request` indicando que el estudio ya cuenta con un registro asignado.
  * Las rutas para obtener, actualizar o eliminar reciben `{estudios}` como parámetro de ruta.

---

## ADR-05: Diseño de Rutas para Tablas Puente N:M con Claves Compuestas

* **Contexto:** Cuatro tablas puente (`docente_departamento`, `intereses_futuros`, `red_docente`, `estudio_ac`) tienen claves primarias compuestas por dos campos foráneos.
* **Decisión:** Emplear rutas REST jerárquicas con ambos identificadores en la URL:
  * `GET /api/docente_departamento/{docente}/{departamento}`
  * `PUT /api/docente_departamento/{docente}/{departamento}`
  * `PATCH /api/docente_departamento/{docente}/{departamento}`
  * `DELETE /api/docente_departamento/{docente}/{departamento}`
* **Justificación:** Sigue las convenciones estándar de diseño de APIs RESTful sin requerir crear identificadores sustitutos artificiales (`id`) que alterarían el esquema relacional original.

---

## ADR-06: Estrategia de Borrado Lógico en Tablas con FK

* **Contexto:** La constitución del proyecto prohíbe el borrado físico (`DELETE FROM`).
* **Decisión:**
  * Todas las 11 tablas incorporan la columna `activo BIT NOT NULL DEFAULT 1`.
  * La operación `DELETE` actualiza `activo = 0`.
  * Las consultas `GET` de lista siempre agregan `WHERE activo = 1`.
  * Consultar por clave un registro con `activo = 0` retorna `404 Not Found`.
