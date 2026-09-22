# Plan Técnico v1 (Diseño del Sistema)

## 1. Arquitectura de Software
El módulo se construirá bajo el patrón de **Diseño por Capas** acoplado al Principio de Responsabilidad Única (SRP). La API de C# en ASP.NET Core se dividirá estrictamente en:

### Capa 1: Presentación / Controladores (`Controllers/`)
* **Responsabilidad:** Manejar las peticiones y respuestas HTTP.
* **Regla estricta:** No contiene lógica de negocio ni sentencias SQL. Solo recibe la petición, valida la entrada, llama a la Capa 2 y devuelve el código HTTP correspondiente (200, 201, 404, 422).

### Capa 2: Lógica de Negocio / Servicios (`Servicios/`)
* **Responsabilidad:** Orquestar el funcionamiento interno del sistema.
* **Regla estricta:** Aquí se ejecutan las validaciones propias del negocio (ej. verificar que un registro exista antes de intentar actualizarlo o lanzar una excepción). Se conecta a la Capa 3 mediante *Interfaces* para asegurar el bajo acoplamiento.

### Capa 3: Acceso a Datos / Repositorios (`Repositorios/`)
* **Responsabilidad:** Hablar directamente con SQL Server.
* **Regla estricta:** Es la única capa autorizada para contener sentencias SQL (`SELECT`, `INSERT`, `UPDATE`). Mapea los resultados de la base de datos a objetos de C# (`Modelos`).

## 2. Estructura de Carpetas Base (.NET)

El código vive en `equipo-api/ApiGestionProfesoral/`, no en la raíz de `equipo-api/`.

```text
equipo-api/ApiGestionProfesoral/
├── Controllers/
├── Modelos/
├── Peticiones/
├── Servicios/
├── Repositorios/
├── Excepciones/
└── Program.cs
```

## 3. Datos

El script SQL no se reescribe. Las alteraciones ya aplicadas están en `5_data_model.md`: `activo`, `area_conocimiento.id` como `VARCHAR(10)`, y los anchos de `disciplina` y `programa.nombre`.

La cadena de conexión se lee de `DB_CONNECTION_STRING` en `.env`. No se copia al código ni a `appsettings.json`.