# Guía y Hoja de Ruta — Versión 4: Dashboard Analítico, Identidad de Marca y Despliegue Cloud (Versión Final)

> **Documento de referencia y planificación para la Versión 4 (v4 — Final)** del módulo **Gestión Profesoral** en el marco del proyecto *Aplicación y Servicios Web (ITM)* bajo la metodología **Spec-Driven Development (SDD)**.
> Basado en la especificación [v4_gestion_profesoral.md](v4_gestion_profesoral.md) y adaptado al repositorio existente.

---

## 1. Contexto y Objetivos de la Versión 4

Habiendo concluido exitosamente:
- **v1:** 5 tablas maestras independientes.
- **v2:** 11 tablas relacionales con claves foráneas e integridad referencial (16 tablas de negocio).
- **v3:** 3 tablas de usuarios (`rol`, `usuario`, `rol_usuario`), autenticación JWT, hashing seguro con BCrypt (coste 11), autorización RBAC (`Administrador` vs `Consulta`) y vistas de login/roles (19 tablas operativas en total).

El objetivo central de la **v4 (Versión Final)** es transformar el sistema en un **producto de software terminado, institucional, responsive y desplegado en producción en la nube**, dotado de:
1. **Analítica Avanzada (Backend):** 10 endpoints específicos que ejecuten consultas multitabla involucrando un mínimo de **4 tablas interrelacionadas** cada una con SQL parametrizado y tipado estricto.
2. **Visualización Interactiva (Frontend):** Dashboard analítico con gráficos interactivos (barras, tortas, líneas, tarjetas KPI) accesible tras autenticación JWT.
3. **Identidad Corporativa y Manual de Marca:** Diseño coherente respaldado por [MANUAL_DE_MARCA.md](../docs/MANUAL_DE_MARCA.md) y centralizado en `marca.css` con variables CSS / design tokens y contraste WCAG AA verificado.
4. **Páginas Institucionales Públicas:** Home, Productos/Servicios, Sobre Nosotros, Soporte y Contacto, 100% responsive y con soporte PWA (`manifest.json`).
5. **Despliegue Cloud y Cero Secretos:** Publicación de la API, el Frontend y la Base de Datos en servidores gratuitos en la nube, inyectando variables de entorno seguras.
6. **No Regresión Total:** Las 19 tablas previas y la autenticación RBAC deben seguir funcionando al 100%, cerrando con el tag Git `v4`.

---

## 2. Alineación y Ajustes de los Objetivos con el Repositorio Actual

Al analizar el repositorio actual y compararlo con [v4_gestion_profesoral.md](v4_gestion_profesoral.md), **los objetivos planteados son 100% viables, pertinentes y consistentes con la arquitectura existente**, requiriendo únicamente las siguientes precisiones técnicas:

1. **Stack Tecnológico Consolidado:**
   - **Backend:** C# / ASP.NET Core (.NET 9 / SDK .NET 10).
   - **Acceso a Datos:** ADO.NET puro (`Microsoft.Data.SqlClient`) sin ORM, manteniendo el patrón y convenciones del equipo.
   - **Base de Datos:** SQL Server 2022 (`gestion_profesoral`), utilizando las 16 tablas de negocio para las consultas multitabla.
   - **Frontend:** SPA Vanilla HTML5/CSS3/JavaScript modular servida en `wwwroot/`, enriquecida con **Chart.js** (vía CDN o bundle local) para la renderización de gráficos del dashboard, y `marca.css` para los tokens de marca.
2. **Endpoints Específicos para Analítica:**
   - Se implementarán endpoints dedicados bajo la ruta `/api/analitica/...` con DTOs de salida fuertemente tipados en `Peticiones/Analitica/`.
   - Se protegerán con `[Authorize(Roles = "Administrador,Consulta")]` para que cualquier usuario autenticado pueda consultar el dashboard analítico.
3. **Páginas Corporativas vs. Aplicativo Operativo:**
   - Para mantener una experiencia de usuario fluida sin romper el CRUD de 19 tablas existente, el frontend integrará:
     - **Vistas Públicas:** Home, Servicios, Sobre Nosotros, Soporte, Contacto.
     - **Vista de Gestión (CRUD 19 tablas):** Accesible tras autenticación (administración de entidades y usuarios según rol).
     - **Vista de Dashboard Analítico:** Accesible tras autenticación, con selector dinámico para visualizar las 10 consultas en gráficos interactivos.
4. **Despliegue Cloud (Estrategia recomendada):**
   - **API Backend:** Despliegue en contenedor Docker en **Render**, **Railway** o **Fly.io**.
   - **Base de Datos:** Instancia de SQL Server en la nube (Azure SQL Free Tier, Clever Cloud, o contenedor en Render/Railway con volumen persistente).
   - **Frontend:** Alojado de forma integrada en el Web API (vía `UseStaticFiles` de ASP.NET Core) o desacoplado en **Vercel** / **Netlify** / **Cloudflare Pages**.

---

## 3. Matriz de las 10 Consultas Multitabla (Mínimo 4 Tablas por Consulta)

| # | Endpoint Específico | Tablas Involucradas (≥ 4 tablas) | Tipo de Visualización en Dashboard | Pregunta de Negocio / Propósito Analítico |
|---|---|---|---|---|
| **1** | `GET /api/analitica/docentes-becados-programa` | `docente` + `estudios_realizados` + `beca` + `docente_departamento` + `programa` (5 tablas) | Gráfico de Barras Agrupadas | Docentes con estudios becados por programa académico y nivel de estudio (Maestría/Doctorado). |
| **2** | `GET /api/analitica/formacion-area-conocimiento` | `docente` + `estudios_realizados` + `estudio_ac` + `area_conocimiento` (4 tablas) | Gráfico de Dona / Torta | Distribución de títulos de posgrado según la gran área y disciplina del conocimiento. |
| **3** | `GET /api/analitica/rendimiento-historico-programa` | `docente` + `evaluacion_docente` + `docente_departamento` + `programa` (4 tablas) | Gráfico de Líneas Temporal | Promedio histórico de calificación docente por facultad, programa y período semestral. |
| **4** | `GET /api/analitica/redes-internacionales-programa` | `docente` + `red_docente` + `red` + `docente_departamento` + `programa` (5 tablas) | Gráfico de Barras Horizontales | Cobertura internacional de docentes por país de red académica y programa de adscripción. |
| **5** | `GET /api/analitica/alineacion-intereses-investigacion` | `docente` + `intereses_futuros` + `termino_clave` + `linea_investigacion` (4 tablas) | Gráfico de Radar / Barras | Coincidencia entre términos clave de intereses futuros y líneas de investigación principales. |
| **6** | `GET /api/analitica/reconocimientos-programa` | `docente` + `reconocimiento` + `docente_departamento` + `programa` (4 tablas) | Tarjetas KPI + Barras Apiladas | Volumen de distinciones y premios según ámbito (nacional/internacional) por programa. |
| **7** | `GET /api/analitica/apoyos-profesorales-inversion` | `docente` + `estudios_realizados` + `apoyo_profesoral` + `docente_departamento` + `programa` (5 tablas) | Gráfico de Barras / Pastel | Docentes y departamentos con financiamiento o comisiones de estudio institucionales. |
| **8** | `GET /api/analitica/experiencia-vs-escalafon` | `docente` + `experiecia` + `docente_departamento` + `programa` (4 tablas) | Gráfico de Dispersión / Barras | Años de trayectoria laboral previa vs. escalafón docente (Asistente, Asociado, Titular). |
| **9** | `GET /api/analitica/becarios-linea-investigacion` | `docente` + `estudios_realizados` + `beca` + `linea_investigacion` (4 tablas) | Gráfico de Barras / Tabla Resumen | Docentes becarios clasificados por línea de investigación y categoría Minciencias. |
| **10** | `GET /api/analitica/distinciones-vs-evaluacion` | `docente` + `evaluacion_docente` + `reconocimiento` + `docente_departamento` + `programa` (5 tablas) | Gráfico Mixto (Barras + Línea) | Correlación entre docentes reconocidos y sus calificaciones de evaluación en sus programas. |

---

## 4. Estructura y Componentes de Identidad Corporativa

### 4.1 Documento Canónico: `docs/MANUAL_DE_MARCA.md`
Contendrá:
1. **Esencia de Marca:** Misión, visión, tono comunicacional institucional (ITM - Gestión Profesoral).
2. **Logosímbolo:** Construcción, variantes (positivo, negativo, monocromo) y área de reserva.
3. **Paleta Cromática Institucional (Tokens Hex):**
   - `--color-primario`: Azul institucional ITM (`#0A3A60`).
   - `--color-secundario`: Dorado / Ámbar académico (`#D49B24`).
   - `--color-acento`: Cian tecnológico (`#0084C9`).
   - `--color-fondo`: Superficie limpia (`#F8FAFC`).
   - `--color-superficie`: Blanco puro (`#FFFFFF`).
   - `--color-texto`: Texto principal de alto contraste (`#0F172A`).
   - `--color-texto-muted`: Texto secundario accesible (`#475569`).
4. **Verificación WCAG Nivel AA:** Ratios de contraste ≥ 4.5:1 para texto normal y ≥ 3:1 para titulares.
5. **Tipografías:** Fuentes del sistema con respaldo web estándar (`system-ui`, Inter, Segoe UI).
6. **Usos no permitidos:** Reglas explícitas de distorsión, fondos incompatibles y combinaciones no autorizadas.

### 4.2 Hoja de Estilos de Marca: `ApiGestionProfesoral/wwwroot/css/marca.css`
Toda la aplicación consumirá exclusivamente variables CSS definidas en este archivo. Cero colores quemados en código HTML o scripts.

---

## 5. Páginas Institucionales y Usabilidad

Se organizarán de forma accesible desde la barra de navegación pública:
1. **Home (`/` o `/index.html`):** Portal de bienvenida institucional, métricas destacadas y acceso al sistema.
2. **Productos / Servicios (`/servicios.html` o sección en SPA):** Catálogo de módulos de gestión académica, docencia, investigación y analítica.
3. **Sobre Nosotros (`/nosotros.html` o sección en SPA):** Reseña del ITM, objetivos de la plataforma y acreditación institucional.
4. **Soporte (`/soporte.html` o sección en SPA):** Preguntas frecuentes (FAQ), guías de usuario y canal de reporte de incidencias.
5. **Contacto (`/contacto.html` o sección en SPA):** Formulario de contacto interactivo y canales oficiales.
6. **PWA:** `manifest.json` configurado con `name`, `short_name`, `icons`, `theme_color`, `background_color` y `display: standalone`.

---

## 6. Plan de Ruta de Implementación Paso a Paso

```mermaid
flowchart TD
    subgraph Fase 1: SDD y Especificación
        E1["Crear docs/spec_kit/versiones/v4_dashboard_y_cierre/"]
        E2["Redactar Spec, Plan, Modelos y Contratos OpenAPI"]
        E3["Actualizar 0_mapa_versiones.md"]
    end

    subgraph Fase 2: Identidad de Marca
        M1["Redactar docs/MANUAL_DE_MARCA.md"]
        M2["Crear wwwroot/css/marca.css con Design Tokens"]
        M3["Verificar ratios WCAG AA"]
    end

    subgraph Fase 3: Backend de Analítica
        B1["Crear DTOs en Peticiones/Analitica/"]
        B2["Implementar RepositorioAnaliticaSqlServer (10 queries >= 4 tablas)"]
        B3["Implementar ServicioAnalitica e IServicioAnalitica"]
        B4["Crear AnaliticaController con 10 endpoints protegidos"]
        B5["Registrar DI y verificar Swagger"]
    end

    subgraph Fase 4: Frontend y Dashboard
        F1["Construir Páginas Corporativas públicas (Home, Servicios, Nosotros, Soporte, Contacto)"]
        F2["Construir Vista Dashboard Analítico con Chart.js"]
        F3["Conectar gráficos a los 10 endpoints con Bearer token"]
        F4["Configurar PWA (manifest.json) y Responsive Design"]
    end

    subgraph Fase 5: Despliegue y Regresión
        D1["Provisionar BD SQL Server en la nube"]
        D2["Desplegar API y Frontend con variables de entorno"]
        D3["Ejecutar Suite de Regresión Total (v1, v2, v3, v4)"]
        D4["Merge a main y etiquetar con tag v4"]
    end

    E1 --> E2 --> E3
    E3 --> M1 --> M2 --> M3
    M3 --> B1 --> B2 --> B3 --> B4 --> B5
    B5 --> F1 --> F2 --> F3 --> F4
    F4 --> D1 --> D2 --> D3 --> D4
```

---

## 7. Checklists Diarias para la V4

### Semana 1: Especificación, Marca y Backend de Analítica
- [ ] **Día 1: Especificación Canónica (SDD)**
  - [ ] Crear la carpeta `docs/spec_kit/versiones/v4_dashboard_y_cierre/`.
  - [ ] Redactar `2_spec.md`, `3_plan.md`, `5_data_model.md`, `6_contracts.md`, `7_quickstart.md` y `8_tasks.md`.
  - [ ] Redactar `docs/MANUAL_DE_MARCA.md`.
  - [ ] Crear `ApiGestionProfesoral/wwwroot/css/marca.css` con variables CSS y tokens.
- [ ] **Día 2: Backend — DTOs y Consultas 1 a 5**
  - [ ] Crear los DTOs de salida para las consultas 1 a 5 en `ApiGestionProfesoral/Peticiones/Analitica/`.
  - [ ] Implementar los métodos de consulta multitabla (≥ 4 tablas) en `RepositorioAnaliticaSqlServer.cs`.
  - [ ] Exponer los endpoints en `AnaliticaController.cs` con `[Authorize]`.
- [ ] **Día 3: Backend — Consultas 6 a 10 y Pruebas HTTP**
  - [ ] Crear los DTOs para las consultas 6 a 10.
  - [ ] Implementar las consultas restantes en el repositorio y servicio.
  - [ ] Añadir las pruebas de las 10 consultas a `ApiGestionProfesoral.http`.
  - [ ] Verificar Swagger UI con autorización Bearer.

### Semana 2: Frontend, Dashboard, Páginas y Despliegue
- [ ] **Día 4: Páginas Institucionales Públicas**
  - [ ] Desarrollar las vistas Home, Productos/Servicios, Sobre Nosotros, Soporte y Contacto.
  - [ ] Aplicar diseño 100% responsive con `marca.css`.
  - [ ] Integrar `manifest.json` para soporte PWA.
- [ ] **Día 5: Dashboard Analítico Interactivo**
  - [ ] Integrar librería de gráficos (Chart.js) en el frontend.
  - [ ] Construir componentes gráficos para las 10 consultas multitabla.
  - [ ] Conectar las llamadas con `authFetch` inyectando el token JWT.
- [ ] **Día 6: Despliegue en la Nube y Regresión**
  - [ ] Desplegar base de datos y API en proveedor cloud gratuito (Render / Railway).
  - [ ] Configurar variables de entorno remotas (`DB_CONNECTION_STRING`, `JWT_SECRET`, etc.).
  - [ ] Ejecutar regresión completa (CRUDs v1, v2, v3 y analítica v4).
  - [ ] Abrir Pull Request a `main`, aprobar y crear el tag formal:
    ```bash
    git tag -a v4 -m "Entrega y cierre versión 4: Dashboard analítico, 10 consultas multitabla, manual de marca y despliegue cloud"
    git push origin v4
    ```

---

> [!TIP]
> **Punto de inicio inmediato:** Comenzar ejecutando la **Fase 1 (SDD)** creando la carpeta `docs/spec_kit/versiones/v4_dashboard_y_cierre/` y el archivo `docs/MANUAL_DE_MARCA.md`.
