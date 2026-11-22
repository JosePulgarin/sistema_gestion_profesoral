# Plan Técnico Versión 4 (v4): Arquitectura e Inventario de Componentes

> **Módulo:** Gestión Profesoral  
> **Patrón:** Arquitectura en Capas Limpia (C# / ASP.NET Core) + ADO.NET (`Microsoft.Data.SqlClient`) sin ORM  
> **Metodología:** Spec-Driven Development (SDD)  

---

## 1. Arquitectura del Backend para Analítica

Se amplía la arquitectura del backend incorporando el submódulo de analítica bajo las mismas convenciones y estándares de v1, v2 y v3:

```text
HTTP Request (GET /api/analitica/...)
         │
         ▼
[UseCors("PermitirTodo")]
         │
         ▼
[UseAuthentication()] ──> Valida token JWT Bearer
         │
         ▼
[UseAuthorization()]  ──> Exige rol Administrador o Consulta
         │
         ▼
AnaliticaController
         │
         ▼
IServicioAnalitica / ServicioAnalitica
         │
         ▼
IRepositorioAnalitica / RepositorioAnaliticaSqlServer ──> SQL parametrizado (JOIN de 4+ tablas)
         │
         ▼
SQL Server (gestion_profesoral)
```

---

## 2. Inventario de Archivos del Backend (v4)

### DTOs de Salida (`ApiGestionProfesoral/Peticiones/Analitica/`):
1. `DocentesBecadosProgramaDto.cs`
2. `FormacionAreaConocimientoDto.cs`
3. `RendimientoHistoricoProgramaDto.cs`
4. `RedesInternacionalesProgramaDto.cs`
5. `AlineacionInteresesInvestigacionDto.cs`
6. `ReconocimientosProgramaDto.cs`
7. `ApoyosProfesoralesInversionDto.cs`
8. `ExperienciaVsEscalafonDto.cs`
9. `BecariosLineaInvestigacionDto.cs`
10. `DistincionesVsEvaluacionDto.cs`

### Interfaces y Capas:
- `IRepositorioAnalitica.cs`: Contrato de persistencia con los 10 métodos de consulta multitabla.
- `RepositorioAnaliticaSqlServer.cs`: Implementación ADO.NET con `SqlConnection`, `SqlCommand`, `SqlDataReader` y consultas `JOIN` optimizadas.
- `IServicioAnalitica.cs` y `ServicioAnalitica.cs`: Capa de orquestación y lógica de negocio.
- `AnaliticaController.cs`: Controlador REST con rutas `/api/analitica/...` decorado con `[Authorize(Roles = "Administrador,Consulta")]`.

---

## 3. Inventario del Frontend (v4)

- `ApiGestionProfesoral/wwwroot/css/marca.css`: Tokens de diseño institucionales y accesibilidad WCAG AA.
- `ApiGestionProfesoral/wwwroot/index.html`: Portal principal con navegación entre Páginas Corporativas públicas (Home, Servicios, Nosotros, Soporte, Contacto), Módulo Operativo CRUD (19 tablas) y Dashboard Analítico.
- `ApiGestionProfesoral/wwwroot/manifest.json`: Configuración PWA para instalación web.
- `ApiGestionProfesoral/wwwroot/js/dashboard.js` (o módulo integrado): Orquestación de gráficos con Chart.js consumiendo los 10 endpoints con token Bearer.
