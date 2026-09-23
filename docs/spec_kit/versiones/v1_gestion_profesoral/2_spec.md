# Especificación Versión 1 (v1): Tablas base sin claves foráneas

## 1. Objetivo de la Versión
Construir los cimientos del Módulo de Gestión Profesoral mediante el desarrollo del CRUD (Crear, Leer, Actualizar, Eliminar lógicamente) para las 5 tablas maestras independientes. Esta versión establece la arquitectura base del proyecto en C# (Controladores, Servicios, Repositorios) y la conexión segura a SQL Server.

## 2. Alcance (Tablas incluidas)
Las siguientes entidades no dependen de ninguna otra tabla (no tienen Claves Foráneas / FK) y deben ser completamente gestionables desde la API:
1. `area_conocimiento` (Catálogo jerárquico: gran_area, area, disciplina).
2. `termino_clave` (Palabras clave de investigación con su traducción al inglés).
3. `linea_investigacion` (Líneas de enfoque investigativo).
4. `programa` (Programas académicos de la universidad).
5. `red` (Redes académicas internacionales).

## 3. Criterios de Aceptación (Definición de "Terminado")

Para que la v1 sea aprobada y se genere el `tag v1` en Git, el sistema debe cumplir estrictamente con:

- [ ] **API REST Completa:** Cada una de las 5 tablas tiene sus 6 rutas (`GET` lista, `GET` por clave, `POST`, `PUT`, `PATCH`, `DELETE`) según `6_contracts.md`.
- [ ] **Borrado Lógico:** `DELETE` no ejecuta `DELETE` SQL. Pone `activo = 0` y responde 204. El `GET` de lista no devuelve inactivos. El `GET` por clave de un inactivo responde 404.
- [ ] **Códigos HTTP Correctos:** La API responde de forma estandarizada (ej. 200 OK para lecturas, 201 Created para inserciones, 404 Not Found si el ID no existe).
- [ ] **Datos Iniciales Cargados:** La base de datos debe contener los datos de referencia provistos en el Excel original del proyecto (ej. los 218 registros de área de conocimiento y 191 de programas).
- [ ] **Cero Secretos:** Ningún archivo del repositorio (ni historial de commits) contiene la cadena de conexión real de la base de datos. Se utiliza `.env`.

## 4. Estructura de Endpoints a Construir (Contratos Base)

El detalle (cuerpos, claves y códigos) está en `6_contracts.md`. No hay una ruta genérica `/api/{tabla}`.

La clave no es la misma en las cinco:

* `area_conocimiento`: `id` texto (`1A01`) que envía el cliente.
* `programa`: `id` entero que envía el cliente (no es identity).
* `linea_investigacion`: `id` identity. El POST no lo envía.
* `termino_clave`: `termino` (texto) en la URL.
* `red`: `idr` en la URL, no `id`. El cliente lo envía.