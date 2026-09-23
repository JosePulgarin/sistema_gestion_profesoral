# Modelo de Datos v1 (Tablas sin Claves Foráneas)

El script `ProyectosDeAula/db_scripts/sqlserver/gestion_profesoral.ss.sql` crea las tablas. La semilla oficial está en `ProyectosDeAula/Mapa_conocimiento/04_Modelo_y_Base_de_datos/Base de Datos v6.xlsx`.

Excepciones al script, ya aplicadas en la base:

* `activo BIT NOT NULL DEFAULT 1` en las 5 tablas. El script no la trae. La exige la constitución.
* `area_conocimiento.id` es `VARCHAR(10)`, no `INT`. El Excel usa códigos como `1A01`.
* `area_conocimiento.disciplina` es `VARCHAR(200)`. 19 textos del Excel superan 60.
* `programa.nombre` es `VARCHAR(150)`. 25 nombres del Excel superan 60.
* `estudio_ac.area_conocimiento` pasó a `VARCHAR(10)` para poder seguir apuntando a `area_conocimiento.id`. Esa tabla no es alcance de la v1.

`activo = 1` es visible. `activo = 0` es inactivo: el `GET` de lista no lo devuelve y el `GET` por clave responde 404.

## 1. Tabla: `area_conocimiento`

Catálogo jerárquico. La clave no es identity: el cliente envía `id`.

* `id` (VARCHAR(10), Primary Key, NOT NULL, no identity). Código oficial, por ejemplo `1A01`.
* `gran_area` (VARCHAR(60), NOT NULL)
* `area` (VARCHAR(60), NOT NULL)
* `disciplina` (VARCHAR(200), NOT NULL)
* `activo` (BIT, NOT NULL, DEFAULT 1) — columna agregada

## 2. Tabla: `termino_clave`

La clave es el texto `termino`, no un `id` numérico.

* `termino` (VARCHAR(30), Primary Key, NOT NULL)
* `termino_ingles` (VARCHAR(30), NULL)
* `activo` (BIT, NOT NULL, DEFAULT 1) — columna agregada

## 3. Tabla: `linea_investigacion`

Única tabla de la v1 cuyo `id` es identity. El POST no envía `id`.

* `id` (INT, Primary Key, IDENTITY(1,1), NOT NULL)
* `nombre` (VARCHAR(45), NOT NULL)
* `descripcion` (VARCHAR(256), NOT NULL)
* `activo` (BIT, NOT NULL, DEFAULT 1) — columna agregada

## 4. Tabla: `programa`

`id` no es identity: el cliente lo envía. `facultad` es `INT`, no texto. `fecha_cierre` es la única columna de negocio que admite NULL.

* `id` (INT, Primary Key, NOT NULL, no identity)
* `nombre` (VARCHAR(150), NOT NULL)
* `tipo` (VARCHAR(45), NOT NULL)
* `nivel` (VARCHAR(45), NOT NULL). El Excel no lo trae: la semilla guarda `''`.
* `fecha_creacion` (VARCHAR(45), NOT NULL). Semilla: `''`.
* `fecha_cierre` (VARCHAR(45), NULL). Semilla: `NULL`.
* `numero_cohortes` (VARCHAR(45), NOT NULL). Semilla: `''`.
* `cant_graduados` (VARCHAR(45), NOT NULL). Semilla: `''`.
* `fecha_actualizacion` (VARCHAR(45), NOT NULL). Semilla: `''`.
* `ciudad` (VARCHAR(45), NOT NULL). Semilla: `''`.
* `facultad` (INT, NOT NULL)
* `activo` (BIT, NOT NULL, DEFAULT 1) — columna agregada

## 5. Tabla: `red`

La clave se llama `idr`, no `id`, y no es identity: el cliente la envía.

* `idr` (INT, Primary Key, NOT NULL, no identity)
* `nombre` (VARCHAR(45), NOT NULL)
* `url` (VARCHAR(45), NOT NULL)
* `pais` (VARCHAR(45), NOT NULL)
* `activo` (BIT, NOT NULL, DEFAULT 1) — columna agregada
