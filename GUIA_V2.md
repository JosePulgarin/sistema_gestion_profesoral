# Guía y Hoja de Ruta — Versión 2: Módulo Gestión Profesoral

> Documento de referencia y planificación para la **Versión 2 (v2)** del módulo **Gestión Profesoral** en el marco del proyecto *Aplicación y Servicios Web (ITM)* bajo la metodología **Spec-Driven Development (SDD)**.

---

## 1. ¿Qué debe llevar el `spec_kit` de la v2?

De acuerdo con la metodología SDD ([0_METODOLOGIA.md](ProyectosDeAula/docs/0_METODOLOGIA.md) y [SDD_SPECKIT.md](docs/SDD_SPECKIT.md)), **no se programa una sola línea de código de la v2 sin antes tener su especificación cerrada**.

El `spec_kit` de la v2 vive en el repositorio de la API y debe organizarse de la siguiente manera:

```
docs/spec_kit/
├── 1_constitution.md                       ← PERMANENTE: no se reescribe (aplica a todo el curso)
└── versiones/
    ├── 0_mapa_versiones.md                 ← Se actualiza: v1 pasa a "Cerrada (tag v1)", v2 a "En curso"
    ├── v1_tablas_sin_fk/                   ← CONGELADA: no se toca (histórico con tag v1)
    └── v2_tablas_con_fk/                   ← LA NUEVA ESPECIFICACIÓN (el delta de la v2):
        ├── 2_spec.md
        ├── 3_plan.md
        ├── 4_research.md
        ├── 5_data_model.md
        ├── 6_contracts.md
        ├── 7_quickstart.md
        ├── 8_tasks.md
        ├── 9_checklist.md
        └── GUIA_IA2.md                     ← (Opcional/recomendado si construyen con IA)
```

### Contenido de cada documento en la v2:
1. **`2_spec.md`**:
   * **Propósito:** Especificar el CRUD de las 11 tablas con FK y la integración de listas desplegables.
   * **Alcance:** Incluye las 11 tablas relacionales. **NO incluye explícito:** autenticación JWT, login ni tablas de usuarios (`usuario`, `rol`, `rol_usuario`), que son territorio exclusivo de la v3.
   * **Criterios de aceptación:** Comportamientos medibles (ej.: intentar crear un estudio con un docente inexistente responde error; el frontend no permite escribir el ID a mano sino que despliega las opciones reales).
2. **`3_plan.md`**:
   * Inventario de archivos que se crean (11 controladores, 11 servicios, 11 repositorios, peticiones y modelos).
   * Inventario de archivos que crecen (el contenedor de Inyección de Dependencias `Program.cs` registrando los nuevos servicios/repositorios).
   * Diseño de cómo manejar endpoints con llaves compuestas (`docente_departamento`, `red_docente`, etc.).
3. **`4_research.md`**:
   * Decisiones técnicas (ADRs): cómo se traducen los errores de violación de FK del motor (¿422 o 400/409?), cómo se exponen los datos para alimentar los select del front sin sobrecargar la red (combos ligeros).
4. **`5_data_model.md`**:
   * Definición exacta de las 11 tablas con FK, sus columnas, tipos, restricciones `FOREIGN KEY` y relaciones de cardinalidad (1:1, 1:N, N:M).
5. **`6_contracts.md`**:
   * Contratos HTTP precisos para cada una de las 11 tablas (rutas específicas como `/api/docente`, `/api/estudios-realizados`, etc.).
6. **`7_quickstart.md`**:
   * Smoke test con comandos `curl` para probar las 11 tablas nuevas **MÁS la suite de regresión de la v1** (las 5 tablas iniciales deben seguir funcionando).
7. **`8_tasks.md`**:
   * Fases de construcción ordenadas por dependencias: primero `docente` (la entidad central de la que dependen casi todas), luego sus tablas hijas directas (1:N), luego las tablas 1:1, luego las tablas puente (N:M), y finalmente el front.
8. **`9_checklist.md`**:
   * Revisión humana previa a codificar para asegurar que no hay ambigüedades.

---

## 2. ¿Qué debe llevar la v2 a nivel del aplicativo?

El módulo [modulo_gestion_profesoral.md](ProyectosDeAula/docs/modulo_gestion_profesoral.md) tiene un total de **19 tablas**. En la v1 se construyeron las 5 tablas sin FK. En la **v2 se construyen las 11 tablas con FK**:

### Las 11 tablas que se incorporan en la v2:
1. **`docente`** *(Tabla corazón del módulo)*:
   * Clave primaria: `cedula`.
   * Clave foránea: `linea_investigacion_principal` → apunta a `linea_investigacion(id)`.
2. **`estudios_realizados`**:
   * FK: `docente` → apunta a `docente(cedula)`.
3. **`evaluacion_docente`**:
   * FK: `docente` → apunta a `docente(cedula)`.
4. **`reconocimiento`**:
   * FK: `docente` → apunta a `docente(cedula)`.
5. **`experiecia`** *(con la errata histórica del script)*:
   * FK: `docente` → apunta a `docente(cedula)`.
6. **`apoyo_profesoral`** *(Relación 1:1)*:
   * PK/FK: `estudios` → apunta a `estudios_realizados(id)`.
7. **`beca`** *(Relación 1:1)*:
   * PK/FK: `estudios` → apunta a `estudios_realizados(id)`.
8. **`docente_departamento`** *(Puente N:M entre docentes y programas)*:
   * PK compuesta: `(docente, departamento)`.
   * FKs: `docente(cedula)` y `programa(id)`.
9. **`intereses_futuros`** *(Puente N:M docente ↔ palabras clave)*:
   * PK compuesta: `(docente, termino_clave)`.
   * FKs: `docente(cedula)` y `termino_clave(termino)`.
10. **`red_docente`** *(Puente N:M red ↔ docente)*:
    * PK compuesta: `(red, docente)`.
    * FKs: `red(idr)` y `docente(cedula)`.
11. **`estudio_ac`** *(Puente N:M estudio ↔ área de conocimiento)*:
    * PK compuesta: `(estudio, area_conocimiento)`.
    * FKs: `estudios_realizados(id)` y `area_conocimiento(id)`.

Al terminar la v2, el sistema tiene en producción **16 tablas operando de punta a punta** (5 de v1 + 11 de v2).

---

## 3. ¿Qué cambia con respecto a la v1?

| Aspecto | En la v1 (Tablas sin FK) | En la v2 (Tablas con FK) |
|---|---|---|
| **Complejidad de datos** | Tablas planas e independientes (`programa`, `area_conocimiento`, etc.). | Relaciones jerárquicas, tablas dependientes (1:N, 1:1) y tablas puente (N:M). |
| **Claves primarias** | Todas eran PK simples de un solo campo (`id` o `codigo`). | Aparecen **PK compuestas** en las tablas intermedias (ej. `docente, departamento`). |
| **Integridad referencial** | No había riesgo de huérfanos por FK. | La API y la BD validan existencia previa de la clave padre antes de insertar/editar. |
| **Formularios en Frontend** | Inputs estándar de texto o número. | **Listas desplegables (`<select>`) obligatorias** cargadas asíncronamente desde la API. |
| **Orden de inserción** | Se podía probar e insertar en cualquier orden. | Existe un **orden estricto**: no puedes crear un estudio sin crear primero el docente; ni vincular un docente a una red sin tener ambos creados. |
| **Volumen del sistema** | 5 módulos/pantallas. | **16 módulos/pantallas** en total. |
| **Verificación** | Solo se validaba lo recién creado. | **Regresión obligatoria:** al probar la v2, los 5 CRUD de la v1 deben seguir funcionando al 100%. |

---

## 4. Lista de Objetivos de la v2

### Objetivo General
Implementar la versión 2 del módulo de **Gestión Profesoral**, incorporando el modelo relacional completo de las 11 tablas con claves foráneas en la API REST y en el Frontend, asegurando la integridad referencial de los datos, la experiencia de usuario mediante selectores dinámicos y la no regresión de las 5 tablas de la v1.

---

### Objetivos Específicos

#### 1. Especificación y Metodología (Spec Kit v2)
* [ ] Redactar el spec kit completo de la versión en `docs/spec_kit/versiones/v2_tablas_con_fk/` (documentos del 2 al 8) antes de programar.
* [ ] Actualizar `0_mapa_versiones.md` reflejando el cierre de la v1 y el estado en curso de la v2.
* [ ] Aprobar la compuerta 3 validando todos los criterios en `9_checklist.md`.
* [ ] Mantener la exclusión deliberada de seguridad y usuarios (YAGNI: cero JWT en v2).

#### 2. Backend (API REST)
* [ ] Construir los modelos, peticiones de validación, interfaces, servicios y repositorios específicos para las 11 tablas con FK.
* [ ] Implementar los controladores REST específicos para cada una de las 11 entidades (rutas tipo `/api/docente`, `/api/estudios-realizados`, etc.; nada de rutas genéricas).
* [ ] Soportar rutas y operaciones para entidades con claves compuestas (p. ej. `DELETE /api/docente-departamento/{docente}/{departamento}`).
* [ ] Gestionar las excepciones de clave foránea de la base de datos traduciéndolas a respuestas HTTP claras (400/422).
* [ ] Mantener el borrado lógico en las entidades que corresponda, filtrando registros inactivos en las consultas.

#### 3. Frontend (Interfaz de Usuario)
* [ ] Desarrollar las interfaces de usuario (CRUD) para las 11 tablas nuevas, consumiendo exclusivamente la API REST (sin conexión a BD).
* [ ] Implementar listas desplegables (`<select>`) en los formularios que consuman los endpoints `GET` de las tablas padre (ej. seleccionar docente por nombre en lugar de escribir su cédula manual; seleccionar línea de investigación, etc.).
* [ ] Manejar la carga asíncrona y los estados de carga o error en los selectores foráneos.

#### 4. Calidad, Regresión y Git
* [ ] Ejecutar exitosamente la **suite de regresión de la v1** (demostrar que las 5 tablas originales siguen respondiendo y operando sin fallos).
* [ ] Correr el smoke test de la v2 verificando el ciclo completo en las 11 tablas.
* [ ] Trabajar en ramas individuales por integrante con Pull Requests revisados exclusivamente por el encargado de `main`.
* [ ] Garantizar que no existan secretos ni credenciales en el código (uso estricto de variables de entorno y `.env.example`).
* [ ] Cerrar formalmente la entrega con el **tag `v2` en `main`**.
