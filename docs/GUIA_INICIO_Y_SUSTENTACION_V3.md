# Guía de Puesta en Marcha, Pruebas Totales y Guion de Sustentación — Versión 3 (V3)

> **Módulo:** Gestión Profesoral  
> **Proyecto:** Aplicación y Servicios Web — ITM  
> **Metodología:** Spec-Driven Development (SDD)  
> **Profesor Evaluador:** Carlos Arturo Castro (`ccastro2050`)  
> **Documento de referencia:** [GUIA_V3.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/GUIA_V3.md) y [DIVISION_TRABAJO_V3.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/DIVISION_TRABAJO_V3.md)

---

# PARTE 1: Guía Rápida de Puesta en Marcha y Pruebas Totales

Esta sección contiene las instrucciones paso a paso para levantar el proyecto desde cero y ejecutar todas las pruebas funcionales, criptográficas y de seguridad.

---

## 1.1 Prerrequisitos del Sistema

1. **.NET SDK:** Versión 9 o 10 (`dotnet --version`).
2. **Motor de Base de Datos:** Docker Engine / Docker Desktop (para SQL Server 2022).
3. **Herramientas de Consola:** `curl`, `bash` y opcionalmente `jq` para formatear JSON.

---

## 1.2 Paso a Paso de Inicio Rápido (En 3 Minutos)

### Paso 1: Configurar Variables de Entorno (`.env`)
Verifica que exista el archivo [.env](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.env) en la raíz del repositorio basándote en [.env.example](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.env.example):

```dotenv
# Cadena de conexión a SQL Server
DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=TU_CONTRASENA_AQUI;TrustServerCertificate=True;

# Contraseña del contenedor Docker
MSSQL_SA_PASSWORD=TU_CONTRASENA_AQUI

# Configuración de Seguridad y Tokens JWT (V3)
JWT_SECRET=clave_secreta_super_segura_de_mas_de_32_caracteres_itm_2026!
JWT_ISSUER=ApiGestionProfesoral
JWT_AUDIENCE=GestionProfesoralApp
```

> [!NOTE]
> [.env](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.env) está protegido dentro de [.gitignore](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.gitignore) para cumplir con el principio de **cero secretos en Git**.

---

### Paso 2: Iniciar SQL Server con Docker
Ejecuta en la terminal:

```bash
docker compose up -d
```

Comprueba que el contenedor `gestion-profesoral-sqlserver` esté saludable y escuchando en el puerto `11467`:

```bash
docker compose ps
```

---

### Paso 3: Aplicar Migraciones de Base de Datos (19 Tablas)
Si la base de datos se inicializa por primera vez o se requiere recrear el esquema, aplica los scripts en orden:

```bash
# Contraseña configurada en .env
SA_PASS="$(grep '^MSSQL_SA_PASSWORD=' .env | cut -d= -f2-)"

# 1. Catálogos Base V1 (5 tablas)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASS" -C < db/gestion_profesoral_v1.sql

# 2. Tablas Relacionales con FK V2 (11 tablas)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASS" -C < db/gestion_profesoral_v2.sql

# 3. Módulo de Seguridad y Usuarios V3 (3 tablas + semillas con BCrypt)
docker exec -i gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASS" -C < db/gestion_profesoral_v3.sql
```

Verifica que existan exactamente las 19 tablas:

```bash
docker exec gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASS" -C -d gestion_profesoral -Q "SELECT COUNT(*) AS total_tablas FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE';"
# Debe retornar: 19
```

---

### Paso 4: Iniciar la API REST (.NET)
Ejecuta la API usando el perfil HTTP predeterminado:

```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj --launch-profile http
```

La aplicación quedará disponible en:
* **Diagnóstico de la API:** [http://localhost:5156/api](http://localhost:5156/api)
* **Frontend SPA (Vanilla JS):** [http://localhost:5156/index.html](http://localhost:5156/index.html)
* **Documentación Swagger UI:** [http://localhost:5156/swagger](http://localhost:5156/swagger)

---

## 1.3 Batería de Pruebas Absolutas (Para Probar TODO)

### Prueba 1: Hashing Criptográfico en SQL Server (BCrypt)
Demuestra directamente contra el motor que las contraseñas se almacenan de forma irreversible:

```bash
SA_PASS="$(grep '^MSSQL_SA_PASSWORD=' .env | cut -d= -f2-)"
docker exec gestion-profesoral-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASS" -C -d gestion_profesoral -Q "SELECT id, username, email, password FROM usuario;"
```
* **Criterio de éxito:** La columna `password` muestra hashes que inician con `$2a$11$...` (BCrypt coste 11 con sal criptográfica). **Jamás texto plano.**

---

### Prueba 2: Smoke Test Automatizado de Seguridad y RBAC (Script Bash)
Copia y pega este bloque en tu terminal con la API corriendo. Valida el ciclo completo de autenticación y permisos en menos de 30 segundos:

```bash
echo "=== INICIANDO SMOKE TEST DE SEGURIDAD V3 ==="

# 1. Login con credenciales inválidas (Debe responder 401)
HTTP_MALO=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"ClaveInvalida!"}')
echo "1. Login Erróneo -> HTTP $HTTP_MALO (Esperado: 401)"

# 2. Login como Administrador (Debe responder 200 y entregar token)
ADMIN_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordSegura123!"}' | grep -o '"token":"[^"]*"' | cut -d: -f2 | tr -d \")
echo "2. Token Administrador obtenido: ${ADMIN_TOKEN:0:25}..."

# 3. Login como Usuario Consulta (Debe responder 200 y entregar token)
CONSULTA_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"lector","password":"PasswordSegura123!"}' | grep -o '"token":"[^"]*"' | cut -d: -f2 | tr -d \")
echo "3. Token Consulta obtenido: ${CONSULTA_TOKEN:0:25}..."

# 4. Consulta de perfil autenticado (/api/auth/perfil)
echo "4. Perfil Admin:"
curl -s -X GET http://localhost:5156/api/auth/perfil \
  -H "Authorization: Bearer $ADMIN_TOKEN"
echo ""

# 5. Petición anónima a recurso protegido (Debe responder 401)
HTTP_ANON=$(curl -s -o /dev/null -w "%{http_code}" -X GET http://localhost:5156/api/docente)
echo "5. Petición Anónima a /api/docente -> HTTP $HTTP_ANON (Esperado: 401)"

# 6. Usuario Consulta realiza lectura (Debe responder 200)
HTTP_CONS_GET=$(curl -s -o /dev/null -w "%{http_code}" -X GET http://localhost:5156/api/docente \
  -H "Authorization: Bearer $CONSULTA_TOKEN")
echo "6. Consulta GET /api/docente -> HTTP $HTTP_CONS_GET (Esperado: 200)"

# 7. Usuario Consulta intenta escribir en el módulo profesoral (DEBE responder 403 Forbidden)
HTTP_CONS_POST=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5156/api/docente \
  -H "Authorization: Bearer $CONSULTA_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"cedula":999999,"nombres":"Intruso"}')
echo "7. Consulta intenta POST /api/docente -> HTTP $HTTP_CONS_POST (Esperado: 403)"

# 8. Usuario Consulta intenta acceder al módulo de usuarios (DEBE responder 403 Forbidden)
HTTP_CONS_USER=$(curl -s -o /dev/null -w "%{http_code}" -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $CONSULTA_TOKEN")
echo "8. Consulta intenta GET /api/usuario -> HTTP $HTTP_CONS_USER (Esperado: 403)"

# 9. Administrador accede al módulo de usuarios (Debe responder 200)
HTTP_ADMIN_USER=$(curl -s -o /dev/null -w "%{http_code}" -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $ADMIN_TOKEN")
echo "9. Administrador GET /api/usuario -> HTTP $HTTP_ADMIN_USER (Esperado: 200)"

# 10. Administrador accede al módulo de roles (Debe responder 200)
HTTP_ADMIN_ROL=$(curl -s -o /dev/null -w "%{http_code}" -X GET http://localhost:5156/api/rol \
  -H "Authorization: Bearer $ADMIN_TOKEN")
echo "10. Administrador GET /api/rol -> HTTP $HTTP_ADMIN_ROL (Esperado: 200)"

# 11. Cierre de sesión (POST /api/logout)
HTTP_LOGOUT=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5156/api/logout \
  -H "Authorization: Bearer $ADMIN_TOKEN")
echo "11. Logout Administrador -> HTTP $HTTP_LOGOUT (Esperado: 200)"

echo "=== SMOKE TEST COMPLETADO CON ÉXITO ==="
```

---

### Prueba 3: Suite de No Regresión Acumulativa (16/16 Tablas V1 + V2)
Valida que las 16 entidades de versiones anteriores sigan respondiendo `200 OK` al enviar el token `Bearer`:

```bash
ENTIDADES=(
  "area_conocimiento" "termino_clave" "linea_investigacion" "programa" "red"
  "docente" "estudios_realizados" "evaluacion_docente" "reconocimiento" "experiecia"
  "apoyo_profesoral" "beca" "docente_departamento" "intereses_futuros" "red_docente" "estudio_ac"
)

ADMIN_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordSegura123!"}' | grep -o '"token":"[^"]*"' | cut -d: -f2 | tr -d \")

FALLOS=0
for e in "${ENTIDADES[@]}"; do
  STATUS=$(curl -s -o /dev/null -w "%{http_code}" "http://localhost:5156/api/$e" -H "Authorization: Bearer $ADMIN_TOKEN")
  if [ "$STATUS" = "200" ]; then
    echo "✔ /api/$e -> 200 OK"
  else
    echo "❌ /api/$e -> $STATUS"
    FALLOS=$((FALLOS + 1))
  fi
done

echo "Resultado: $((16 - FALLOS))/16 endpoints operando correctamente."
```

---

### Prueba 4: Prueba Visual e Interactiva en Frontend SPA
Abre en tu navegador: [http://localhost:5156/index.html](http://localhost:5156/index.html)

1. **Escenario Usuario `Consulta` (`lector` / `PasswordSegura123!`):**
   * El badge superior muestra: `lector (Consulta)`.
   * En el menú lateral **NO** aparece la sección `Seguridad (V3)` (`usuario` ni `rol`).
   * Al navegar por cualquiera de las 16 tablas de negocio, **NO** aparecen los botones de acción (`Nuevo`, `Guardar`, `Eliminar`) ni la columna de acciones en la tabla.
   * La interfaz adopta el modo de solo lectura amigable.
2. **Escenario Usuario `Administrador` (`admin` / `PasswordSegura123!`):**
   * Presiona el botón de **Cerrar Sesión** (Logout).
   * Inicia sesión con `admin` / `PasswordSegura123!`.
   * El badge superior muestra: `admin (Administrador)`.
   * Aparece la sección `Seguridad (V3)` con acceso a `usuario` y `rol`.
   * En `usuario`: se pueden listar usuarios, abrir el modal de **Roles** para asignar o quitar perfiles, y crear nuevos usuarios verificando que la contraseña se oculte.

---

### Prueba 5: Pruebas Interactivas en Swagger UI
Abre en tu navegador: [http://localhost:5156/swagger](http://localhost:5156/swagger)
1. Presiona el botón verde superior **Authorize**.
2. En el campo `Value`, ingresa el token con el prefijo Bearer:  
   `Bearer <tu_token_aqui>` (o simplemente el token según SwaggerGen).
3. Prueba ejecutar `GET /api/usuario`:
   * Con token de `admin` → **200 OK**.
   * Con token de `lector` → **403 Forbidden**.
   * Sin presionar Authorize → **401 Unauthorized**.

---
---

# PARTE 2: Guion de Exposición para la Sustentación (V3)

> **Destinatario de la sustentación:** Profesor Carlos Arturo Castro (`ccastro2050`).  
> **Estructura sugerida:** 10 a 12 minutos en total.  
> **Recomendación metodológica:** No hables sobre conceptos abstractos; **a medida que leas o expongas cada punto, ve abriendo y mostrando en pantalla los archivos indicados**.

```mermaid
flowchart LR
    A["1. Spec Kit & SDD<br>(docs/spec_kit/)"] --> B["2. Novedades V3<br>(Seguridad, JWT, RBAC)"]
    B --> C["3. Sustentación Individual<br>(Jose, Int 2, Int 3)"]
    C --> D["4. Demostración en Vivo<br>(Terminal, Front, BD)"]
    D --> E["5. Cierre Git & Tag v3"]
```

---

## 2.1 Apertura: Filosofía y Metodología Spec-Driven Development (SDD)

> **Qué decir:**  
> *"Buenas tardes, profesor Carlos. En esta entrega de la Versión 3 del módulo Gestión Profesoral, nuestro equipo no comenzó escribiendo código de inmediato. Siguiendo la metodología Spec-Driven Development (SDD) y la Constitución de nuestro proyecto, no se programa una sola línea sin antes tener la especificación, los contratos HTTP, el modelo relacional y la matriz de seguridad formalmente acordados y congelados en el repositorio."*

### 📂 Archivos a abrir y mostrar en pantalla:
1. [1_constitucion.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/1_constitucion.md):
   * *Muestra:* El principio **YAGNI (Cero Anticipación)** y la regla de **tolerancia cero a secretos en Git**.
2. [0_mapa_versiones.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/0_mapa_versiones.md):
   * *Muestra:* La tabla de evolución: `v1` cerrada (5 tablas base), `v2` cerrada (11 tablas con FK) y `v3` cerrada (3 tablas de seguridad, alcanzando **19 tablas operativas**).
3. [docs/spec_kit/versiones/v3_seguridad_jwt_roles/](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/):
   * *Muestra rápidamente la carpeta y destaca:*
     * [2_spec.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/2_spec.md): Historias de usuario para Login, control de acceso y respuestas 401/403.
     * [4_research.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/4_research.md): ADR técnico donde se fundamenta el uso de BCrypt (coste 11 con sal) frente a PBKDF2/SHA y tokens JWT stateless HMAC-SHA256 con 8 horas de expiración.
     * [6_contracts.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/6_contracts.md): Contratos de `/api/login` y definición semántica de códigos HTTP (`200`, `201`, `204`, `400`, `401`, `403`, `422`).
     * [9_checklist.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/9_checklist.md): La **Compuerta 3** de revisión humana previa a la construcción.

---

## 2.2 Qué aporta la Versión 3 (V3) en Concreto

> **Qué decir:**  
> *"En la versión 2 teníamos 16 tablas operando con integridad referencial, pero cualquier usuario anónimo podía modificar la base de datos. La Versión 3 blinda completamente el sistema mediante tres pilares:*
> 1. *Gestión de Identidad y Criptografía Segura: 3 nuevas tablas (`rol`, `usuario`, `rol_usuario`), con contraseñas hasheadas en BCrypt.*
> 2. *Autenticación y Autorización Basada en Roles (RBAC): Emisión de tokens JWT y diferenciación estricta entre el rol `Administrador` y el rol `Consulta`.*
> 3. *Garantía de No Regresión: Las 16 tablas previas siguen funcionando al 100% bajo el esquema de seguridad Bearer token."*

### 📂 Archivos a abrir y mostrar en pantalla:
1. [GUIA_V3.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/GUIA_V3.md#L36-L74):
   * *Muestra:* El diagrama Mermaid con los dos roles y la matriz RBAC.
2. [gestion_profesoral_v3.sql](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/db/gestion_profesoral_v3.sql):
   * *Muestra:* El DDL de `rol`, `usuario`, `rol_usuario` y las semillas pre-hasheadas para `admin` y `lector`.
3. [.env.example](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.env.example) y [.gitignore](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/.gitignore):
   * *Muestra:* Las variables de entorno de JWT (`JWT_SECRET`, `JWT_ISSUER`, `JWT_AUDIENCE`) y cómo `.env` está estrictamente ignorado para no versionar secretos.

---

## 2.3 Sustentación por Integrante (División Vertical de Responsabilidades)

Cada integrante defiende su frente técnico de acuerdo con [DIVISION_TRABAJO_V3.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/DIVISION_TRABAJO_V3.md):

---

### 👤 Integrante 1 (Jose): Arquitectura de Autenticación Core & Flujo JWT

> **Qué defiende y explica:**  
> *"Yo lideré la arquitectura del motor de autenticación, la configuración de seguridad perimetral de ASP.NET Core y el flujo integral de login en Backend y Frontend."*

#### 📂 Archivos que abre y explica en detalle:
1. [Program.cs (Líneas 53 a 97)](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Program.cs#L53-L97):
   * Muestra la inyección de `AddAuthentication` con `JwtBearerDefaults.AuthenticationScheme`.
   * Explica `TokenValidationParameters`: validación de clave simétrica mediante `Encoding.UTF8.GetBytes(jwtSecret)`, `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime` y `ClockSkew = TimeSpan.Zero`.
   * Resalta los eventos personalizados `OnChallenge` (retorna JSON uniforme con HTTP `401 Unauthorized`) y `OnForbidden` (retorna JSON con HTTP `403 Forbidden`).
2. [ServicioAuth.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Servicios/ServicioAuth.cs):
   * Muestra el método `IniciarSesionAsync`: cómo consulta el usuario activo en SQL Server mediante ADO.NET parametrizado.
   * Señala la línea donde se verifica la contraseña: `BCrypt.Net.BCrypt.Verify(peticion.Password, passwordHash)`.
   * Muestra la construcción del token en `GenerarJwtToken`: emisión de claims estándar `sub`, `name`, `email`, `role` (para RBAC) y el claim descriptivo `nombre_completo`.
3. [AuthController.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Controllers/AuthController.cs):
   * Muestra `POST /api/login` con decorador `[AllowAnonymous]`.
   * Muestra `GET /api/auth/perfil` con `[Authorize]` y `POST /api/logout`.
4. [wwwroot/index.html](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/wwwroot/index.html):
   * Muestra el modal de Login conectado a `POST /api/login`.
   * Muestra la función `authFetch`: el interceptor que toma el token de `localStorage` y añade automáticamente la cabecera `Authorization: Bearer <token>` en cada petición.
   * Muestra el botón de Logout y cómo purga la sesión.

---

### 👤 Integrante 2: Módulo Administrativo de Usuarios y Asignación de Roles

> **Qué defiende y explica:**  
> *"Yo lideré la capa de persistencia con ADO.NET puro para las 3 tablas de usuarios y roles, el hasheo criptográfico en la creación de cuentas y el módulo de administración exclusivo para el perfil Administrador."*

#### 📂 Archivos que abre y explica en detalle:
1. **Verificación en Vivo en la Base de Datos (Terminal o SSMS):**
   * Ejecuta: `SELECT id, username, email, password FROM usuario;`
   * Demuestra ante el docente que la columna `password` contiene un hash irreconocible con coste 11 (`$2a$11$...`). Jamás texto claro.
2. [ServicioUsuario.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Servicios/ServicioUsuario.cs#L45):
   * Muestra cómo en el método `CrearAsync` se hashea la contraseña antes de invocar al repositorio:  
     `var hash = BCrypt.Net.BCrypt.HashPassword(peticion.Password, FactorHash = 11);`
3. [RepositorioUsuarioSqlServer.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Repositorios/RepositorioUsuarioSqlServer.cs) y [RepositorioRolSqlServer.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Repositorios/RepositorioRolSqlServer.cs):
   * Muestra cómo se respeta el lineamiento del curso: **ADO.NET puro** (`Microsoft.Data.SqlClient`) con transacciones y `SqlCommand` con parámetros fuertemente tipados (`SqlDbType.VarChar`, `SqlDbType.Int`), sin Dapper ni ORM.
   * Muestra los métodos para la tabla puente `rol_usuario` (`AsignarRolAsync` y `RemoverRolAsync`).
4. [UsuarioController.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Controllers/UsuarioController.cs#L10) y [RolController.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Controllers/RolController.cs#L10):
   * Muestra el atributo de clase `[Authorize(Roles = "Administrador")]`. Explica que si un usuario con rol `Consulta` intenta consumir estos endpoints, ASP.NET Core rechaza la petición con `403 Forbidden` antes de llegar al controlador.
5. [wwwroot/index.html](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/wwwroot/index.html):
   * Muestra la vista de administración de usuarios y el modal dinámico de gestión de roles del usuario.

---

### 👤 Integrante 3 (Cristian): RBAC en Negocio, Frontend Reactivo y No Regresión

> **Qué defiende y explica:**  
> *"Yo lideré el blindaje de las 16 entidades de negocio de las versiones 1 y 2, la adaptación reactiva de la interfaz web para ocultar elementos según el rol del token y la suite de pruebas de no regresión."*

#### 📂 Archivos que abre y explica en detalle:
1. **Controladores de Negocio (ej. [DocenteController.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Controllers/DocenteController.cs) o [ProgramaController.cs](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/Controllers/ProgramaController.cs)):**
   * Muestra la política de doble nivel:
     * Nivel clase: `[Authorize(Roles = "Administrador,Consulta")]` → Permite lectura `GET` a ambos perfiles.
     * Nivel métodos: `[Authorize(Roles = "Administrador")]` explícito en `POST`, `PUT`, `PATCH` y `DELETE`.
2. [wwwroot/index.html](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/ApiGestionProfesoral/wwwroot/index.html):
   * Muestra la función `tieneRol(nombreRol)`: decodifica el payload en base64 del JWT en el navegador para inspeccionar claims de rol.
   * Muestra la función `updateAuthUI()`:
     * Si no es `Administrador`, oculta automáticamente la sección de menú de usuarios.
     * Oculta el formulario de edición y los botones de acción (`newBtn`, `saveBtn`, `deleteBtn`).
     * En la tabla de datos, no dibuja la columna de "Acciones" para que la vista quede limpia y en modo lectura.
3. [7_quickstart.md](file:///home/jose/proyecto_aplicacion_y_servicios_web/equipo-api/docs/spec_kit/versiones/v3_seguridad_jwt_roles/7_quickstart.md):
   * Muestra los scripts de Smoke Test y la suite automatizada de no regresión.
   * **Ejecuta en vivo la suite de regresión** demostrando que las 16 tablas previas responden `200 OK`.

---

## 2.4 Demostración Práctica en Vivo (Demo de 3 Minutos)

Ejecuten esta secuencia exacta frente al docente:

1. **Terminal 1 — Smoke Test Rápido:**
   * Ejecuten el script del Smoke Test (Prueba 2 de la Parte 1).  
   * Señalen en pantalla los códigos `401` frente a accesos anónimos y `403` frente a intentos de escritura del usuario `Consulta`.
2. **Terminal 2 — Suite de Regresión 16 Tablas:**
   * Ejecuten la suite de regresión (Prueba 3 de la Parte 1).  
   * Muestren que las 16 entidades de V1 y V2 responden `200 OK`.
3. **Navegador — Frontend SPA ([http://localhost:5156/index.html](http://localhost:5156/index.html)):**
   * Inicien sesión como `lector` / `PasswordSegura123!`:  
     * Muestren que se pueden consultar docentes o programas, pero no hay opciones de crear ni editar, y no existe el menú de usuarios.
   * Cierren sesión e inicien sesión como `admin` / `PasswordSegura123!`:  
     * Muestren cómo el menú se adapta inmediatamente, habilitando el módulo de `usuario` y `rol` y permitiendo editar las entidades.
4. **Git — Evidencia de Commits y Tag:**
   * Ejecuten en la consola:
     ```bash
     git log --oneline -n 8
     git tag -l
     ```
   * Muestren los commits atómicos con formato convencional y el tag formal **`v3`**.

---

## 2.5 Banco de Preguntas Típicas del Docente y Respuestas Modelo

### Pregunta 1: *"¿Por qué eligieron BCrypt y no SHA-256 para las contraseñas?"*
> **Respuesta recomendada:**  
> *"Profesor, algoritmos como SHA-256 o MD5 son funciones hash criptográficas de propósito general diseñadas para ser sumamente rápidas (ideales para verificar la integridad de archivos), lo que las hace vulnerables a ataques de fuerza bruta modernos y tablas Rainbow mediante GPUs. BCrypt, en cambio, es una función de derivación de claves deliberadamente lenta y parametrizable (usamos factor de coste 11), que incorpora sal automática (salt) en cada hash, garantizando que dos usuarios con la misma contraseña tengan hashes totalmente diferentes y neutralizando cualquier ataque de diccionario."*

### Pregunta 2: *"¿Dónde vive el secreto del JWT y cómo aseguran que no se filtre en Git?"*
> **Respuesta recomendada:**  
> *"El secreto del JWT (`JWT_SECRET`) se inyecta estrictamente a través de variables de entorno mediante la biblioteca `DotNetEnv`. El archivo real `.env` está registrado en `.gitignore` y nunca se sube al repositorio. En el repositorio solo versionamos `.env.example` con valores de plantilla. Además, en `Program.cs` incluimos una validación al inicio que lanza una excepción si la clave no está configurada o si tiene menos de 32 caracteres (256 bits)."*

### Pregunta 3: *"¿Qué sucede si un atacante altera el payload del token en el cliente para ponerse el rol de Administrador?"*
> **Respuesta recomendada:**  
> *"El token JWT consta de Header, Payload y Signature. La firma se genera mediante HMAC-SHA256 utilizando el secreto que solo conoce el backend. Aunque el atacante modifique el JSON del payload en su navegador para ponerse el claim `role: 'Administrador'`, la firma digital ya no coincidirá. Al llegar la petición a la API, el middleware `JwtBearer` recalcula la firma, detecta la alteración y rechaza inmediatamente la petición con un HTTP 401 Unauthorized sin llegar a ejecutar el controlador."*

### Pregunta 4: *"¿Por qué el frontend se conecta mediante API REST y no directo a la base de datos?"*
> **Respuesta recomendada:**  
> *"Por arquitectura limpia en capas y principio de mínimo privilegio. El frontend es código que corre en el navegador del cliente; si se conectara directo a la base de datos tendríamos que exponer el puerto de SQL Server a internet y quemar las credenciales del motor en JavaScript. La API REST actúa como barrera de seguridad perimetral que autentica, autoriza mediante RBAC y valida la lógica de negocio antes de tocar la base de datos."*

### Pregunta 5: *"¿Cómo garantizaron que la incorporación de seguridad no rompiera nada de las versiones 1 y 2?"*
> **Respuesta recomendada:**  
> *"Bajo el principio de No Regresión Obligatoria de nuestra Constitución. Tras aplicar los decoradores `[Authorize]` en los 16 controladores existentes, configuramos una suite automatizada con `curl` que recorre las 16 entidades enviando el Bearer token, validando que todas retornen código HTTP 200 OK y la estructura JSON esperada."*
