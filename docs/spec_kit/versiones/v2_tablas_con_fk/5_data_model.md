# Modelo de Datos Versión 2 (v2): Tablas con Claves Foráneas

> **Módulo:** Gestión Profesoral  
> **Motor:** SQL Server 2022  
> **Regla transversal:** Toda tabla incluye `activo BIT NOT NULL DEFAULT 1` para soporte de borrado lógico.

---

## 1. Diagrama de Relaciones y Cardinalidad

```mermaid
erDiagram
    linea_investigacion ||--o{ docente : "linea_investigacion_principal"
    docente ||--o{ estudios_realizados : "docente"
    docente ||--o{ evaluacion_docente : "docente"
    docente ||--o{ reconocimiento : "docente"
    docente ||--o{ experiecia : "docente"
    docente ||--o{ docente_departamento : "docente"
    programa ||--o{ docente_departamento : "departamento"
    docente ||--o{ intereses_futuros : "docente"
    termino_clave ||--o{ intereses_futuros : "termino_clave"
    docente ||--o{ red_docente : "docente"
    red ||--o{ red_docente : "red"
    estudios_realizados ||--o| apoyo_profesoral : "estudios"
    estudios_realizados ||--o| beca : "estudios"
    estudios_realizados ||--o{ estudio_ac : "estudio"
    area_conocimiento ||--o{ estudio_ac : "area_conocimiento"
```

---

## 2. Definición Detallada de Entidades

### 2.1 `docente` (Entidad Raíz del Módulo)
* `cedula`: `INT`, Primary Key, NOT NULL (suministrado por el cliente).
* `nombres`: `VARCHAR(60)`, NOT NULL.
* `apellidos`: `VARCHAR(60)`, NOT NULL.
* `genero`: `VARCHAR(12)`, NOT NULL.
* `cargo`: `VARCHAR(30)`, NOT NULL.
* `fecha_nacimiento`: `DATE`, NOT NULL.
* `correo`: `VARCHAR(70)`, NOT NULL.
* `telefono`: `VARCHAR(20)`, NOT NULL.
* `url_cvlac`: `VARCHAR(128)`, NOT NULL.
* `fecha_actualizacion`: `DATE`, NOT NULL.
* `escalafon`: `VARCHAR(45)`, NOT NULL.
* `perfil`: `VARCHAR(MAX)`, NOT NULL.
* `cat_minciencia`: `VARCHAR(45)`, NULL.
* `conv_minciencia`: `VARCHAR(45)`, NOT NULL.
* `nacionalidaad`: `VARCHAR(45)`, NOT NULL (conserva errata con doble 'a').
* `linea_investigacion_principal`: `INT`, NULL, Foreign Key → `linea_investigacion(id)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.2 `estudios_realizados` (1:N con Docente)
* `id`: `INT`, Primary Key, NOT NULL (suministrado por el cliente).
* `titulo`: `VARCHAR(45)`, NOT NULL.
* `universidad`: `VARCHAR(50)`, NOT NULL.
* `fecha`: `DATE`, NOT NULL.
* `tipo`: `VARCHAR(45)`, NOT NULL (ej. Pregrado, Especialización, Maestría, Doctorado).
* `ciudad`: `VARCHAR(45)`, NOT NULL.
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `ins_acreditada`: `TINYINT`, NOT NULL (1 = sí, 0 = no).
* `metodologia`: `VARCHAR(45)`, NOT NULL (Presencial, Virtual, Híbrida).
* `perfil_egresado`: `VARCHAR(MAX)`, NOT NULL.
* `pais`: `VARCHAR(45)`, NOT NULL.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.3 `evaluacion_docente` (1:N con Docente)
* `id`: `INT`, Primary Key, IDENTITY(1,1), NOT NULL.
* `calificacion`: `REAL`, NOT NULL (mapeado a `float` en C#).
* `semestre`: `VARCHAR(45)`, NOT NULL (ej. '2025-1').
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.4 `reconocimiento` (1:N con Docente)
* `id`: `INT`, Primary Key, IDENTITY(1,1), NOT NULL.
* `tipo`: `VARCHAR(45)`, NOT NULL.
* `fecha`: `DATE`, NOT NULL.
* `institucion`: `VARCHAR(45)`, NOT NULL.
* `nombre`: `VARCHAR(45)`, NOT NULL.
* `ambito`: `VARCHAR(45)`, NOT NULL (Institucional, Nacional, Internacional).
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.5 `experiecia` (1:N con Docente)
* `id`: `INT`, Primary Key, IDENTITY(1,1), NOT NULL.
* `nombre_cargo`: `VARCHAR(45)`, NOT NULL.
* `institucion`: `VARCHAR(45)`, NOT NULL.
* `tipo`: `VARCHAR(45)`, NOT NULL (Docente, Administrativo, Investigador).
* `fecha_inicio`: `DATE`, NOT NULL.
* `fecha_fin`: `DATE`, NULL (permite cargo actual).
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.6 `apoyo_profesoral` (1:1 con Estudios Realizados)
* `estudios`: `INT`, Primary Key y Foreign Key → `estudios_realizados(id)`.
* `con_apoyo`: `TINYINT`, NOT NULL (1 = con apoyo, 0 = sin apoyo).
* `institucion`: `VARCHAR(45)`, NOT NULL.
* `tipo`: `VARCHAR(45)`, NOT NULL (Económico, Comisión de estudios, etc.).
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.7 `beca` (1:1 con Estudios Realizados)
* `estudios`: `INT`, Primary Key y Foreign Key → `estudios_realizados(id)`.
* `tipo`: `VARCHAR(45)`, NOT NULL (Total, Parcial, Manutención).
* `institucion`: `VARCHAR(80)`, NOT NULL.
* `fecha_inicio`: `DATE`, NOT NULL.
* `fecha_fin`: `DATE`, NULL.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.

---

### 2.8 `docente_departamento` (Puente N:M Docente ↔ Programa)
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `departamento`: `INT`, NOT NULL, Foreign Key → `programa(id)`.
* `dedicacion`: `VARCHAR(15)`, NOT NULL (Tiempo Completo, Medio Tiempo, Cátedra).
* `modalidad`: `VARCHAR(45)`, NOT NULL.
* `fecha_ingreso`: `DATE`, NOT NULL.
* `fecha_salida`: `DATE`, NULL.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.
* **PK Compuesta:** `(docente, departamento)`.

---

### 2.9 `intereses_futuros` (Puente N:M Docente ↔ Término Clave)
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `termino_clave`: `VARCHAR(30)`, NOT NULL, Foreign Key → `termino_clave(termino)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.
* **PK Compuesta:** `(docente, termino_clave)`.

---

### 2.10 `red_docente` (Puente N:M Red ↔ Docente)
* `red`: `INT`, NOT NULL, Foreign Key → `red(idr)`.
* `docente`: `INT`, NOT NULL, Foreign Key → `docente(cedula)`.
* `fecha_inicio`: `DATE`, NOT NULL.
* `fecha_fin`: `VARCHAR(45)`, NULL (admite texto según el script original).
* `act_destacadas`: `VARCHAR(MAX)`, NOT NULL.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.
* **PK Compuesta:** `(red, docente)`.

---

### 2.11 `estudio_ac` (Puente N:M Estudio ↔ Área Conocimiento)
* `estudio`: `INT`, NOT NULL, Foreign Key → `estudios_realizados(id)`.
* `area_conocimiento`: `VARCHAR(10)`, NOT NULL, Foreign Key → `area_conocimiento(id)`.
* `activo`: `BIT`, NOT NULL, DEFAULT 1.
* **PK Compuesta:** `(estudio, area_conocimiento)`.
