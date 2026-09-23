# Contratos de API v1 (Endpoints y Formatos JSON)

Cinco recursos, seis rutas cada uno. JSON. Las claves de URL y los cuerpos siguen `5_data_model.md`.

Reglas comunes:

* `GET` de lista devuelve solo `activo = 1`. Lista vacía: 200 y `[]`.
* `GET` por clave de un inactivo, o de una clave que no existe: 404.
* `POST` y `PUT` con un campo obligatorio ausente o inválido: 422.
* `PUT` reemplaza todas las columnas de negocio. La clave va en la URL, no en el cuerpo. Un cuerpo parcial es 422.
* `PATCH` actualiza solo los campos presentes. Cuerpo vacío: 400.
* `DELETE` no borra la fila. Pone `activo = 0` y responde 204. Si la clave no existe o ya está inactiva: 404.
* Clave duplicada en `POST`: 400.
* Un registro creado nace con `activo = 1`.

## 1. `area_conocimiento`

Clave: `id` (texto, código oficial, la envía el cliente).

* `GET /api/area_conocimiento` → 200
* `GET /api/area_conocimiento/{id}` → 200 o 404
* `POST /api/area_conocimiento` → 201 o 400 o 422
* `PUT /api/area_conocimiento/{id}` → 200 o 404 o 422
* `PATCH /api/area_conocimiento/{id}` → 200 o 400 o 404 o 422
* `DELETE /api/area_conocimiento/{id}` → 204 o 404

POST (el `id` va en el cuerpo porque no es identity):

```json
{
  "id": "1A01",
  "gran_area": "Ingeniería",
  "area": "Sistemas",
  "disciplina": "Software"
}
```

PUT: `gran_area`, `area` y `disciplina` obligatorios. PATCH: cualquiera de esos tres.

## 2. `termino_clave`

Clave: `termino` (texto en la URL). No hay `id`.

* `GET /api/termino_clave` → 200
* `GET /api/termino_clave/{termino}` → 200 o 404
* `POST /api/termino_clave` → 201 o 400 o 422
* `PUT /api/termino_clave/{termino}` → 200 o 404 o 422
* `PATCH /api/termino_clave/{termino}` → 200 o 400 o 404 o 422
* `DELETE /api/termino_clave/{termino}` → 204 o 404

POST:

```json
{
  "termino": "algoritmo",
  "termino_ingles": "algorithm"
}
```

`termino_ingles` puede ser `null`. PUT envía `termino_ingles` (o `null`). PATCH envía solo lo que cambia.

## 3. `linea_investigacion`

Clave: `id` identity. El POST no envía `id`. La respuesta 201 incluye el `id` generado.

* `GET /api/linea_investigacion` → 200
* `GET /api/linea_investigacion/{id}` → 200 o 404
* `POST /api/linea_investigacion` → 201 o 422
* `PUT /api/linea_investigacion/{id}` → 200 o 404 o 422
* `PATCH /api/linea_investigacion/{id}` → 200 o 400 o 404 o 422
* `DELETE /api/linea_investigacion/{id}` → 204 o 404

POST:

```json
{
  "nombre": "Ingeniería de software",
  "descripcion": "Métodos de construcción de software"
}
```

PUT: `nombre` y `descripcion` obligatorios.

## 4. `programa`

Clave: `id` (INT, la envía el cliente). `facultad` es número.

* `GET /api/programa` → 200
* `GET /api/programa/{id}` → 200 o 404
* `POST /api/programa` → 201 o 400 o 422
* `PUT /api/programa/{id}` → 200 o 404 o 422
* `PATCH /api/programa/{id}` → 200 o 400 o 404 o 422
* `DELETE /api/programa/{id}` → 204 o 404

POST:

```json
{
  "id": 10,
  "nombre": "Ingeniería de Sistemas",
  "tipo": "Pregrado",
  "nivel": "Profesional",
  "fecha_creacion": "2001",
  "fecha_cierre": null,
  "numero_cohortes": "20",
  "cant_graduados": "500",
  "fecha_actualizacion": "2026",
  "ciudad": "Medellín",
  "facultad": 1
}
```

PUT exige todas esas columnas excepto `id`. Solo `fecha_cierre` puede ir `null`.

## 5. `red`

Clave: `idr`, no `id`. La envía el cliente. La URL usa `{idr}`.

* `GET /api/red` → 200
* `GET /api/red/{idr}` → 200 o 404
* `POST /api/red` → 201 o 400 o 422
* `PUT /api/red/{idr}` → 200 o 404 o 422
* `PATCH /api/red/{idr}` → 200 o 400 o 404 o 422
* `DELETE /api/red/{idr}` → 204 o 404

POST:

```json
{
  "idr": 1,
  "nombre": "IEEE",
  "url": "https://www.ieee.org",
  "pais": "Estados Unidos"
}
```

PUT: `nombre`, `url` y `pais` obligatorios.
