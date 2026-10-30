# Plan de Tareas de Construcción — V2 Tablas con Claves Foráneas

> **Flujo:** Metodología SDD — Flujo Secuencial en Posta de 3 Días (**José**, **Cristian**, **Juan**).  
> **Regla innegociable:** No se avanza de fase sin compilar con 0 errores y registrar la verificación funcional.

---

## Fase 0 — Cierre de V1 y Especificación V2 (Spec Kit)
- [x] Crear tag local `v1` en Git sobre el commit de cierre de la V1 (`00e9154`).
- [x] Crear `docs/spec_kit/versiones/0_mapa_versiones.md` (V1 = Cerrada, V2 = En curso).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/2_spec.md` (Alcance y criterios de aceptación).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/3_plan.md` (Inventario de capas y diseño).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/4_research.md` (Decisiones ADR: errores FK, selects, erratas).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/5_data_model.md` (Definición de 11 tablas con FK y cardinalidad).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/6_contracts.md` (Contratos REST de las 11 entidades y claves compuestas).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/7_quickstart.md` (Smoke test ordenado y regresión).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/8_tasks.md` (Plan de tareas por fases).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/9_checklist.md` (Compuerta 3 de revisión previa).
- [x] Redactar `docs/spec_kit/versiones/v2_tablas_con_fk/GUIA_IA2.md` (Directrices para copilotos de IA).

---

## Fase 1 — Infraestructura de Base de Datos V2
- [x] Crear el script `db/gestion_profesoral_v2.sql` con la creación de las 11 tablas, FKs referenciando a la V1 y columna `activo BIT NOT NULL DEFAULT 1`.
- [x] Aplicar `gestion_profesoral_v2.sql` en SQL Server Docker.
- [x] Verificar que las 16 tablas coexisten activas en el esquema.

---

## Fase 2 — Posta 1 (José): Entidad Núcleo `docente`
- [x] Modelo de dominio: `Modelos/Docente.cs` (16 campos + `activo`).
- [x] DTOs de petición: `DocenteCrear.cs`, `DocenteReemplazo.cs`, `DocenteActualizar.cs`.
- [x] Repositorio: `IDocenteRepositorio.cs` y `RepositorioDocenteSqlServer.cs` (ADO.NET parametrizado, filtrando `activo = 1`).
- [x] Servicio: `IDocenteServicio.cs` y `ServicioDocente.cs` (validar existencia previa de cédula y verificar línea de investigación si no es null).
- [x] Controlador: `Controllers/DocenteController.cs` (6 rutas REST).
- [x] Registrar dependencias en `Program.cs`.
- [x] Verificar compilación (`dotnet build`) y pruebas en `GET /api/docente` y `POST /api/docente`.

---

## Fase 3 — Posta 1 (José): Entidades Hijas 1:N Directas
- [x] **`evaluacion_docente`**: Modelo, DTOs, Repositorio, Servicio y Controlador (`/api/evaluacion_docente`).
- [x] **`reconocimiento`**: Modelo, DTOs, Repositorio, Servicio y Controlador (`/api/reconocimiento`).
- [x] **`experiecia`**: Modelo, DTOs, Repositorio, Servicio y Controlador (`/api/experiecia`).
- [x] Registrar servicios y repositorios en `Program.cs`.
- [x] Verificar compilación limpia y pruebas de endpoints dependientes con docente creado.
- [x] **Pase de estafeta a Cristian (`rama-cristian`)**: Commit y push en `rama-jose`.

---

## Fase 4 — Posta 2 (Cristian): Submódulo Académico y Manejo de Errores FK
- [x] Sincronizar cambios de `rama-jose` en `rama-cristian`.
- [x] **`estudios_realizados`**: Capas completas para títulos vinculados a `docente(cedula)`.
- [x] **`apoyo_profesoral`** (1:1): Capas completas con PK/FK `estudios`.
- [x] **`beca`** (1:1): Capas completas con PK/FK `estudios`.
- [x] **`estudio_ac`** (Puente N:M): Capas completas con PK compuesta `(estudio, area_conocimiento)` (`VARCHAR(10)`).
- [x] Configurar middleware o filtro de excepciones en `Program.cs` para traducir `SqlException` 547 a `400 Bad Request`.
- [x] Verificar compilación y pruebas de integridad referencial.
- [x] **Pase de estafeta a Juan (`rama/juan`)**: Commit y push en `rama-cristian`.

---

## Fase 5 — Posta 3 (Juan): Tablas N:M Compuestas Restantes
- [x] Sincronizar cambios de `rama-cristian` en `rama/juan`.
- [x] **`docente_departamento`**: Capas con PK `(docente, departamento)` apuntando a `programa(id)`.
- [x] **`intereses_futuros`**: Capas con PK `(docente, termino_clave)` apuntando a `termino_clave(termino)`.
- [x] **`red_docente`**: Capas con PK `(red, docente)` apuntando a `red(idr)`.
- [x] Registrar dependencias en `Program.cs`.
- [x] Verificar compilación limpia de los 11 controladores.

---

## Fase 6 — Posta 3 (Juan): Frontend con Selectores Dinámicos
- [x] Actualizar navegación lateral en `ApiGestionProfesoral/wwwroot/index.html` para incluir las 11 entidades.
- [x] Sustituir campos de texto de claves foráneas por elementos `<select>` en los formularios.
- [x] Implementar la carga asíncrona (`fetch`) de opciones para:
  - Select de docentes.
  - Select de líneas de investigación.
  - Select de programas académicos.
  - Select de redes.
  - Select de áreas de conocimiento.
  - Select de estudios realizados.
- [x] Validar experiencia de usuario y feedback visual ante errores 400/422.

---

## Fase 7 — Posta 3 (Juan): Regresión, Cierre y Tag v2
- [x] Ejecutar la suite de regresión completa de la V1 (5 tablas operando sin regresión).
- [x] Ejecutar el smoke test completo de la V2 (11 tablas creadas, leídas y borradas lógicamente).
- [x] Validar la lista de chequeo final en `9_checklist.md`.
- [x] Crear Pull Request a `main`, fusionar y crear el **tag `v2`**.
