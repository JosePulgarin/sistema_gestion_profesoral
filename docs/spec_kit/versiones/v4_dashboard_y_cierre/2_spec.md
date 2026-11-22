# Especificación Versión 4 (v4): Dashboard Analítico, Identidad de Marca y Despliegue Cloud (Entrega Final)

> **Módulo:** Gestión Profesoral  
> **Estado:** En curso  
> **Metodología:** Spec-Driven Development (SDD)  
> **Referencia:** `docs/v4_gestion_profesoral.md` y `docs/GUIA_V4.md`  

---

## 1. Propósito de la Versión Final

La Versión 4 (v4) culmina el desarrollo del sistema de **Gestión Profesoral**, consolidándolo como una solución integral, accesible y en producción en la nube. Partiendo del dominio completo de 19 tablas y la seguridad JWT/RBAC de la v3, esta versión añade:

1. **Dashboard Analítico:** 10 consultas multitabla complejas que involucran un mínimo de 4 tablas relacionales cada una, orientadas a resolver interrogantes clave de gestión y calidad académica.
2. **Identidad Corporativa y Manual de Marca:** Estandarización visual con `MANUAL_DE_MARCA.md` y variables CSS en `marca.css`, asegurando contraste WCAG Nivel AA.
3. **Páginas Institucionales Públicas:** Home, Productos/Servicios, Sobre Nosotros, Soporte y Contacto con diseño adaptable a móviles (Responsive) y soporte PWA.
4. **Despliegue Continuo en la Nube:** Publicación de API, Frontend y Base de Datos con configuración segura de secretos mediante variables de entorno.
5. **No Regresión Total:** Verificación de las 19 tablas previas y cierre formal con el tag `v4`.

---

## 2. Alcance Funcional

### 2.1 Backend: 10 Consultas Multitabla (≥ 4 tablas)
- Endpoints específicos bajo `/api/analitica/...`.
- Consultas optimizadas con ADO.NET (`Microsoft.Data.SqlClient`) y SQL parametrizado.
- Protegidos con token JWT Bearer (`[Authorize(Roles = "Administrador,Consulta")]`).
- Documentación completa en Swagger UI.

### 2.2 Frontend: Dashboard y Visualización Interactiva
- Gráficos interactivos mediante Chart.js (barras, tortas, líneas, tarjetas KPI).
- Consumo desacoplado a través de `authFetch` con token JWT.
- Vistas corporativas públicas accesibles sin autenticación obligatoria.

### 2.3 Manual de Marca y Tokens CSS
- `docs/MANUAL_DE_MARCA.md` con paleta oficial, tipografía, logos y reglas de uso.
- `marca.css` centralizando los tokens mediante variables CSS (`var(--color-primario)`, etc.).
- Verificación de contraste accesible WCAG AA (≥ 4.5:1).

### 2.4 Despliegue en la Nube
- API REST publicada en proveedor cloud gratuito (Render / Railway).
- Base de datos relacional en la nube.
- Frontend publicado y conectado a la URL pública de la API.
