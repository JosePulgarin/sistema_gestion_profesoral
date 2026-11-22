# Tareas de Construcción — Versión 4 (v4) Final

> **Flujo:** Spec-Driven Development (SDD)  
> **Estado:** Versión 4 Cerrada y Verificada al 100% (Desplegada en Producción)  

---

## Fase 1 — Especificación e Identidad de Marca (Spec Kit v4)
- [x] Actualizar `docs/spec_kit/versiones/0_mapa_versiones.md` (v4 en curso / cerrada).
- [x] Crear la carpeta `docs/spec_kit/versiones/v4_dashboard_y_cierre/`.
- [x] Redactar `2_spec.md` (Alcance general de la v4).
- [x] Redactar `3_plan.md` (Arquitectura backend e inventario de archivos).
- [x] Redactar `5_data_model.md` (Detalle SQL de las 10 consultas multitabla ≥ 4 tablas).
- [x] Redactar `6_contracts.md` (Contratos JSON de `/api/analitica/...`).
- [x] Redactar `7_quickstart.md` (Smoke test de analítica con curl).
- [x] Redactar `8_tasks.md` (Lista de tareas).
- [x] Redactar `docs/MANUAL_DE_MARCA.md` (Identidad institucional ITM, variantes y WCAG AA).
- [x] Crear `ApiGestionProfesoral/wwwroot/css/marca.css` (Variables y tokens de diseño).

---

## Fase 2 — Backend: 10 Consultas Multitabla (≥ 4 tablas)
- [x] Crear los 10 DTOs en `ApiGestionProfesoral/Peticiones/Analitica/`.
- [x] Implementar `IRepositorioAnalitica` y `RepositorioAnaliticaSqlServer.cs` con ADO.NET puro.
- [x] Implementar `IServicioAnalitica` y `ServicioAnalitica.cs`.
- [x] Crear `AnaliticaController.cs` con los 10 endpoints protegidos con `[Authorize]`.
- [x] Registrar dependencias en `Program.cs`.
- [x] Probar compilación limpia (`dotnet build`) y documentar en Swagger.
- [x] Añadir peticiones de analítica a `ApiGestionProfesoral.http`.

---

## Fase 3 — Frontend: Páginas Corporativas y Dashboard Analítico
- [x] Construir vistas públicas (Home, Productos/Servicios, Sobre Nosotros, Soporte, Contacto) en `wwwroot/`.
- [x] Aplicar tokens de `marca.css` en toda la interfaz.
- [x] Configurar soporte PWA (`manifest.json` e iconos).
- [x] Construir la vista del Dashboard Analítico con Chart.js para las 10 consultas.
- [x] Probar autenticación, responsive design y navegación adaptativa.

---

## Fase 4 — Despliegue en la Nube, Regresión y Cierre Git
- [x] Configurar despliegue de Base de Datos y Backend en la nube en MonsterASP con variables seguras.
- [x] Desplegar Frontend y verificar conexión con la API en producción HTTPS.
- [x] Habilitar Swagger UI en producción para sustentación.
- [x] Ejecutar suite de regresión completa (v1, v2, v3 y v4).
- [ ] Realizar commit, Pull Request final hacia `main` y etiquetar con `git tag v4`.
