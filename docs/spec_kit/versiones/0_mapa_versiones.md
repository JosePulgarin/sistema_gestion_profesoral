# Mapa de Versiones — Módulo Gestión Profesoral

> Hoja de ruta completa del proyecto de aula *Gestión Profesoral* (ITM).
> Cada versión se especifica y desarrolla ÚNICAMENTE cuando la versión anterior se encuentra formalmente cerrada (commit + tag en Git).
> Este mapa define el rumbo general; la especificación de cada versión detalla sus contratos y alcance.

---

## 1. Estado de las Versiones

| Versión | Alcance y Contenido Técnico | Estado | Especificación | Tag en Git |
|---|---|---|---|---|
| **v1** | **Tablas Maestras sin Claves Foráneas:**<br>CRUD completo de las 5 entidades base independientes (`area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red`) sobre SQL Server (Docker). Borrado lógico estricto (`activo = 1/0`), arquitectura por capas (Controlador → Servicio → Repositorio) y Frontend inicial de administración. | **Cerrada** | [`v1_gestion_profesoral`](v1_gestion_profesoral/2_spec.md) | `v1` |
| **v2** | **Tablas Relacionales con Claves Foráneas:**<br>CRUD de las 11 entidades con dependencias y relaciones jerárquicas (`docente`, `estudios_realizados`, `evaluacion_docente`, `reconocimiento`, `experiecia`, `apoyo_profesoral`, `beca`, `docente_departamento`, `intereses_futuros`, `red_docente`, `estudio_ac`). Validación e integridad referencial (manejo de errores FK con HTTP 400), endpoints con llaves compuestas, Frontend enriquecido con selectores dinámicos (`<select>`) y suite de no regresión sobre V1. Total: **16 tablas operando de punta a punta**. | **Cerrada** | [`v2_tablas_con_fk`](v2_tablas_con_fk/2_spec.md) | `v2` |
| **v3** | **Seguridad y Control de Acceso:**<br>Incorporación de las 3 tablas de usuarios (`usuario`, `rol`, `rol_usuario`), autenticación mediante JSON Web Tokens (JWT), cifrado seguro de contraseñas con BCrypt, middleware de autorización basada en roles (RBAC: `Administrador` y `Consulta`), protección de endpoints con 401/403, Frontend reactivo con pantalla de Login y suite de no regresión acumulativa (v1 + v2). Total: **19 tablas operativas**. | **Cerrada** | [`v3_seguridad_jwt_roles`](v3_seguridad_jwt_roles/2_spec.md) | `v3` |
| **v4** | **Dashboard Analítico, Identidad de Marca y Despliegue Cloud (Entrega Final):**<br>Implementación de 10 endpoints analíticos con consultas multitabla complejas (mínimo 4 tablas por consulta) en ADO.NET puro, Dashboard analítico interactivo con gráficos dinámicos, manual de identidad corporativa (`MANUAL_DE_MARCA.md`) con hoja de tokens de diseño (`marca.css`) y cumplimiento WCAG AA, páginas corporativas públicas (Home, Servicios, Soporte, Contacto, Sobre Nosotros), PWA, despliegue en la nube en MonsterASP (API, frontend y base de datos) y suite de no regresión total (v1-v3). | **Cerrada** | [`v4_dashboard_y_cierre`](v4_dashboard_y_cierre/2_spec.md) | `v4` |

---

## 2. Reglas del Mapa de Versiones

De acuerdo con la [Constitución del Proyecto](../1_constitucion.md) y los principios de **Spec-Driven Development (SDD)**:

1. **Cero Anticipación (YAGNI):** No se implementa ninguna tabla ni funcionalidad de versiones futuras (en la v2 queda estrictamente prohibido introducir login, JWT o tablas de usuario).
2. **Inmutabilidad de Versiones Cerradas:** Una versión cerrada (`v1`) no se reabre ni se modifica en su histórico. Cualquier ajuste o evolución se realiza como parte del alcance de la versión en curso.
3. **No Regresión Obligatoria:** Toda nueva versión debe mantener al 100% el funcionamiento de los endpoints y entidades entregados en las versiones precedentes.
4. **Verificación Continua:** La rama de integración y el repositorio en cualquier instante deben compilar limpiamente (`dotnet build` con 0 errores) y mantener una suite de verificación funcional.
