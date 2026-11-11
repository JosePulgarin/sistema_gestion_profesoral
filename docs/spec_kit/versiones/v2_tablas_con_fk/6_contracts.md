# Contratos de API Versión 2 (v2): Endpoints y Formatos JSON

> **Módulo:** Gestión Profesoral  
> **Convención:** Formato JSON estricto con nombres de propiedades en `snake_case`.

---

## 1. Reglas Comunes de la API

* **Listado (`GET` colecciones):** Retorna `200 OK` con un array JSON conteniendo exclusivamente registros con `activo = 1`. Si no hay datos, responde `200 OK` con `[]`.
* **Consulta por clave (`GET` individual):** Si el registro no existe o tiene `activo = 0`, responde `404 Not Found`.
* **Creación (`POST`):**
  * Retorna `201 Created` con el recurso creado y cabecera `Location`.
  * Si falta algún campo obligatorio: `422 Unprocessable Entity`.
  * Si la clave ya existe (PK duplicada): `400 Bad Request`.
  * Si una clave foránea referenciada no existe en su tabla padre: `400 Bad Request` (mensaje: violación de integridad referencial).
* **Reemplazo completo (`PUT`):**
  * Reemplaza todas las columnas de negocio. La clave va en la ruta.
  * Si falta algún campo requerido: `422 Unprocessable Entity`.
  * Si el registro no existe o está inactivo: `404 Not Found`.
* **Actualización parcial (`PATCH`):**
  * Modifica únicamente los campos enviados en el cuerpo JSON.
  * Si el cuerpo está vacío (`{}`): `400 Bad Request`.
  * Si el registro no existe o está inactivo: `404 Not Found`.
* **Borrado lógico (`DELETE`):**
  * Actualiza `activo = 0` en base de datos y responde `204 No Content`.
  * Si la clave no existe o ya se encuentra inactiva: `404 Not Found`.

---

## 2. Contratos Detallados por Entidad

### 2.1 `/api/docente`
* Clave: `cedula` (INT en ruta, enviada por el cliente).
* Rutas:
  * `GET /api/docente` → 200
  * `GET /api/docente/{cedula}` → 200 o 404
  * `POST /api/docente` → 201, 400 (PK o FK inválida) o 422
  * `PUT /api/docente/{cedula}` → 200, 400, 404 o 422
  * `PATCH /api/docente/{cedula}` → 200, 400, 404 o 422
  * `DELETE /api/docente/{cedula}` → 204 o 404

**Cuerpo POST:**
```json
{
  "cedula": 10203040,
  "nombres": "Carlos Alberto",
  "apellidos": "Gómez Restrepo",
  "genero": "Masculino",
  "cargo": "Docente Asociado",
  "fecha_nacimiento": "1982-05-14",
  "correo": "carlos.gomez@itm.edu.co",
  "telefono": "3001234567",
  "url_cvlac": "https://scienti.minciencias.gov.co/cvlac/123",
  "fecha_actualizacion": "2026-01-15",
  "escalafon": "Asociado",
  "perfil": "Investigador en inteligencia artificial y desarrollo web.",
  "cat_minciencia": "Senior",
  "conv_minciencia": "894 de 2021",
  "nacionalidaad": "Colombiana",
  "linea_investigacion_principal": 1
}
```

---

### 2.2 `/api/estudios_realizados`
* Clave: `id` (INT en ruta, enviada por el cliente).
* Rutas:
  * `GET /api/estudios_realizados` → 200
  * `GET /api/estudios_realizados/{id}` → 200 o 404
  * `POST /api/estudios_realizados` → 201, 400 (docente no existe) o 422
  * `PUT /api/estudios_realizados/{id}` → 200, 400, 404 o 422
  * `PATCH /api/estudios_realizados/{id}` → 200, 400, 404 o 422
  * `DELETE /api/estudios_realizados/{id}` → 204 o 404

**Cuerpo POST:**
```json
{
  "id": 101,
  "titulo": "Doctorado en Ingeniería de Software",
  "universidad": "Universidad Nacional de Colombia",
  "fecha": "2020-11-20",
  "tipo": "Doctorado",
  "ciudad": "Medellín",
  "docente": 10203040,
  "ins_acreditada": 1,
  "metodologia": "Presencial",
  "perfil_egresado": "Líder de proyectos de transformación digital.",
  "pais": "Colombia"
}
```

---

### 2.3 `/api/evaluacion_docente`
* Clave: `id` (INT autoincremental `IDENTITY`).
* Rutas:
  * `GET /api/evaluacion_docente` → 200
  * `GET /api/evaluacion_docente/{id}` → 200 o 404
  * `POST /api/evaluacion_docente` → 201 (no envía `id`), 400 (docente no existe) o 422
  * `PUT /api/evaluacion_docente/{id}` → 200, 400, 404 o 422
  * `PATCH /api/evaluacion_docente/{id}` → 200, 400, 404 o 422
  * `DELETE /api/evaluacion_docente/{id}` → 204 o 404

**Cuerpo POST:**
```json
{
  "calificacion": 4.85,
  "semestre": "2025-2",
  "docente": 10203040
}
```

---

### 2.4 `/api/reconocimiento`
* Clave: `id` (INT autoincremental `IDENTITY`).
* Rutas:
  * `GET /api/reconocimiento` → 200
  * `GET /api/reconocimiento/{id}` → 200 o 404
  * `POST /api/reconocimiento` → 201 (no envía `id`), 400 o 422
  * `PUT /api/reconocimiento/{id}` → 200, 400, 404 o 422
  * `PATCH /api/reconocimiento/{id}` → 200, 400, 404 o 422
  * `DELETE /api/reconocimiento/{id}` → 204 o 404

**Cuerpo POST:**
```json
{
  "tipo": "Distinción Investigativa",
  "fecha": "2024-10-12",
  "institucion": "MinCiencias",
  "nombre": "Premio Nacional a la Investigación Aplicada",
  "ambito": "Nacional",
  "docente": 10203040
}
```

---

### 2.5 `/api/experiecia`
* Clave: `id` (INT autoincremental `IDENTITY`).
* Rutas:
  * `GET /api/experiecia` → 200
  * `GET /api/experiecia/{id}` → 200 o 404
  * `POST /api/experiecia` → 201 (no envía `id`), 400 o 422
  * `PUT /api/experiecia/{id}` → 200, 400, 404 o 422
  * `PATCH /api/experiecia/{id}` → 200, 400, 404 o 422
  * `DELETE /api/experiecia/{id}` → 204 o 404

**Cuerpo POST:**
```json
{
  "nombre_cargo": "Líder Técnico de Arquitectura",
  "institucion": "Ruta N Medellín",
  "tipo": "Profesional",
  "fecha_inicio": "2018-01-15",
  "fecha_fin": "2023-12-31",
  "docente": 10203040
}
```

---

### 2.6 `/api/apoyo_profesoral`
* Clave: `estudios` (INT en ruta, PK y FK a `estudios_realizados`). Relación 1:1.
* Rutas:
  * `GET /api/apoyo_profesoral` → 200
  * `GET /api/apoyo_profesoral/{estudios}` → 200 o 404
  * `POST /api/apoyo_profesoral` → 201, 400 (estudio no existe o ya tiene apoyo) o 422
  * `PUT /api/apoyo_profesoral/{estudios}` → 200, 400, 404 o 422
  * `PATCH /api/apoyo_profesoral/{estudios}` → 200, 400, 404 o 422
  * `DELETE /api/apoyo_profesoral/{estudios}` → 204 o 404

**Cuerpo POST:**
```json
{
  "estudios": 101,
  "con_apoyo": 1,
  "institucion": "ITM",
  "tipo": "Comisión de Estudios Remunerada"
}
```

---

### 2.7 `/api/beca`
* Clave: `estudios` (INT en ruta, PK y FK a `estudios_realizados`). Relación 1:1.
* Rutas:
  * `GET /api/beca` → 200
  * `GET /api/beca/{estudios}` → 200 o 404
  * `POST /api/beca` → 201, 400 (estudio no existe o ya tiene beca) o 422
  * `PUT /api/beca/{estudios}` → 200, 400, 404 o 422
  * `PATCH /api/beca/{estudios}` → 200, 400, 404 o 422
  * `DELETE /api/beca/{estudios}` → 204 o 404

**Cuerpo POST:**
```json
{
  "estudios": 101,
  "tipo": "Beca de Doctorado Colfuturo",
  "institucion": "Fundación para el Futuro de Colombia",
  "fecha_inicio": "2016-08-01",
  "fecha_fin": "2020-11-20"
}
```

---

### 2.8 `/api/docente_departamento`
* Clave Compuesta: `docente` (INT) y `departamento` (INT).
* Rutas:
  * `GET /api/docente_departamento` → 200
  * `GET /api/docente_departamento/{docente}/{departamento}` → 200 o 404
  * `POST /api/docente_departamento` → 201, 400 o 422
  * `PUT /api/docente_departamento/{docente}/{departamento}` → 200, 400, 404 o 422
  * `PATCH /api/docente_departamento/{docente}/{departamento}` → 200, 400, 404 o 422
  * `DELETE /api/docente_departamento/{docente}/{departamento}` → 204 o 404

**Cuerpo POST:**
```json
{
  "docente": 10203040,
  "departamento": 1,
  "dedicacion": "Tiempo Completo",
  "modalidad": "Presencial",
  "fecha_ingreso": "2015-02-01",
  "fecha_salida": null
}
```

---

### 2.9 `/api/intereses_futuros`
* Clave Compuesta: `docente` (INT) y `termino_clave` (VARCHAR).
* Rutas:
  * `GET /api/intereses_futuros` → 200
  * `GET /api/intereses_futuros/{docente}/{terminoClave}` → 200 o 404
  * `POST /api/intereses_futuros` → 201, 400 o 422
  * `DELETE /api/intereses_futuros/{docente}/{terminoClave}` → 204 o 404

**Cuerpo POST:**
```json
{
  "docente": 10203040,
  "termino_clave": "machine learning"
}
```

---

### 2.10 `/api/red_docente`
* Clave Compuesta: `red` (INT) y `docente` (INT).
* Rutas:
  * `GET /api/red_docente` → 200
  * `GET /api/red_docente/{red}/{docente}` → 200 o 404
  * `POST /api/red_docente` → 201, 400 o 422
  * `PUT /api/red_docente/{red}/{docente}` → 200, 400, 404 o 422
  * `PATCH /api/red_docente/{red}/{docente}` → 200, 400, 404 o 422
  * `DELETE /api/red_docente/{red}/{docente}` → 204 o 404

**Cuerpo POST:**
```json
{
  "red": 1,
  "docente": 10203040,
  "fecha_inicio": "2021-03-10",
  "fecha_fin": null,
  "act_destacadas": "Ponente en el simposio iberoamericano de software."
}
```

---

### 2.11 `/api/estudio_ac`
* Clave Compuesta: `estudio` (INT) y `area_conocimiento` (VARCHAR(10)).
* Rutas:
  * `GET /api/estudio_ac` → 200
  * `GET /api/estudio_ac/{estudio}/{areaConocimiento}` → 200 o 404
  * `POST /api/estudio_ac` → 201, 400 o 422
  * `DELETE /api/estudio_ac/{estudio}/{areaConocimiento}` → 204 o 404

**Cuerpo POST:**
```json
{
  "estudio": 101,
  "area_conocimiento": "1A01"
}
```
