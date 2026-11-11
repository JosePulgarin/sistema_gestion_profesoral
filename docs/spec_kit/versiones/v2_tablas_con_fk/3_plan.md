# Plan Técnico Versión 2 (v2): Diseño e Inventario de Arquitectura

> **Módulo:** Gestión Profesoral  
> **Patrón:** Arquitectura en Capas con Inyección de Dependencias (C# / ASP.NET Core)

---

## 1. Arquitectura de Software

Se mantiene la estructura estricta de responsabilidades adoptada en la V1:

```text
Controllers (HTTP) ──> Servicios (Negocio & Validación) ──> Repositorios (ADO.NET / SQL) ──> SQL Server
```

### Principios Fundamentales:
1. **Controladores Libres de SQL:** Solo procesan solicitudes HTTP, validan el modelo entrante y retornan códigos de estado acordes a RFC 9110.
2. **Servicios Orquestadores:** Verifican las reglas de negocio (existencia de llaves foráneas, cardinalidad 1:1, unicidad de llaves compuestas) y aplican las transformaciones de DTOs a modelos.
3. **Repositorios Parametrizados:** Utilizan ADO.NET (`Microsoft.Data.SqlClient`) con parámetros nombrados `@param` para prevenir inyección SQL y garantizar el borrado lógico (`activo = 0`).

---

## 2. Inventario de Archivos que se Crean

### 2.1 Modelos de Dominio (`Modelos/`)
1. `Docente.cs`
2. `EstudiosRealizados.cs`
3. `EvaluacionDocente.cs`
4. `Reconocimiento.cs`
5. `Experiecia.cs`
6. `ApoyoProfesoral.cs`
7. `Beca.cs`
8. `DocenteDepartamento.cs`
9. `InteresesFuturos.cs`
10. `RedDocente.cs`
11. `EstudioAc.cs`

### 2.2 Clases de Petición / DTOs (`Peticiones/`)
Para cada una de las 11 entidades se crean las clases de petición tipadas:
* `DocenteCrear.cs`, `DocenteReemplazo.cs`, `DocenteActualizar.cs`
* `EstudiosRealizadosCrear.cs`, `EstudiosRealizadosReemplazo.cs`, `EstudiosRealizadosActualizar.cs`
* `EvaluacionDocenteCrear.cs`, `EvaluacionDocenteReemplazo.cs`, `EvaluacionDocenteActualizar.cs`
* `ReconocimientoCrear.cs`, `ReconocimientoReemplazo.cs`, `ReconocimientoActualizar.cs`
* `ExperieciaCrear.cs`, `ExperieciaReemplazo.cs`, `ExperieciaActualizar.cs`
* `ApoyoProfesoralCrear.cs`, `ApoyoProfesoralReemplazo.cs`, `ApoyoProfesoralActualizar.cs`
* `BecaCrear.cs`, `BecaReemplazo.cs`, `BecaActualizar.cs`
* `DocenteDepartamentoCrear.cs`, `DocenteDepartamentoReemplazo.cs`, `DocenteDepartamentoActualizar.cs`
* `InteresesFuturosCrear.cs`, `InteresesFuturosReemplazo.cs`, `InteresesFuturosActualizar.cs`
* `RedDocenteCrear.cs`, `RedDocenteReemplazo.cs`, `RedDocenteActualizar.cs`
* `EstudioAcCrear.cs`, `EstudioAcReemplazo.cs`, `EstudioAcActualizar.cs`

### 2.3 Capa de Acceso a Datos (`Repositorios/`)
* **Interfaces (11):** `IDocenteRepositorio.cs`, `IEstudiosRealizadosRepositorio.cs`, `IEvaluacionDocenteRepositorio.cs`, `IReconocimientoRepositorio.cs`, `IExperieciaRepositorio.cs`, `IApoyoProfesoralRepositorio.cs`, `IBecaRepositorio.cs`, `IDocenteDepartamentoRepositorio.cs`, `IInteresesFuturosRepositorio.cs`, `IRedDocenteRepositorio.cs`, `IEstudioAcRepositorio.cs`.
* **Implementaciones SQL Server (11):** `RepositorioDocenteSqlServer.cs`, `RepositorioEstudiosRealizadosSqlServer.cs`, `RepositorioEvaluacionDocenteSqlServer.cs`, `RepositorioReconocimientoSqlServer.cs`, `RepositorioExperieciaSqlServer.cs`, `RepositorioApoyoProfesoralSqlServer.cs`, `RepositorioBecaSqlServer.cs`, `RepositorioDocenteDepartamentoSqlServer.cs`, `RepositorioInteresesFuturosSqlServer.cs`, `RepositorioRedDocenteSqlServer.cs`, `RepositorioEstudioAcSqlServer.cs`.

### 2.4 Capa de Negocio (`Servicios/`)
* **Interfaces (11):** `IDocenteServicio.cs`, `IEstudiosRealizadosServicio.cs`, `IEvaluacionDocenteServicio.cs`, `IReconocimientoServicio.cs`, `IExperieciaServicio.cs`, `IApoyoProfesoralServicio.cs`, `IBecaServicio.cs`, `IDocenteDepartamentoServicio.cs`, `IInteresesFuturosServicio.cs`, `IRedDocenteServicio.cs`, `IEstudioAcServicio.cs`.
* **Implementaciones (11):** `ServicioDocente.cs`, `ServicioEstudiosRealizados.cs`, `ServicioEvaluacionDocente.cs`, `ServicioReconocimiento.cs`, `ServicioExperiecia.cs`, `ServicioApoyoProfesoral.cs`, `ServicioBeca.cs`, `ServicioDocenteDepartamento.cs`, `ServicioInteresesFuturos.cs`, `ServicioRedDocente.cs`, `ServicioEstudioAc.cs`.

### 2.5 Capa de Controladores (`Controllers/`)
1. `DocenteController.cs` (`/api/docente`)
2. `EstudiosRealizadosController.cs` (`/api/estudios_realizados`)
3. `EvaluacionDocenteController.cs` (`/api/evaluacion_docente`)
4. `ReconocimientoController.cs` (`/api/reconocimiento`)
5. `ExperieciaController.cs` (`/api/experiecia`)
6. `ApoyoProfesoralController.cs` (`/api/apoyo_profesoral`)
7. `BecaController.cs` (`/api/beca`)
8. `DocenteDepartamentoController.cs` (`/api/docente_departamento`)
9. `InteresesFuturosController.cs` (`/api/intereses_futuros`)
10. `RedDocenteController.cs` (`/api/red_docente`)
11. `EstudioAcController.cs` (`/api/estudio_ac`)

### 2.6 Base de Datos (`db/`)
* `gestion_profesoral_v2.sql`: Script DDL idempotente para crear las 11 tablas relacionales, configurar sus claves foráneas con las tablas de la V1 e incorporar la columna `activo BIT NOT NULL DEFAULT 1`.

---

## 3. Inventario de Archivos que Crecen

1. **`Program.cs`:**
   - Registro de los 11 repositorios y servicios en el contenedor de Inversión de Control (`AddScoped`).
   - Middleware global de manejo de excepciones o filtro de excepciones para interceptar `SqlException` (error 547) y retornar `400 Bad Request`.
2. **`ApiGestionProfesoral/wwwroot/index.html`:**
   - Adición de las 11 entidades a la navegación lateral.
   - Definición de tablas y formularios CRUD con `<select>` dinámicos para los campos vinculados a FK.

---

## 4. Diseño de Endpoints con Claves Compuestas

Para las entidades puente que no tienen un identificador artificial simple (`id`), los verbos que actúan sobre un registro individual reciben los dos componentes de la clave primaria en la ruta:

| Entidad | Componentes de PK | Ruta GET / PUT / PATCH / DELETE |
|---|---|---|
| `docente_departamento` | `docente` (INT), `departamento` (INT) | `/api/docente_departamento/{docente}/{departamento}` |
| `intereses_futuros` | `docente` (INT), `termino_clave` (VARCHAR) | `/api/intereses_futuros/{docente}/{terminoClave}` |
| `red_docente` | `red` (INT), `docente` (INT) | `/api/red_docente/{red}/{docente}` |
| `estudio_ac` | `estudio` (INT), `area_conocimiento` (VARCHAR) | `/api/estudio_ac/{estudio}/{areaConocimiento}` |
