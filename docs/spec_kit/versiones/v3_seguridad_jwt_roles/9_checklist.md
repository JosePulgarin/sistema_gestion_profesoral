# Lista de Chequeo y Compuerta 3 — Especificación V3

> **Compuerta 3:** Verificación humana previa al inicio de codificación.  
> Ningún miembro del equipo escribe código de la V3 hasta que todos los puntos de esta lista estén formalmente verificados y aprobados.

---

## 1. Alcance y Delimitación Técnica
- [x] **Módulo de Usuarios Definido:** Se especificaron las 3 tablas del sistema de seguridad (`rol`, `usuario`, `rol_usuario`).
- [x] **Total de 19 Entidades:** Queda establecido que al finalizar la v3 el sistema contará con 19 tablas operativas de extremo a extremo (16 de negocio + 3 de usuarios).
- [x] **Cero Anticipación (YAGNI):** Se excluyen características de la v4 (soporte multi-motor PostgreSQL, factory abstracta) y complejidad no solicitada (2FA, refresh tokens rotativos).
- [x] **2 Roles Fundamentales:** Se establecen estrictamente los roles `Administrador` (control total) y `Consulta` (solo lectura de las 16 entidades de negocio).

---

## 2. Criptografía, Identidad y Secretos
- [x] **Hashing Irreversible con BCrypt:** Toda contraseña se almacena hasheada con `BCrypt.Net-Next` (coste ≥ 11). Queda terminantemente prohibido almacenar texto plano.
- [x] **Autenticación Stateless con JWT:** Tokens firmados mediante HMAC-SHA256 conteniendo claims estándar (`sub`, `name`, `email`, `role`) con expiración de 8 horas.
- [x] **Tolerancia Cero a Secretos en Git:** `JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE` y `DB_CONNECTION_STRING` se configuran mediante variables de entorno. Archivo `.env` ignorado en `.gitignore` y plantilla `.env.example` versionada.

---

## 3. Contratos HTTP y Manejo de Errores de Seguridad
- [x] **Códigos Semánticos de Seguridad:**
  - `401 Unauthorized`: Token no enviado, token vencido/inválido o credenciales erróneas en login.
  - `403 Forbidden`: Token válido pero el rol carece de privilegios (ej. `Consulta` intentando escrituras o ingresando al módulo de usuarios).
  - `422 Unprocessable Entity`: Cuerpos JSON incompletos o malformados.
- [x] **Rutas de Autenticación Específicas:** `POST /api/login` (pública), `GET /api/auth/perfil` (autenticada) y `POST /api/logout` (autenticada).
- [x] **Soporte en Swagger:** Swagger UI configurado para admitir tokens `Bearer` de forma interactiva (botón Authorize).

---

## 4. Frontend y Experiencia de Usuario
- [x] **Pantalla/Modal de Login:** Diseñada para autenticar con `/api/login` y capturar respuestas 401 de forma comprensible.
- [x] **Persistencia y Envío de Token:** El token se almacena en `localStorage` y un interceptor global lo añade en la cabecera `Authorization: Bearer <token>` de cada consulta `fetch`.
- [x] **Botón de Logout:** Limpia el token y el estado del navegador, retornando a la vista de login.
- [x] **Menú Reactivo:** Oculta el módulo de usuarios y los botones de acción (crear, editar, borrar) cuando el usuario tiene rol `Consulta`.

---

## 5. Calidad, Regresión y Git
- [x] **No Regresión de v1 y v2:** Se exige comprobar que las 16 tablas previas respondan con éxito (`200 OK`) al enviar el token Bearer.
- [x] **División de Trabajo por Ramas:** Cada integrante trabaja exclusivamente en su rama personal (`rama-jose`, etc.) integrando a `main` mediante Pull Requests.
- [x] **Evidencia de Commits:** Commits descriptivos, atómicos y frecuentes que demuestran la autoría individual.
