# Constitución del Proyecto: Módulo Gestión Profesoral

Este documento define las reglas técnicas y metodológicas innegociables para la construcción del Módulo de Gestión Profesoral. Ninguna versión o Pull Request será aprobado si viola estos principios.

## 1. Stack Tecnológico y Arquitectura
* **Backend:** C# con ASP.NET Core (API REST).
* **Base de Datos:** SQL Server (ejecutado vía contenedor Docker).
* **Arquitectura:** Diseño por Capas con Principio de Responsabilidad Única (Controladores, Servicios, Repositorios).
* **Separación estricta:** El frontend consume la API por HTTP; jamás se conecta directamente a la base de datos.

## 2. Metodología de Desarrollo (SDD)
* **Spec-Driven Development:** La especificación manda. Se redacta y aprueba el Spec Kit de la versión antes de escribir la primera línea de código.
* **Cero anticipación:** No se programa ninguna característica que corresponda a versiones futuras.
* **Control de Versiones (Git):** 
  * Nadie trabaja en la rama `main`.
  * El desarrollo se hace en ramas personales (ej. `rama-jose`).
  * La integración a `main` se realiza única y exclusivamente mediante Pull Requests (PR).

## 3. Seguridad y Secretos
* **Variables de Entorno:** Las credenciales, cadenas de conexión y claves secretas (JWT) se leen desde variables de entorno.
* **Protección del repositorio:** El archivo `.env` está estrictamente ignorado por `.gitignore`. 
* **Tolerancia Cero:** Un secreto expuesto en el código o en el historial de Git anula el criterio de seguridad de la versión. Se provee un `.env.example` público como plantilla.

## 4. Reglas de Base de Datos y API
* **Borrado Lógico:** No se ejecutan sentencias `DELETE` físicas. Se utilizará un campo booleano (`activo = 1 / 0` o `TRUE / FALSE`) para inactivar registros.
* **Listados:** Todas las peticiones `GET` (listas) filtrarán automáticamente los registros inactivos.
* **Contratos Estrictos:** Endpoints específicos por recurso (ej. `/api/docente`). Quedan estrictamente prohibidas las APIs genéricas (ej. `/api/{tabla}`).
* **Formato y Respuestas:** El formato de intercambio es exclusivamente JSON. Se deben retornar los códigos HTTP semánticos correctos (200, 201, 400, 404, 422, 500).

## 5. Convenciones de Código
* **Idioma:** Todo el código fuente (clases, métodos, variables) y la base de datos debe estar en **español**, tal como lo dicta el script original.
* **Casing en C#:** Se utilizará `PascalCase` para nombres de Clases, Interfaces y Métodos. Se utilizará `camelCase` para variables locales y parámetros.