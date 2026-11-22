# Especificación y Requerimientos — Versión 4 (v4)
## Módulo: Gestión Profesoral

> **Base de Datos:** `gestion_profesoral` (19 tablas: 16 de negocio + 3 de usuarios)  
> **Versión previa cerrada:** `v3` (Autenticación JWT, control de acceso basado en roles, contraseñas hasheadas)  
> **Metodología:** Spec-Driven Development (SDD), Git flow en ramas privadas, cero secretos en repositorio.

---

## 1. Objetivos

### 1.1 Objetivo General
Completar, integrar, publicar y presentar el aplicativo del **Módulo de Gestión Profesoral** como un producto de software terminado, funcional y responsive, dotado de un **dashboard analítico con 10 consultas multitabla complejas**, páginas institucionales respaldadas por un **manual de identidad corporativa**, y desplegado en servidores en la nube con altos estándares de seguridad y trazabilidad.

### 1.2 Objetivos Específicos
1. **Analítica de Negocio (Backend):** Diseñar e implementar **10 endpoints específicos** que ejecuten consultas multitabla involucrando un mínimo de **4 tablas interrelacionadas** cada una, resolviendo preguntas estratégicas sobre el cuerpo docente.
2. **Visualización Interactiva (Frontend):** Construir un **Dashboard analítico** que consuma los 10 endpoints y presente los datos mediante gráficos claros (barras, tortas, líneas, tarjetas KPI).
3. **Identidad Corporativa y Manual de Marca:** Aplicar una identidad visual coherente respaldada por un documento normativo (`MANUAL_DE_MARCA.md` o `.pdf`) y centralizada mediante variables CSS (`marca.css`), garantizando contraste WCAG nivel AA.
4. **Páginas Institucionales y Usabilidad:** Desarrollar las páginas corporativas públicas (Home, Productos/Servicios, Soporte, Contacto, Sobre Nosotros) con diseño 100% responsive (y capacidades PWA de ser viable).
5. **Despliegue Continuo y Seguridad en la Nube:** Publicar el backend (API) y el frontend en plataformas cloud gratuitas, inyectando cadenas de conexión y `JWT_SECRET` exclusivamente mediante variables de entorno del servidor.
6. **Calidad y No Regresión:** Garantizar que la totalidad de los módulos de versiones anteriores (`v1`, `v2`, `v3`) sigan operando sin fallos (regresión total en verde) y etiquetar el cierre formal con el tag `v4`.

---

## 2. Requerimientos Técnicos y Funcionales

### 2.1 Módulo Backend (API REST)
* **Endpoints Específicos:** No se admiten rutas genéricas. Cada consulta multitabla debe tener su propio controlador, servicio y repositorio con tipado estricto y documentación en Swagger/OpenAPI.
* **Profundidad de Relaciones:** Cada una de las 10 consultas debe cruzar como mínimo **4 tablas** relacionales mediante `JOIN` (evitando filtros en memoria del backend).
* **Seguridad:** Los endpoints del dashboard y consultas deben requerir token JWT en el encabezado `Authorization: Bearer <token>`, validando permisos según el rol del usuario.
* **Variables de Entorno:** Cadena de conexión, puerto y secreto JWT deben consumirse vía `process.env` / `os.environ` / `.env`. Prohibido subir secretos al repositorio.

### 2.2 Módulo Frontend (SPA / PWA)
* **Consumo Exclusivo vía API:** El cliente web jamás interactúa directamente con la base de datos.
* **Dashboard Analítico:** Vista dedicada con componentes gráficos (Chart.js, Recharts, ApexCharts u homólogo) que muestre de forma comprensible los indicadores de las 10 consultas.
* **Páginas Corporativas:**
  * **Home (Inicio):** Presentación del sistema y propuesta de valor de la institución.
  * **Productos / Servicios:** Descripción de los módulos y funcionalidades de gestión profesoral.
  * **Sobre Nosotros:** Misión, visión y contexto académico.
  * **Soporte:** Guía de uso, preguntas frecuentes o canales de ayuda.
  * **Contacto:** Formulario funcional de contacto o datos de comunicación institucional.
* **Diseño Responsive:** Adaptabilidad completa a dispositivos móviles, tablets y monitores de escritorio.
* **PWA (Recomendado):** Manifest web (`manifest.json`) e iconos configurados para instalación en pantalla de inicio.

### 2.3 Identidad Corporativa y Manual de Marca
* **Manual de Marca:** Archivo `MANUAL_DE_MARCA.md` o `.pdf` presente en el repositorio.
* **Contenido mínimo obligatorio del manual:**
  1. Logosímbolo y variantes autorizadas.
  2. Paleta cromática con códigos Hexadecimales.
  3. Tipografías institucionales.
  4. Tamaño mínimo y área de reserva del logo.
  5. Usos no permitidos.
* **Implementación con Tokens de Diseño:** Creación obligatoria de `marca.css` (o archivo de variables/tokens del framework). Todo color y tipografía en el aplicativo debe invocar variables (`var(--color-primario)`), jamás valores hexadecimales quemados.
* **Accesibilidad:** Los contrastes de color texto-fondo deben cumplir la pauta WCAG AA (mínimo 4.5:1 para texto normal, 3:1 para texto grande).

### 2.4 Publicación y Despliegue en la Nube
* **API Desplegada:** En servicio gratuito (Render, Railway, Fly.io, etc.).
* **Frontend Desplegado:** En servicio gratuito (Vercel, Netlify, Cloudflare Pages, etc.).
* **Base de Datos:** En la nube (Supabase, Neon, Azure Free, Clever Cloud, etc.).
* **Configuración de Secretos:** Variables configuradas directamente en el panel de administración del proveedor cloud. El archivo `.env` permanece ignorado en Git (`.gitignore`).

---

## 3. Propuesta de las 10 Consultas Multitabla (Módulo Gestión Profesoral)

Para cumplir con la exigencia de **mínimo 4 tablas por consulta**, se plantea la siguiente matriz basada en las 16 tablas del modelo:

| # | Nombre de la Consulta | Tablas Involucradas (Mínimo 4) | Pregunta de Negocio / Propósito Analítico |
|---|---|---|---|
| **1** | **Docentes posgraduados becados por programa** | `docente` + `estudios_realizados` + `beca` + `docente_departamento` + `programa` | Conocer cuántos docentes de cada programa académico han cursado estudios con beca, clasificando por nivel de estudio (Maestría/Doctorado). |
| **2** | **Formación docente por área de conocimiento** | `docente` + `estudios_realizados` + `estudio_ac` + `area_conocimiento` | Analizar la distribución de los títulos de posgrado de los docentes según la gran área y disciplina del conocimiento. |
| **3** | **Rendimiento docente histórico por programa** | `docente` + `evaluacion_docente` + `docente_departamento` + `programa` | Calcular el promedio histórico de calificación docente por facultad, programa académico y período semestral. |
| **4** | **Internacionalización y participación en redes** | `docente` + `red_docente` + `red` + `docente_departamento` + `programa` | Identificar la cobertura internacional de los docentes por país de red académica y programa de adscripción. |
| **5** | **Alineación de intereses de investigación** | `docente` + `intereses_futuros` + `termino_clave` + `linea_investigacion` | Evaluar si las palabras clave de los intereses futuros de los docentes coinciden con su línea de investigación principal. |
| **6** | **Reconocimientos académicos por programa** | `docente` + `reconocimiento` + `docente_departamento` + `programa` | Medir el volumen de distinciones y premios obtenidos según el ámbito (nacional/internacional) y el programa docente. |
| **7** | **Inversión institucional en apoyos profesorales** | `docente` + `estudios_realizados` + `apoyo_profesoral` + `docente_departamento` + `programa` | Monitorear qué docentes y departamentos han recibido financiamiento o apoyo institucional para sus estudios de posgrado. |
| **8** | **Experiencia externa vs. escalafón docente** | `docente` + `experiecia` + `docente_departamento` + `programa` | Contrastar la trayectoria laboral previa de los docentes con su categoría de escalafón institucional en cada programa. |
| **9** | **Científicos y becarios por línea de investigación** | `docente` + `estudios_realizados` + `beca` + `linea_investigacion` | Identificar a los docentes con becas doctorales adscritos a cada línea de investigación y su categoría Minciencias. |
| **10** | **Perfil integral: distinciones vs. evaluación docente** | `docente` + `evaluacion_docente` + `reconocimiento` + `docente_departamento` + `programa` | Correlacionar a los docentes con reconocimientos académicos frente a sus calificaciones de evaluación semestral en sus programas. |

---

## 4. Instrucciones de Implementación (Paso a Paso)

### Fase 1: Especificación Previa (SDD)
1. Crear la carpeta de la versión en el repositorio de la API: `docs/spec_kit/versiones/v4_dashboard_y_cierre/`.
2. Redactar los documentos canónicos de especificación:
   * `2_spec.md`: Descripción funcional del delta v4 (10 consultas, dashboard, páginas, despliegue).
   * `3_plan.md`: Cronograma interno y asignación de tareas por estudiante.
   * `5_data_model.md`: Estructura relacional de las consultas multitabla.
   * `6_contracts.md`: Contratos OpenAPI/JSON de los 10 endpoints nuevos.
   * `7_quickstart.md`: Pasos para levantar la app y probar las consultas.
   * `8_tasks.md`: Lista de tareas desglosadas por estudiante.

### Fase 2: Identidad Corporativa
1. Redactar o adoptar el archivo `MANUAL_DE_MARCA.md`.
2. Configurar la hoja de estilos base (`marca.css`) en el frontend con las variables de colores, fuentes y espaciados.
3. Validar los ratios de contraste de color con las herramientas WCAG.

### Fase 3: Backend — Implementación de Consultas
1. Crear las rutas, controladores, servicios y repositorios específicos para cada una de las 10 consultas en la API.
2. Comprobar que cada query ejecute los `JOIN` relacionales de mínimo 4 tablas eficientemente.
3. Proteger los endpoints mediante el middleware JWT construido en la v3.
4. Documentar los endpoints en Swagger.

### Fase 4: Frontend — Páginas y Dashboard
1. Diseñar e implementar las páginas corporativas públicas (Home, Servicios, Soporte, Contacto, Sobre Nosotros) utilizando `marca.css`.
2. Crear la vista del Dashboard (accesible tras autenticación) con gráficos dinámicos que consuman los endpoints de la API.
3. Aplicar diseño responsive con media queries o utilidades de CSS/Tailwind.

### Fase 5: Despliegue en Servidores Cloud
1. Provisionar la base de datos en la nube y cargar el esquema y datos iniciales.
2. Desplegar la API en un servicio cloud (Render, Railway, etc.), configurando variables de entorno en el panel web.
3. Desplegar el frontend (Vercel, Netlify, etc.) configurando la URL base de la API remota.
4. Probar la aplicación de extremo a extremo en la URL pública.

### Fase 6: Verificación, Regresión y Cierre
1. Ejecutar pruebas de regresión completa:
   * CRUDs de tablas sin FK (v1).
   * CRUDs de tablas con FK y listas desplegables (v2).
   * Flujo de autenticación JWT y roles (v3).
   * 10 consultas, dashboard y páginas corporativas (v4).
2. Revisar que no existan secretos en el historial de Git.
3. Realizar los Pull Requests finales hacia `main`.
4. El encargado del main genera el merge y aplica el tag formal:
   ```bash
   git tag -a v4 -m "Entrega y cierre versión 4: Dashboard, consultas multitabla, marca y despliegue"
   git push origin v4
   ```

---

## 5. Rúbrica y Criterios de Aceptación para el Cierre de la v4

Para que la versión 4 se considere aprobada ("Cumple" 3.0 – 5.0), debe satisfacer:

1. **Dashboard y Consultas Multitabla:** 10 consultas complejas implementadas, cada una involucrando 4 o más tablas, con gráficos interactivos y representativos.
2. **Identidad Corporativa:** Existencia de `MANUAL_DE_MARCA.md` y archivo `marca.css` con variables aplicadas rigurosamente en toda la aplicación; colores con contraste WCAG AA verificado.
3. **Páginas Corporativas:** Home, Productos/Servicios, Soporte, Contacto y Sobre Nosotros implementadas con la marca institucional y adaptabilidad responsive completa.
4. **Publicación en Producción:** Sitio frontend y API publicados en la nube, conectados y 100% operativos, con secretos administrados exclusivamente por variables de entorno.
5. **No Regresión v1-v3:** Los 16 CRUDs, la autenticación, los permisos por rol y el borrado lógico siguen operando de forma impecable.
6. **Disciplina de Git:** Commits descriptivos por estudiante en sus respectivas ramas, integración exclusiva mediante PRs a `main` y tag `v4` registrado.
