# Investigación y Registro de Decisiones de Arquitectura (ADR) — V3

> **Módulo:** Gestión Profesoral  
> **Propósito:** Justificar formalmente las decisiones técnicas de seguridad, autenticación, criptografía y RBAC para la Versión 3.  

---

## ADR-01: Selección del Algoritmo de Hashing de Contraseñas (BCrypt)

* **Contexto:** La rúbrica del proyecto y los principios de seguridad exigen que ninguna contraseña se almacene en texto plano ni con funciones de hash débiles (MD5 o SHA-1) o sin sal.
* **Alternativas:**
  1. *SHA-256 / SHA-512 simple:* Extremadamente rápido, lo cual lo hace vulnerable a ataques de diccionario y rainbow tables mediante GPUs modernas.
  2. *PBKDF2 (`Rfc2898DeriveBytes`):* Estándar nativo de .NET, pero requiere mayor configuración manual para empaquetar la sal, iteraciones y hash.
  3. *BCrypt (`BCrypt.Net-Next`):* Algoritmo de hashing adaptativo basado en Blowfish. Genera una sal criptográfica de 128 bits automáticamente y la empaqueta en el formato modular estándar `$2a$11$...`.
* **Decisión:** Utilizar **`BCrypt.Net-Next`** con factor de coste de trabajo (work factor) **`11`**.
* **Justificación:** Un coste de 11 toma aproximadamente ~200-300 ms por verificación, equilibrando una excelente experiencia de usuario con una barrera casi infranqueable frente a ataques de fuerza bruta offline.

---

## ADR-02: Mecanismo de Autenticación Stateless mediante JWT (JSON Web Tokens)

* **Contexto:** La API REST debe autenticar usuarios de manera desacoplada del frontend web, permitiendo la escalabilidad horizontal y el consumo desde cualquier cliente HTTP.
* **Alternativas:**
  1. *Sesiones basadas en Cookies / Estado en Servidor:* Requiere almacenar estado de sesión en memoria o Redis en el backend.
  2. *Tokens de Acceso JWT (RFC 7519):* Tokens firmados criptográficamente que contienen los claims del usuario, validados de forma autónoma por la API en cada petición.
* **Decisión:** Implementar autenticación basada en **JWT** utilizando el paquete oficial `Microsoft.AspNetCore.Authentication.JwtBearer` con algoritmo de firma **`HmacSha256`**.
* **Justificación:** Cumple con la arquitectura sin estado (stateless) de REST, evita almacenamiento de sesión en servidor, y permite que el cliente adjunte el token en la cabecera `Authorization: Bearer <token>`.

---

## ADR-03: Estructura de Claims y Validación de Roles en ASP.NET Core

* **Contexto:** El middleware de autorización de ASP.NET Core (`[Authorize(Roles = "...")]`) debe reconocer de forma nativa los roles asignados al usuario en el token JWT.
* **Alternativas:**
  1. Claims personalizados (ej. `"rol": "Administrador"`) requiriendo mapeadores customizados en el pipeline.
  2. Uso de claims estándar `System.Security.Claims`:
     * `ClaimTypes.NameIdentifier` (`sub`): ID numérico del usuario.
     * `ClaimTypes.Name` (`name`): Username.
     * `ClaimTypes.Email` (`email`): Correo institucional.
     * `ClaimTypes.Role` (`role`): Roles asignados.
* **Decisión:** Emitir los claims utilizando `ClaimTypes.Role` (o claim `"role"` estándar JWT). ASP.NET Core lee estos claims y evalúa automáticamente las políticas de atributos como `[Authorize(Roles = "Administrador")]`.
* **Justificación:** Integración nativa con la infraestructura de seguridad de .NET sin sobrecargas de código ni librerías de terceros adicionales.

---

## ADR-04: Tiempo de Expiración del Token y Principio YAGNI

* **Contexto:** Se debe definir la caducidad del token para limitar la ventana de riesgo ante un eventual robo de credencial.
* **Alternativas:**
  1. *Tokens de muy corta duración (15 min) + Refresh Tokens:* Requiere persistir refresh tokens en base de datos, implementar endpoints de renovación y lógica de rotación en el frontend.
  2. *Tokens de duración intermedia (8 horas):* Cubre una jornada académica/laboral típica sin obligar al usuario a re-autenticarse constantemente durante pruebas y sustentación.
* **Decisión:** Configurar la expiración del token JWT en **8 horas** con `ClockSkew = TimeSpan.Zero` para validación exacta.
* **Justificación:** Satisface plenamente los requerimientos de la rúbrica y sustentación sin incurrir en la sobrecomplejidad de refresh tokens, respetando el principio YAGNI de la Constitución.

---

## ADR-05: Almacenamiento del Token en el Cliente

* **Contexto:** El frontend debe conservar el token tras el login para enviarlo en las consultas subsiguientes sin perder la sesión al recargar la página.
* **Alternativas:**
  1. *Cookies `HttpOnly`:* Requiere configuración de dominios, encabezados SameSite y protección CSRF.
  2. *`localStorage`:* Accesible directamente por el script del cliente para adjuntarlo en la cabecera `Authorization: Bearer <token>`.
* **Decisión:** Almacenar el token en **`localStorage`** del navegador bajo la clave `token_jwt_gestion_profesoral`.
* **Justificación:** Es el estándar para SPAs sencillas de aula, facilita la visualización y depuración durante la sustentación, y permite un borrado inmediato al ejecutar Logout.

---

## ADR-06: Gestión de Secretos y Parámetros de Entorno

* **Contexto:** La Constitución establece tolerancia cero a credenciales o secretos en Git.
* **Decisión:** Centralizar todas las configuraciones críticas en variables de entorno leídas mediante `DotNetEnv`:
  * `DB_CONNECTION_STRING`
  * `JWT_SECRET` (mínimo 32 caracteres para HMAC-SHA256)
  * `JWT_ISSUER`
  * `JWT_AUDIENCE`
* **Justificación:** Archivo `.env` estrictamente ignorado por `.gitignore`, y `.env.example` público con valores de plantilla seguros para desarrollo.
