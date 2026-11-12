# Quickstart y Guía de Verificación — V3 Seguridad, JWT y RBAC

> **Módulo:** Gestión Profesoral  
> **Propósito:** Guía de arranque rápido, ejecución del smoke test de seguridad con comandos `curl` y suite de regresión acumulativa sobre las versiones v1 y v2.  

---

## 1. Prerrequisitos de Ejecución

1. **Base de Datos:** Contenedor Docker de SQL Server activo (`gestion-profesoral-sqlserver` en puerto `11467`).
2. **Entorno .NET:** SDK de .NET instalado (versión 9 o 10).
3. **Variables de Entorno (`.env`):**
   ```dotenv   DB_CONNECTION_STRING=Server=localhost,11467;Database=gestion_profesoral;User Id=sa;Password=<mismo valor que MSSQL_SA_PASSWORD>;TrustServerCertificate=True;
   MSSQL_SA_PASSWORD=<contraseña local de SQL Server>
   JWT_SECRET=clave_secreta_super_segura_de_mas_de_32_caracteres_itm_2026!
   JWT_ISSUER=ApiGestionProfesoral
   JWT_AUDIENCE=GestionProfesoralApp
   ```
   Usa la misma contraseña local para `MSSQL_SA_PASSWORD` y en `DB_CONNECTION_STRING`.
   Al iniciar por primera vez el contenedor, SQL Server utiliza `MSSQL_SA_PASSWORD`;
   cambiar `.env` después no modifica la contraseña de un volumen ya inicializado.

---

## 2. Aplicar Migración y Semillas de Base de Datos V3

Ejecutar el script `db/gestion_profesoral_v3.sql` contra SQL Server para crear las tablas `rol`, `usuario`, `rol_usuario` y los usuarios semilla con contraseñas hasheadas en BCrypt:

```powershell
$saPassword = (Get-Content .env | Where-Object { $_ -match '^MSSQL_SA_PASSWORD=' } | Select-Object -First 1).Substring('MSSQL_SA_PASSWORD='.Length)
sqlcmd -S localhost,11467 -U sa -P $saPassword -C -d gestion_profesoral -i db/gestion_profesoral_v3.sql
```

---

## 3. Iniciar la API REST

Desde el directorio raíz:

```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

La API quedará escuchando en `http://localhost:5156` (o puerto configurado).

---

## 4. Smoke Test Automatizado de Seguridad (Comandos `curl`)

Ejecutar en la terminal los siguientes comandos para validar el ciclo completo de seguridad:

### 4.1 Login con Credenciales Erróneas (Debe responder 401 Unauthorized)
```bash
curl -s -w "\nHTTP Code: %{http_code}\n" -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordEquivocada!"}'
# Esperado: 401 Unauthorized
```

### 4.2 Login Exitoso como Administrador
```bash
ADMIN_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordSegura123!"}' | jq -r .token)

echo "Token Admin obtenido: $ADMIN_TOKEN"
```

### 4.3 Login Exitoso como Usuario Consulta
```bash
CONSULTA_TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"lector","password":"PasswordSegura123!"}' | jq -r .token)

echo "Token Consulta obtenido: $CONSULTA_TOKEN"
```

### 4.4 Consulta de Perfil Autenticado (`GET /api/auth/perfil`)
```bash
curl -s -X GET http://localhost:5156/api/auth/perfil \
  -H "Authorization: Bearer $ADMIN_TOKEN"
# Esperado: 200 OK con id, username: "admin", email y roles: ["Administrador"]
```

### 4.5 Petición Anónima a Recurso Protegido (Debe responder 401)
```bash
curl -s -o /dev/null -w "Peticion sin token: %{http_code}\n" -X GET http://localhost:5156/api/docente
# Esperado: 401
```

### 4.6 Usuario Consulta Realiza Lectura (Debe responder 200 OK)
```bash
curl -s -o /dev/null -w "Consulta GET docente: %{http_code}\n" -X GET http://localhost:5156/api/docente \
  -H "Authorization: Bearer $CONSULTA_TOKEN"
# Esperado: 200
```

### 4.7 Usuario Consulta Intenta Modificar Datos (DEBE responder 403 Forbidden)
```bash
curl -s -o /dev/null -w "Consulta POST docente (intento no autorizado): %{http_code}\n" -X POST http://localhost:5156/api/docente \
  -H "Authorization: Bearer $CONSULTA_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"cedula":999999,"nombres":"Infiltrado"}'
# Esperado: 403
```

### 4.8 Usuario Consulta Intenta Ver el Módulo de Usuarios (DEBE responder 403 Forbidden)
```bash
curl -s -o /dev/null -w "Consulta GET usuario: %{http_code}\n" -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $CONSULTA_TOKEN"
# Esperado: 403
```

### 4.9 Administrador Accede al Módulo de Usuarios (Debe responder 200 OK)
```bash
curl -s -o /dev/null -w "Admin GET usuario: %{http_code}\n" -X GET http://localhost:5156/api/usuario \
  -H "Authorization: Bearer $ADMIN_TOKEN"
# Esperado: 200
```

---

## 5. Suite de No Regresión Acumulativa (16 Tablas v1 + v2 con Bearer Token)

Demostrar que todas las tablas previas operan al 100% al enviar el token de autorización:

```bash
ENTIDADES=(
  "area_conocimiento"
  "termino_clave"
  "linea_investigacion"
  "programa"
  "red"
  "docente"
  "estudios_realizados"
  "evaluacion_docente"
  "reconocimiento"
  "experiecia"
  "apoyo_profesoral"
  "beca"
  "docente_departamento"
  "intereses_futuros"
  "red_docente"
  "estudio_ac"
)

```
La suite debe fallar si alguna entidad no responde `200 OK`:

```bash
set -e
FALLOS=0

for entidad in "${ENTIDADES[@]}"; do
  CODIGO=$(curl -s -o /dev/null -w "%{http_code}" \
    "http://localhost:5156/api/$entidad" \
    -H "Authorization: Bearer $ADMIN_TOKEN")
  echo "/api/$entidad -> $CODIGO"
  if [ "$CODIGO" != "200" ]; then
    FALLOS=$((FALLOS + 1))
  fi
done

if [ "$FALLOS" -ne 0 ]; then
  echo "Regresión fallida: $FALLOS de ${#ENTIDADES[@]} endpoints."
  exit 1
fi

echo "Regresión correcta: ${#ENTIDADES[@]} endpoints respondieron 200."
```
