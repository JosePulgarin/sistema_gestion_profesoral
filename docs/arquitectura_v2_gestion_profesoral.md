# Arquitectura de Gestión Profesoral: de V1 a V2

Este documento resume la base entregada en la V1 y explica cómo la V2 amplía el sistema con relaciones, claves foráneas y formularios con selectores. Los diagramas Mermaid muestran el modelo relacional, las capas de la API y el recorrido de una solicitud.

## 1. Punto de partida: V1

La V1 construyó los catálogos independientes que sirven como base del módulo:

| Tabla | Propósito |
|---|---|
| `area_conocimiento` | Catálogo de áreas y disciplinas de conocimiento. |
| `termino_clave` | Términos usados para clasificar intereses de investigación. |
| `linea_investigacion` | Líneas de investigación institucionales. |
| `programa` | Programas académicos. |
| `red` | Redes académicas. |

Cada catálogo se expone mediante endpoints REST propios y se administra desde una API ASP.NET Core conectada a SQL Server. La solución separa controladores, servicios y repositorios; las eliminaciones son lógicas (`activo = 0`) y las consultas normales excluyen registros inactivos. La V1 estableció así los catálogos que la V2 reutiliza como entidades padre.

Para más detalle, consulte la [especificación V1](./v1_gestion_profesoral/2_spec.md), el [modelo de datos V1](./v1_gestion_profesoral/5_data_model.md) y el [plan de entrega V2](../../../PLAN_ENTREGA_V2_3_DIAS.md).

## 2. Qué incorpora la V2

La V2 añade once tablas relacionales a los cinco catálogos de la V1. El resultado previsto es un módulo de dieciséis tablas:

- **Núcleo docente:** `docente`, con una relación opcional a `linea_investigacion`.
- **Relaciones 1:N:** `estudios_realizados`, `evaluacion_docente`, `reconocimiento` y `experiecia` pertenecen a un docente.
- **Relaciones 1:1:** `apoyo_profesoral` y `beca` extienden un estudio mediante la clave `estudios`, que también es su PK.
- **Relaciones N:M:** `docente_departamento`, `intereses_futuros`, `red_docente` y `estudio_ac` enlazan entidades usando claves primarias compuestas.

Los nombres históricos `experiecia` y `nacionalidaad` se conservan para respetar el esquema. En `estudio_ac`, `area_conocimiento` usa `VARCHAR(10)` para coincidir con la clave del catálogo de la V1.

### Modelo relacional

```mermaid
erDiagram
    linea_investigacion ||--o{ docente : "linea_investigacion_principal"
    docente ||--o{ estudios_realizados : docente
    docente ||--o{ evaluacion_docente : docente
    docente ||--o{ reconocimiento : docente
    docente ||--o{ experiecia : docente
    docente ||--o{ docente_departamento : docente
    programa ||--o{ docente_departamento : departamento
    docente ||--o{ intereses_futuros : docente
    termino_clave ||--o{ intereses_futuros : termino_clave
    red ||--o{ red_docente : red
    docente ||--o{ red_docente : docente
    estudios_realizados ||--o| apoyo_profesoral : estudios
    estudios_realizados ||--o| beca : estudios
    estudios_realizados ||--o{ estudio_ac : estudio
    area_conocimiento ||--o{ estudio_ac : area_conocimiento
```

## 3. Arquitectura de la aplicación

El navegador usa `wwwroot/index.html` y `fetch` para consumir la API. Los controladores traducen HTTP, los servicios coordinan validaciones y reglas de negocio, y los repositorios ejecutan consultas parametrizadas contra SQL Server. La cadena de conexión se obtiene de `DB_CONNECTION_STRING`.

```mermaid
flowchart LR
    U["Persona usuaria"] --> UI["Frontend<br/>wwwroot/index.html"]
    UI -->|"fetch · JSON · HTTP"| API["Controladores ASP.NET Core<br/>/api/{entidad}"]
    API --> S["Servicios<br/>validación y reglas"]
    S --> R["Repositorios<br/>ADO.NET parametrizado"]
    R --> DB[("SQL Server<br/>16 tablas en V2")]
    ENV["DB_CONNECTION_STRING<br/>variable de entorno"] -. configuración .-> R
    API --> ERR["Manejo de errores<br/>404 · 400 FK · 422"]
    ERR -->|"respuesta HTTP"| UI
```

### Ejemplo: crear un estudio

El formulario obtiene docentes activos desde `GET /api/docente` y muestra opciones legibles. Al guardar, envía el identificador elegido a `POST /api/estudios_realizados`. SQL Server aplica la clave foránea; si no existe el docente padre, el manejador de excepciones traduce el error 547 a una respuesta HTTP 400.

```mermaid
sequenceDiagram
    actor Persona
    participant UI as Frontend
    participant API as Controlador API
    participant Servicio
    participant Repo as Repositorio
    participant DB as SQL Server

    UI->>API: GET /api/docente
    API->>Servicio: Obtener docentes activos
    Servicio->>Repo: Consultar docentes
    Repo->>DB: SELECT ... WHERE activo = 1
    DB-->>Repo: Filas activas
    Repo-->>Servicio: Lista de docentes
    Servicio-->>API: Resultado
    API-->>UI: 200 OK · docentes para el select
    Persona->>UI: Elige docente y completa el estudio
    UI->>API: POST /api/estudios_realizados (JSON)
    API->>Servicio: Validar y crear
    Servicio->>Repo: Insert parametrizado
    Repo->>DB: INSERT con FK docente
    alt FK válida
        DB-->>Repo: Inserción confirmada
        Repo-->>Servicio: Recurso creado
        Servicio-->>API: Resultado
        API-->>UI: 201 Created
    else FK inexistente
        DB-->>Repo: SqlException 547
        Repo-->>Servicio: Excepción propagada
        Servicio-->>API: Excepción propagada
        API-->>UI: 400 Bad Request descriptivo
    end
```

## 4. Flujo de implementación de la V2

El trabajo se organizó como una posta: cada día entrega una base compilable al siguiente. El orden respeta las dependencias entre tablas, desde catálogos y docente hasta relaciones puente y frontend.

```mermaid
flowchart LR
    subgraph D1["Día 1 · José"]
        A["Spec Kit y mapa V2"] --> B["docente"]
        B --> C["evaluacion_docente<br/>reconocimiento<br/>experiecia"]
    end
    subgraph D2["Día 2 · Cristian"]
        D["estudios_realizados"] --> E["apoyo_profesoral<br/>y beca · 1:1"]
        E --> F["estudio_ac · N:M"]
        F --> G["Traducción del error FK 547"]
    end
    subgraph D3["Día 3 · Juan"]
        H["docente_departamento<br/>intereses_futuros<br/>red_docente"] --> I["Frontend con selects"]
        I --> J["Regresión V1<br/>y smoke test V2"]
        J --> K["Integración y tag v2"]
    end
    C -->|"rama-jose"| D
    G -->|"rama-cristian"| H
```

## 5. Reglas y límites de la versión

| Regla | Aplicación |
|---|---|
| Integridad referencial | SQL Server protege las relaciones mediante claves foráneas; la API traduce la violación 547 a un error comprensible. |
| Claves compuestas | Las tablas puente identifican cada relación mediante sus dos claves padre. |
| Borrado lógico | Las entidades emplean `activo`; eliminar marca el registro inactivo en vez de borrarlo físicamente. |
| Selectores | Los campos FK se eligen desde opciones cargadas por la API, no escribiendo identificadores arbitrarios. |
| Fuera de alcance | Usuarios, roles, login y JWT pertenecen a una versión futura. |

El diagrama describe el diseño y el flujo previsto; la ejecución completa de los smoke tests debe comprobarse en un entorno con SQL Server disponible. Para la especificación y los contratos detallados, consulte el [Spec Kit V2](./v2_tablas_con_fk/2_spec.md).
