# Contratos de API Versión 3 (v3): Autenticación, JWT y RBAC

> **Módulo:** Gestión Profesoral  
> **Convención:** Formato JSON estricto con nombres de propiedades en `snake_case`.  
> **Lead de Autenticación & JWT:** Jose Manuel Pulgarin (Integrante 1)  

---

## 1. Estándar de Seguridad y Cabeceras HTTP

A partir de la Versión 3, todos los endpoints de la API quedan clasificados según su nivel de acceso:

1. **Endpoints Públicos:** No requieren cabecera de autorización (ej. `POST /api/login`, swagger, landing).
2. **Endpoints Autenticados Generales:** Requieren la presencia de un token JWT válido y vigente emitido por el sistema en la cabecera:
   ```http
   Authorization: Bearer <token_jwt>
   ```
3. **Endpoints Restringidos por Rol (RBAC):**
   * Si la petición carece del encabezado `Authorization` o el token es inválido/expirado → **`401 Unauthorized`**.
   * Si el token es válido pero el rol del usuario no cuenta con el permiso requerido → **`403 Forbidden`**.

### Formato de Errores Semánticos de Seguridad:

* **Error 401 (Credenciales o Token no válido):**
  ```json
  {
    "estado": 401,
    "mensaje": "Credenciales inválidas o token no autorizado."
  }
  ```

* **Error 403 (Permiso denegado por rol):**
  ```json
  {
    "estado": 403,
    "mensaje": "Acceso denegado: su rol no tiene los privilegios necesarios para ejecutar esta acción."
  }
  ```

* **Error 422 (Datos incompletos o malformados):**
  ```json
  {
    "estado": 422,
    "mensaje": "Datos inválidos.",
    "errores": [
      "El campo username es obligatorio.",
      "El campo password es obligatorio."
    ]
  }
  ```

---

## 2. Contratos del Módulo de Autenticación (`AuthController`)

### 2.1 `POST /api/login` (Autenticación e Inicio de Sesión)

* **Visibilidad:** Público (no exige token).
* **Descripción:** Valida el nombre de usuario y la contraseña contra el hash BCrypt de la base de datos (`usuario`). Si es correcto, emite un token JWT firmado mediante HMAC-SHA256 con los claims correspondientes.

#### Petición (Request Body):
```json
{
  "username": "admin",
  "password": "PasswordSegura123!"
}
```

#### Respuestas:

* **`200 OK` (Inicio de sesión exitoso):**
  ```json
  {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiracion": "2026-11-10T05:30:00Z",
    "usuario": {
      "id": 1,
      "username": "admin",
      "email": "admin@itm.edu.co",
      "nombre_completo": "Administrador Principal",
      "roles": [
        "Administrador"
      ]
    }
  }
  ```

* **`401 Unauthorized` (Credenciales erróneas o usuario inactivo):**
  ```json
  {
    "estado": 401,
    "mensaje": "Credenciales inválidas."
  }
  ```

* **`422 Unprocessable Entity` (Campos faltantes o vacíos):**
  ```json
  {
    "estado": 422,
    "mensaje": "Datos inválidos.",
    "errores": [
      "El campo username es obligatorio.",
      "El campo password es obligatorio."
    ]
  }
  ```

---

### 2.2 `GET /api/auth/perfil` (Perfil de Usuario Autenticado)

* **Visibilidad:** Autenticado (Cualquier usuario con token válido: `Administrador` o `Consulta`).
* **Cabecera requerida:** `Authorization: Bearer <token>`
* **Descripción:** Lee los claims incrustados en el token JWT del usuario activo (`sub`, `name`, `email`, `role`) y retorna la información de la sesión.

#### Respuestas:

* **`200 OK`:**
  ```json
  {
    "id": 1,
    "username": "admin",
    "email": "admin@itm.edu.co",
    "nombre_completo": "Administrador Principal",
    "roles": [
      "Administrador"
    ]
  }
  ```

* **`401 Unauthorized` (Token faltante o expirado):**
  ```json
  {
    "estado": 401,
    "mensaje": "Token no provisto o inválido."
  }
  ```

---

### 2.3 `POST /api/logout` (Cierre de Sesión)

* **Visibilidad:** Autenticado.
* **Cabecera requerida:** `Authorization: Bearer <token>`
* **Descripción:** Confirma el cierre de sesión a nivel de API. El cliente (Frontend) procede inmediatamente a eliminar el token de `localStorage`.

#### Respuestas:

* **`200 OK`:**
  ```json
  {
    "estado": 200,
    "mensaje": "Sesión finalizada exitosamente."
  }
  ```

* **`401 Unauthorized`:**
  ```json
  {
    "estado": 401,
    "mensaje": "Token no provisto o inválido."
  }
  ```

---

## 3. Contratos de Protección sobre las 16 Tablas de Negocio (v1 + v2)

Todas las 16 tablas existentes adoptan el siguiente esquema de seguridad:

| Verbo | Ruta | Rol `Administrador` | Rol `Consulta` | Sin Token |
|---|---|:---:|:---:|:---:|
| `GET` | `/api/{entidad}` | `200 OK` | `200 OK` | `401 Unauthorized` |
| `GET` | `/api/{entidad}/{id}` | `200 OK` / `404` | `200 OK` / `404` | `401 Unauthorized` |
| `POST` | `/api/{entidad}` | `201 Created` / `422` | **`403 Forbidden`** | `401 Unauthorized` |
| `PUT` | `/api/{entidad}/{id}` | `200 OK` / `404` | **`403 Forbidden`** | `401 Unauthorized` |
| `PATCH` | `/api/{entidad}/{id}` | `200 OK` / `404` | **`403 Forbidden`** | `401 Unauthorized` |
| `DELETE` | `/api/{entidad}/{id}` | `204 No Content` | **`403 Forbidden`** | `401 Unauthorized` |

*Ejemplo de respuesta al intentar un POST con rol Consulta:*
```http
HTTP/1.1 403 Forbidden
Content-Type: application/json

{
  "estado": 403,
  "mensaje": "Acceso denegado: el rol 'Consulta' no tiene permisos de modificación."
}
```

---

## 4. Contratos de Referencia para el Módulo de Usuarios (`/api/usuario` y `/api/rol`)

* **Visibilidad:** Exclusivo para rol `Administrador` (`[Authorize(Roles = "Administrador")]`).
* **Acceso denegado para rol `Consulta`:** Retorna inmediatamente **`403 Forbidden`**.

### 4.1 `/api/usuario`
* `GET /api/usuario` → `200 OK` (listado con roles asociados).
* `GET /api/usuario/{id}` → `200 OK` o `404 Not Found`.
* `POST /api/usuario` → `201 Created` con hash BCrypt automático.
  ```json
  {
    "username": "nuevo_usuario",
    "password": "PasswordSegura123!",
    "email": "nuevo@itm.edu.co",
    "nombre_completo": "Juan Pérez",
    "rol_id": 2
  }
  ```
* `PUT /api/usuario/{id}` → `200 OK` o `404 Not Found`.
* `DELETE /api/usuario/{id}` → `204 No Content` (borrado lógico: `activo = 0`).

### 4.2 `/api/usuario/{id}/roles`
* `GET /api/usuario/{id}/roles` → `200 OK` con listado de roles del usuario.
* `POST /api/usuario/{id}/roles/{rolId}` → `201 Created` (asigna rol en `rol_usuario`).
* `DELETE /api/usuario/{id}/roles/{rolId}` → `204 No Content` (remueve rol de `rol_usuario`).
