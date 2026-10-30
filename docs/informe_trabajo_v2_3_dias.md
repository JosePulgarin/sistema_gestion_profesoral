# Informe de trabajo: entrega V2 en tres días

Este informe organiza la implementación de Gestión Profesoral V2 según las tres postas del [plan de entrega](../../../PLAN_ENTREGA_V2_3_DIAS.md). Distingue el código presente de las verificaciones de cierre: que una funcionalidad esté implementada no implica que su smoke test o su integración en `main` hayan quedado demostrados.

## Resumen ejecutivo

La V2 incorpora once tablas relacionadas a los cinco catálogos V1. El repositorio contiene el backend de las tres postas, el script de base de datos, el frontend para las entidades y un tag `v2` que apunta a `rama/juan`. La compilación de la API se verificó sin errores ni advertencias.

El cierre funcional aún requiere evidencia adicional: el entorno consultado no permitió ejecutar la API contra SQL Server, no se encontró un proyecto de pruebas automatizadas y el tag observado no está integrado en `main`. También quedan discrepancias entre ciertos contratos y las rutas/capacidades implementadas, detalladas en el Día 3.

## Día 1 — José: especificación, docente y relaciones 1:N

### Trabajo realizado

- Se creó el Spec Kit V2 con propósito, decisiones técnicas, modelo relacional, contratos HTTP, quickstart, tareas y checklist.
- Se actualizó el mapa de versiones para identificar V1 como cerrada y V2 como la versión siguiente.
- Se incorporó `docente` como entidad raíz, con referencia opcional a `linea_investigacion`.
- Se implementaron las entidades dependientes directas `evaluacion_docente`, `reconocimiento` y `experiecia`.
- Se registraron las dependencias de servicio y repositorio en la configuración de la API.

### Entrega de la posta

La rama de José debía entregar la entidad raíz y sus tres tablas dependientes listas para que el trabajo académico del Día 2 pudiera enlazarse a un docente.

```mermaid
flowchart TD
    A["Formalizar el Spec Kit V2"] --> B["Actualizar el mapa de versiones"]
    B --> C["Implementar docente<br/>PK: cedula"]
    C --> D["Implementar evaluacion_docente"]
    C --> E["Implementar reconocimiento"]
    C --> F["Implementar experiecia"]
    D --> G["Registrar capas y dependencias"]
    E --> G
    F --> G
    G --> H["Entrega: núcleo docente<br/>y relaciones 1:N"]
```

## Día 2 — Cristian: estudios, relaciones 1:1 y manejo de FK

### Trabajo realizado

- Se implementó `estudios_realizados` con relación a `docente`.
- Se añadieron `apoyo_profesoral` y `beca`, cada una con `estudios` como PK/FK hacia el estudio correspondiente.
- Se incorporó `estudio_ac`, relación N:M entre estudios y áreas de conocimiento, con clave compuesta y el tipo `VARCHAR(10)` para `area_conocimiento`.
- Se configuró el manejo de excepciones SQL Server 547 para responder con HTTP 400 ante violaciones de clave foránea.
- Se registraron los servicios y repositorios de estas entidades.

### Entrega de la posta

La segunda posta agrega el submódulo académico y deja disponible la base de relaciones que consume la última etapa.

```mermaid
flowchart TD
    A["Recibir docente y catálogos V1"] --> B["Implementar estudios_realizados<br/>FK docente"]
    B --> C["Añadir apoyo_profesoral<br/>PK/FK estudios"]
    B --> D["Añadir beca<br/>PK/FK estudios"]
    B --> E["Añadir estudio_ac<br/>PK compuesta y FK área"]
    C --> F["Registrar servicios y repositorios"]
    D --> F
    E --> F
    F --> G["Mapear SqlException 547<br/>a HTTP 400"]
    G --> H["Entrega: 8 entidades V2<br/>antes de la posta final"]
```

## Día 3 — Juan: tablas puente, frontend, calidad y liberación

### Trabajo realizado

- Se implementaron las capas de `docente_departamento`, `intereses_futuros` y `red_docente`, con sus claves compuestas y referencias a los catálogos y docentes.
- Se registraron estas dependencias en la aplicación y se añadieron rutas de consulta/eliminación por claves compuestas.
- Se actualizó `wwwroot/index.html` para navegar por las entidades V1/V2 y gestionar las tablas nuevas con formularios y selectores alimentados desde la API.
- Se creó el tag `v2` en `rama/juan`. La compilación comprobada de `ApiGestionProfesoral.csproj` finalizó con 0 errores y 0 advertencias.

### Diagrama del día

```mermaid
flowchart TD
    A["Sincronizar con la posta anterior"] --> B["Implementar docente_departamento"]
    A --> C["Implementar intereses_futuros"]
    A --> D["Implementar red_docente"]
    B --> E["Registrar repositorios,<br/>servicios y controladores"]
    C --> E
    D --> E
    E --> F["Integrar entidades y selects<br/>en wwwroot/index.html"]
    F --> G["Compilar: verificado<br/>Regresión y smoke: pendientes de evidencia"]
    G --> H["Tag v2 creado en rama/juan<br/>Merge a main pendiente de confirmar"]
```

### Estado de verificación y pendientes

| Aspecto | Evidencia / estado |
|---|---|
| Compilación | Verificada: 0 errores y 0 advertencias en el proyecto API. |
| Smoke test contra SQL Server | No quedó verificado en el entorno inspeccionado: el API no respondió y Docker no estaba disponible. |
| Regresión de V1 | El quickstart documenta las cinco consultas GET, pero no se encontró evidencia de una ejecución completa del CRUD de regresión. |
| Rutas compuestas | El plan escribe `/api/docente-departamento/...`; el controlador y el resto de la API usan `/api/docente_departamento/...`. Elegir y documentar una sola ruta canónica. |
| Creación de estudios en el frontend | El campo `id` aparece como no editable, pero `estudios_realizados.id` no es autogenerado y el DTO de creación lo requiere. Debe permitirse introducirlo o cambiar formalmente el contrato y el esquema. |
| Edición de tablas puente | El frontend presenta eliminación para las relaciones compuestas, pero no un flujo de edición. Revisar también la diferencia entre las operaciones declaradas en contratos y las expuestas por cada controlador. |
| Carga de opciones padre | Los errores se registran en consola y producen una lista vacía; falta feedback visible que permita distinguir una falla de API de una tabla sin datos. |
| Merge y release | El tag `v2` observado apunta a `rama/juan`, no a un commit integrado en `main`. Confirmar el PR/merge y publicar o mover el tag únicamente después de verificar la integración. |
| Estado de la documentación | `2_spec.md`, `8_tasks.md` y `GUIA_V2.md` conservan criterios o tareas sin marcar, mientras el mapa de versiones indica V2 cerrada. Alinear los estados con la evidencia real. |

## Lectura recomendada para la revisión

1. Revisar primero el [modelo de datos V2](./v2_tablas_con_fk/5_data_model.md) y los [contratos HTTP](./v2_tablas_con_fk/6_contracts.md).
2. Seguir las dependencias del [plan de entrega](../../../PLAN_ENTREGA_V2_3_DIAS.md) y contrastarlas con el [registro de tareas](./v2_tablas_con_fk/8_tasks.md).
3. Ejecutar el [quickstart V2](./v2_tablas_con_fk/7_quickstart.md) con SQL Server disponible y registrar resultados de regresión y smoke test.
4. Resolver las discrepancias de rutas y formulario, actualizar el estado documental y confirmar la integración final del tag en `main`.
