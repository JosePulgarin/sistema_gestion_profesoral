# Plan de Trabajo y Hoja de Ruta: Entrega V2 en 3 Días
## Módulo Gestión Profesoral — Flujo Secuencial en Posta (SDD)

> **Documento de ejecución ágil** para el equipo de desarrollo (**José**, **Cristian**, **Juan**) basado en la metodología **Spec-Driven Development (SDD)** y en las directrices de [GUIA_V2.md](GUIA_V2.md).

---

## 1. Filosofía del Flujo en Posta (Carrera de Relevos)

Dado el tiempo limitado y las dependencias jerárquicas de la base de datos (donde no se puede insertar un estudio o una relación sin un docente previo), el trabajo se organiza como una **cadena secuencial**:
1. Cada desarrollador tiene un **bloque cerrado y autónomo**.
2. Nadie empieza a codificar hasta que la especificación (**Spec Kit v2**) esté formalizada.
3. El siguiente compañero recibe una rama con código que compila (`dotnet build` con 0 errores) y datos funcionales para construir encima.
4. Se eliminan los cuellos de botella y los conflictos de fusión (*merge conflicts*) en Git.

---

## 2. Cronograma General y Tiempos Estimados

* **Tiempo total estimado del equipo:** 18 a 24 horas netas de desarrollo.
* **Duración del Sprint:** 3 días consecutivos (1 día por integrante).

```mermaid
flowchart LR
    subgraph D1["DÍA 1: JOSÉ (6-8h)"]
        A1["Spec Kit v2"] --> A2["docente (Raíz)"]
        A2 --> A3["evaluacion + reconocimiento + experiecia"]
    end

    subgraph D2["DÍA 2: CRISTIAN (5-7h)"]
        B1["estudios_realizados"] --> B2["1:1 apoyo_profesoral + beca"]
        B2 --> B3["estudio_ac + Middleware FK"]
    end

    subgraph D3["DÍA 3: JUAN (7-9h)"]
        C1["3 Tablas N:M compuestas"] --> C2["Frontend con <select> dinámicos"]
        C2 --> C3["Regresión V1 + Smoke V2"]
        C3 --> C4["Tag v2 y Cierre"]
    end

    D1 -->|"Pase de estafeta (Push rama-jose)"| D2
    D2 -->|"Pase de estafeta (Push rama-cristian)"| D3
```

---

## 3. Matriz de Responsabilidades y Entregables

| Posta & Responsable | Bloque Asignado | Entradas (Prerrequisitos) | Tareas Detalladas | Entregable / Pase de Estafeta | Tiempo Estimado |
|---|---|---|---|---|---|
| **Posta 1: José**<br>`rama-jose` | **Cimientos, Spec Kit y Entidad Corazón** | Repositorio actual con V1 cerrada y `GUIA_V2.md`. | 1. Redactar el **Spec Kit v2** completo en `docs/spec_kit/versiones/v2_tablas_con_fk/` (documentos 2 al 9).<br>2. Actualizar `0_mapa_versiones.md`.<br>3. Implementar capas completas (Modelo, DTOs, Repo ADO.NET, Servicio, Controller) para **`docente`** (16 campos, FK a `linea_investigacion`).<br>4. Implementar capas para 3 entidades 1:N directas: **`evaluacion_docente`**, **`reconocimiento`** y **`experiecia`**.<br>5. Registrar servicios/repositorios en `Program.cs`. | Rama `rama-jose` compilando con 0 errores y 4 endpoints probados. Base de docentes lista para vincular estudios. | **6 a 8 horas** |
| **Posta 2: Cristian**<br>`rama-cristian` | **Submódulo Académico, Relaciones 1:1 y Manejo de FK** | `git pull origin rama-jose` con `docente` operativo. | 1. Implementar CRUD de **`estudios_realizados`** (FK `docente`).<br>2. Implementar relaciones 1:1: **`apoyo_profesoral`** y **`beca`** (PK/FK en campo `estudios`).<br>3. Implementar tabla puente **`estudio_ac`** (N:M con `area_conocimiento`, asegurando tipo `VARCHAR(10)`).<br>4. Configurar middleware de captura de `SqlException` (error 547 de SQL Server) para responder HTTP 400 amigable cuando una FK falle.<br>5. Registrar dependencias en `Program.cs`. | Rama `rama-cristian` con 8 entidades operativas y probadas con relaciones padre-hijo. | **5 a 7 horas** |
| **Posta 3: Juan**<br>`rama/juan` | **Tablas N:M Compuestas, Frontend Completo, Regresión y Cierre** | `git pull origin rama-cristian` con 8 entidades funcionales. | 1. Implementar las 3 tablas puente restantes con PK compuesta: **`docente_departamento`**, **`intereses_futuros`**, **`red_docente`**.<br>2. Diseñar rutas compuestas (ej. `DELETE /api/docente-departamento/{docente}/{departamento}`).<br>3. **Frontend V2**: Actualizar `wwwroot/index.html` para incorporar las 11 entidades y reemplazar inputs planos por **`<select>` dinámicos** que consulten las entidades padre.<br>4. Ejecutar suite de regresión V1 (5 tablas) y smoke test V2 (11 tablas).<br>5. PR final a `main`, generar **tag `v2`** y documento de liberación. | **Entrega formal V2 completa, verificada y desplegada.** | **7 a 9 horas** |

---

## 4. Detalle Operativo Día a Día

### Día 1 — José: Cimientos, Spec Kit y Entidad Núcleo
1. **Paso 1: Especificación SDD (Compuerta 3)**:
   - Crear directorio `docs/spec_kit/versiones/v2_tablas_con_fk/`.
   - Generar `2_spec.md`, `3_plan.md`, `4_research.md`, `5_data_model.md`, `6_contracts.md`, `7_quickstart.md`, `8_tasks.md`, `9_checklist.md`.
   - Actualizar `0_mapa_versiones.md` (V1 = Cerrada, V2 = En curso).
2. **Paso 2: Construcción de `docente`**:
   - Modelo: `Modelos/Docente.cs`
   - DTOs: `DocenteCrear.cs`, `DocenteReemplazo.cs`, `DocenteActualizar.cs`
   - Repositorio: `IDocenteRepositorio.cs` y `RepositorioDocenteSqlServer.cs` (con SQL parametrizado y borrado lógico `activo = 1/0`).
   - Servicio: `IDocenteServicio.cs` y `ServicioDocente.cs` (validar que `linea_investigacion_principal` exista si no es null).
   - Controlador: `Controllers/DocenteController.cs` (6 rutas).
3. **Paso 3: Construcción de Hijas 1:N**:
   - Replicar el patrón para `evaluacion_docente`, `reconocimiento`, `experiecia`.
4. **Paso 4: Pase de estafeta**:
   ```bash
   git add .
   git commit -m "feat(v2): cimientos spec kit, entidad docente y tablas 1:n directas"
   git push origin rama-jose
   # Notificar a Cristian para iniciar Día 2
   ```

---

### Día 2 — Cristian: Estudios, Tablas 1:1 y Middleware de Integridad
1. **Paso 1: Sincronización**:
   ```bash
   git checkout rama-cristian
   git pull origin rama-jose
   ```
2. **Paso 2: Construcción de `estudios_realizados`**:
   - Entidad padre para formación académica vinculada a `docente(cedula)`.
3. **Paso 3: Construcción de Tablas 1:1 (`apoyo_profesoral`, `beca`)**:
   - Particularidad técnica: la clave primaria `estudios` es a la vez clave foránea hacia `estudios_realizados(id)`.
   - Validar en el servicio que el estudio exista y que no tenga ya un apoyo/beca asociado (relación 1 a 1).
4. **Paso 4: Construcción de `estudio_ac`**:
   - Tabla puente con PK compuesta `(estudio, area_conocimiento)`.
   - **Atención:** `area_conocimiento` debe mapearse como `VARCHAR(10)` para empatar con la tabla de la V1.
5. **Paso 5: Middleware de Error FK en `Program.cs`**:
   - Capturar excepción `SqlException` con número de error `547` (violación de Foreign Key) y traducirla a `400 Bad Request` con mensaje entendible al cliente.
6. **Paso 6: Pase de estafeta**:
   ```bash
   git add .
   git commit -m "feat(v2): modulo estudios, relaciones 1:1, estudio_ac y manejo de errores fk"
   git push origin rama-cristian
   # Notificar a Juan para iniciar Día 3
   ```

---

### Día 3 — Juan: Tablas N:M, Frontend con Selects, Calidad y Tag v2
1. **Paso 1: Sincronización**:
   ```bash
   git checkout rama/juan
   git pull origin rama-cristian
   ```
2. **Paso 2: Tablas N:M restantes con Claves Compuestas**:
   - `docente_departamento` (docente, departamento → `programa.id`)
   - `intereses_futuros` (docente, termino_clave → `termino_clave.termino`)
   - `red_docente` (red → `red.idr`, docente)
   - Rutas en controladores adaptadas para dos identificadores:
     - `GET /api/docente-departamento/{docente}/{departamento}`
     - `DELETE /api/docente-departamento/{docente}/{departamento}`
3. **Paso 3: Actualización del Frontend (`wwwroot/index.html`)**:
   - Integrar las 11 entidades en el menú de navegación lateral.
   - En los formularios de creación/edición, implementar elementos `<select>` dinámicos que se pueblan mediante `fetch`:
     - Select de Docentes: muestra `Nombre Apellido (Cédula)` consumiendo `/api/docente`.
     - Select de Línea de Investigación consumiendo `/api/linea_investigacion`.
     - Select de Programas consumiendo `/api/programa`.
     - Select de Redes consumiendo `/api/red`.
     - Select de Áreas de Conocimiento consumiendo `/api/area_conocimiento`.
4. **Paso 4: Suite de Regresión y Pruebas**:
   - Ejecutar la suite de regresión V1: verificar que las 5 tablas iniciales siguen funcionando al 100%.
   - Ejecutar smoke test de las 11 tablas de la V2.
   - Verificar `9_checklist.md`.
5. **Paso 5: PR Final y Tag v2**:
   ```bash
   git checkout main
   git merge rama/juan
   git tag -a v2 -m "Versión 2 - Gestión Profesoral (11 tablas con FK + Front con Selects)"
   git push origin main --tags
   ```

---

## 5. Reglas Innegociables del Proyecto

1. **Spec-Driven Development:** Prohibido programar código antes de completar el Spec Kit.
2. **Cero Anticipación (YAGNI):** No implementar login, usuarios ni JWT (exclusivo de V3).
3. **Borrado Lógico Estricto:** Toda eliminación es `UPDATE SET activo = 0`, filtrando registros inactivos en las consultas `GET`.
4. **Seguridad:** Cero secretos o credenciales quemadas en el código; todo a través de variables de entorno (`.env`).
5. **Estándar de Nomenclatura:** Código, modelos, DTOs y comentarios estrictamente en **español** con serialización `snake_case`.
