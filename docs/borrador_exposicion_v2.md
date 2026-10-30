# Borrador y Guion de Exposición — Versión 2: Gestión Profesoral
> **Objetivo del documento:** Servir como guía de apoyo verbal para exponer el proyecto ante el docente y compañeros de forma clara, amena y sin tecnicismos innecesarios, demostrando el dominio de la metodología **Spec-Driven Development (SDD)** y el funcionamiento del aplicativo.

---

## Introducción para abrir la exposición (El "Pitch")

> *"Buenas tardes profesor y compañeros. Hoy les vamos a presentar la **Versión 2** del módulo de **Gestión Profesoral**.*
> *En la V1 construimos 5 tablas planas y sueltas. Para esta V2, el reto era conectar todo el modelo relacional: agregamos **11 tablas nuevas con claves foráneas**, totalizando **16 tablas operando de punta a punta**.*
> *Pero lo más bacano de este proyecto no es solo el código, sino **cómo lo hicimos**: trabajamos con la metodología **Spec-Driven Development (SDD)**. La regla de oro fue: **ninguno de nosotros escribió una sola línea de código en C# o SQL hasta que toda la especificación estuviera completamente escrita, debatida y cerrada**. Así nos evitamos reprocesos, peleas en Git y errores de diseño."*

---

# PARTE 1: El Spec Kit Explicado Archivo por Archivo
*(Para proyectar la carpeta `docs/spec_kit/` e ir explicando qué hace cada documento con palabras sencillas)*

```
docs/spec_kit/
├── 1_constitucion.md                       ← Las reglas sagradas de todo el semestre
└── versiones/
    ├── 0_mapa_versiones.md                 ← La línea de tiempo del proyecto
    └── v2_tablas_con_fk/                   ← Toda la planeación de esta entrega
        ├── 2_spec.md                       ← Qué vamos a hacer (y qué dejamos por fuera)
        ├── 3_plan.md                       ← El plano de construcción de los archivos
        ├── 4_research.md                   ← Decisiones y soluciones a problemas técnicos
        ├── 5_data_model.md                 ← El modelo relacional y las restricciones
        ├── 6_contracts.md                  ← El acuerdo de palabra de los endpoints
        ├── 7_quickstart.md                 ← La guía rápida de verificación
        ├── 8_tasks.md                      ← La carrera de relevos y división de tareas
        ├── 9_checklist.md                  ← El semáforo de revisión previa
        └── GUIA_IA2.md                     ← Las instrucciones para los asistentes de IA
```

---

### 1. `1_constitucion.md` — *Las reglas de juego innegociables*
* **¿Qué le decimos al profe?:**
  *"Este archivo es la ley máxima de todo el semestre y no cambia entre versiones. Define que trabajamos con **ADO.NET puro** (sin Entity Framework ni trampas de ORM), con **borrado lógico estricto** (nunca hacemos `DELETE` físico en la base de datos, siempre marcamos `activo = 0`), arquitectura por capas limpia (Controlador → Servicio → Repositorio), y cero credenciales quemadas en el código."*

### 2. `0_mapa_versiones.md` — *El mapa de ruta o línea de tiempo*
* **¿Qué le decimos al profe?:**
  *"Es como el itinerario del viaje. Aquí se ve en qué punto estamos: la V1 quedó formalmente cerrada con su tag `v1`; la V2 es la que estamos entregando hoy con sus 11 tablas con FK y tag `v2`; y deja claro qué vendrá después: la V3 para seguridad y tokens JWT, y la V4 para el segundo motor de base de datos."*

### 3. `2_spec.md` — *El qué vamos a construir (y qué dejamos por fuera)*
* **¿Qué le decimos al profe?:**
  *"Este documento aterriza el alcance de la V2. Dice con exactitud cuáles son las 11 tablas que debíamos crear (docente, estudios, becas, puentes, etc.) y define los criterios de éxito: endpoints independientes, selectores en el front y control de claves foráneas.*
  *Pero además aplica el principio **YAGNI** (*No lo vas a necesitar todavía*): dejamos explícitamente por fuera login, contraseñas y tablas de usuarios, porque adelantarse rompe la metodología."*

### 4. `3_plan.md` — *El plano de la casa (Arquitectura técnica)*
* **¿Qué le decimos al profe?:**
  *"Aquí calculamos el inventario antes de picar piedra. Definimos qué archivos se tenían que crear: 11 controladores, 11 servicios, 11 repositorios, los modelos de dominio y los DTOs de petición. También diseñamos cómo íbamos a resolver un reto nuevo: las tablas intermedias que no tienen un solo ID, sino **claves compuestas** (como vincular docente y programa al mismo tiempo)."*

### 5. `4_research.md` — *La libreta de decisiones técnicas (ADRs)*
* **¿Qué le decimos al profe?:**
  *"En todo desarrollo surgen dudas y problemas. En vez de improvisar, en este archivo documentamos las decisiones:*
  *1) **Manejo de errores FK:** Si alguien intenta registrar un estudio para un docente que no existe, SQL Server revienta con el error 547. Decidimos atrapar esa excepción en un middleware y transformarla en un amigable **HTTP 400 Bad Request** con mensaje claro.*
  *2) **Selectores dinámicos:** Decidimos que en el Frontend nadie digite cédulas o IDs a mano; todo se alimenta con consultas asíncronas (`fetch`) a las tablas padre.*
  *3) **Erratas históricas:** Decidimos respetar nombres del script del docente como `experiecia` (sin 'n') y `nacionalidaad` (con doble 'a') para no romper la compatibilidad."*

### 6. `5_data_model.md` — *El árbol genealógico de la base de datos*
* **¿Qué le decimos al profe?:**
  *"Aquí está la estructura exacta de las 11 tablas nuevas y sus 3 tipos de relaciones:*
  *- **1:N:** De un docente se desprenden varios estudios, reconocimientos, evaluaciones y experiencias.*
  *- **1:1:** Cada estudio realizado puede tener a lo sumo un apoyo profesoral y una beca (donde el ID del estudio es clave primaria y foránea al mismo tiempo).*
  *- **N:M (Tablas puente):** Docente con programas, docente con términos clave, docente con redes y estudios con áreas de conocimiento, todas con claves primarias compuestas y `activo BIT DEFAULT 1`."*

### 7. `6_contracts.md` — *El menú del restaurante (Contratos de la API)*
* **¿Qué le decimos al profe?:**
  *"Es el acuerdo formal entre backend y frontend. Define exactamente qué URL tiene cada recurso (`/api/docente`, `/api/estudios_realizados`, etc.), qué JSON recibe en el cuerpo en `snake_case`, qué códigos de estado responde (200 para lecturas, 201 para creaciones, 204 para borrado lógico, 404 si no existe y 422 si los datos vienen incompletos) y cómo se consultan o eliminan las claves compuestas pasando dos IDs por la URL."*

### 8. `7_quickstart.md` — *El manual del probador (Smoke Test)*
* **¿Qué le decimos al profe?:**
  *"Para probar una base de datos relacional no se puede insertar a lo loco: si intentas crear un estudio sin crear antes el docente, el sistema te rebota. En este documento escribimos el paso a paso exacto con comandos `curl` ordenados por dependencias jerárquicas: primero la regresión de la V1, luego crear el docente, luego sus dependientes, luego el estudio y al final los puentes."*

### 9. `8_tasks.md` — *La carrera de relevos (Plan de trabajo en posta)*
* **¿Qué le decimos al profe?:**
  *"Para trabajar en equipo sin pisarnos el trabajo ni matarnos con conflictos en Git, nos repartimos en un flujo secuencial en posta de 3 días:*
  *- **Día 1 (José):** Cimientos del Spec Kit, entidad raíz `docente` y sus 3 tablas 1:N directas.*
  *- **Día 2 (Cristian):** Submódulo académico (`estudios_realizados`), relaciones 1:1 (`apoyo` y `beca`) y el middleware de captura de errores FK.*
  *- **Día 3 (Juan):** Tablas puente N:M con claves compuestas, el Frontend completo con selectores dinámicos y la integración final.*
  *Cada uno entregó su rama compilando con 0 errores para que el siguiente pudiera construir encima."*

### 10. `9_checklist.md` — *La compuerta humana previa (Gate 3)*
* **¿Qué le decimos al profe?:**
  *"Es la lista de chequeo de calidad que revisamos entre todos antes de tirar código. Validamos que las 11 entidades estuvieran claras, que no hubiera dependencias circulares, que el borrado lógico estuviera presente en todo el diseño y que no hubiese secretos en el repositorio."*

### 11. `GUIA_IA2.md` — *El manual para copilotos de IA*
* **¿Qué le decimos al profe?:**
  *"Si utilizamos herramientas de Inteligencia Artificial para acelerar tareas repetitivas, este archivo sirvió como manual de instrucciones para el modelo: le prohibía inventar tablas, le exigía usar siempre ADO.NET con `SqlCommand` parametrizado, mantener los nombres en español y respetar estrictamente los contratos del Spec Kit."*

---

# PARTE 2: Demostración Práctica en Vivo (Paso a Paso)
*(Sigue este orden en vivo frente al docente para mostrar la versión final funcionando al 100%)*

### Paso 1: Iniciar la API REST
Abre una terminal en la raíz del proyecto y arranca el backend:
```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj --launch-profile http
```
> La API quedará escuchando en `http://localhost:5156`.

---

### Paso 2: Mostrar el Diagnóstico y Swagger
1. Abre en el navegador **`http://localhost:5156/api`**:
   * Muestra que responde en JSON limpio con **`version: "v2"`** y el enlace a los contratos de la V2.
2. Abre **`http://localhost:5156/swagger`**:
   * Muestra los **16 controladores REST específicos** (sin endpoints comodín).

---

### Paso 3: La Demostración Maestra en el Frontend Web (`http://localhost:5156/`)
Abre **`http://localhost:5156/`** en el navegador y haz el recorrido en vivo:

#### 1. Demostrar la No-Regresión de la V1
* En la barra lateral, haz clic en **"Área de conocimiento"**: muestra que están cargados los **218 registros** de la semilla oficial.
* Haz clic en **"Programa"**: muestra los **191 programas** académicos cargados.

#### 2. Demostrar la Entidad Raíz (`Docente`)
* Haz clic en **"Docente (Núcleo)"**.
* Muestra la tabla de docentes y crea uno en vivo o muestra el existente:
  * Llena: Cédula `71223344`, Nombre `Laura Patricia Morales`, Cargo `Docente Asociada`.
  * Muestra el desplegable de **Línea Inv. Principal (FK)** cargando las opciones reales.
  * Presiona **Guardar**. Se muestra el mensaje verde de éxito.

#### 3. Demostrar las Tablas Hijas 1:N con Selectores Dinámicos
* Haz clic en **"Evaluación Docente"** o **"Reconocimiento"**:
  * Destaca el campo **"Docente (FK)"**: enseña que **no se escribe la cédula a mano**, sino que el `<select>` muestra amigablemente: `71223344 - Laura Patricia Morales`.
  * Calificación: `4.9`, Semestre: `2026-1`.
  * Presiona **Guardar**.

#### 4. Demostrar la Creación de `Estudios Realizados` (El bug que resolvimos)
* Haz clic en **"Estudios Realizados"**:
  * Muestra que el campo **ID (PK)** es editable (ej. `501`).
  * Selecciona el Docente desde el desplegable.
  * Título: `Maestría en TI`, Universidad: `ITM`, Fecha: `2020-11-20`, Tipo: `Maestría`.
  * Presiona **Guardar**. Se registra correctamente sin errores.

#### 5. Demostrar las Relaciones 1:1 (`Apoyo Profesoral` y `Beca`)
* Haz clic en **"Apoyo Profesoral (1:1)"**:
  * En el selector de **Estudio Asociado**, resalta cómo aparece automáticamente el estudio recién creado: `#501 - Maestría en TI (ITM)`.
  * Apoyo: `Sí`, Institución: `ITM`, Tipo: `Comisión de Estudios`.
  * Presiona **Guardar**.
  * *(Opcional - Prueba de unicidad):* Intenta guardar otro apoyo para el estudio 501; el sistema te rebotará explicando que ya tiene un apoyo asignado.

#### 6. Demostrar las Tablas Puente N:M con Claves Compuestas
* Haz clic en **"Docente ↔ Programa"**:
  * Selecciona en el primer desplegable al **Docente** y en el segundo desplegable el **Programa** (de entre los 191 disponibles).
  * Dedicación: `Tiempo Completo`, Modalidad: `Presencial`, Fecha: `2021-02-01`.
  * Presiona **Guardar**.
  * En la tabla se muestra con el badge de relación **`N:M`**.

#### 7. Demostrar el Borrado Lógico Estricto
* En cualquier tabla (ej. *Reconocimiento* o *Evaluación Docente*), presiona el botón rojo **"Eliminar"**.
* Acepta la alerta. Explica al profesor:
  > *"El registro desaparece de la vista porque las consultas filtran registros inactivos, pero en SQL Server no se borró la fila, sino que se ejecutó `UPDATE ... SET activo = 0` garantizando auditoría y trazabilidad histórica."*
