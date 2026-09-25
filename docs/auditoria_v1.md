# Auditoría de Verificación V1 — Módulo Gestión Profesoral

Documento de soporte para la issue #5 (cero secretos y cierre de la v1).
Fecha de auditoría: 24/09/2026 — Rama: `rama/juan` (igual a `main`).

## 1. Seguridad: cero secretos

### 1.1 `.env` no versionado
```bash
git check-ignore -v .env
# Resultado: .gitignore:2:.env  ->  YES (ignorado)
```

### 1.2 Archivos `.env` / `.env.example` en el historial
```bash
git log --all --diff-filter=A -- '*.env' '*.env.example'
# Resultado: solo aparece ".env.example" (commit 3ee1b08). NINGUN ".env" real.
```

### 1.3 Secretos de conexión en archivos versionados
- **Antes (P2):** `.env.example` y `docker-compose.yml` contenían la cadena de conexión real con la contraseña del usuario `sa`.
- **Después (P2, commit `ff30045`):** ambos archivos quedaron como plantillas sin valores reales. La conexión se lee de `.env` (ignorado por git).
- Búsqueda de la contraseña en el árbol de trabajo actual: **0 coincidencias**.

### 1.4 Historial de git
La contraseña quedó grabada en el historial en el commit `b504bc8`
(CRUD V1). Opciones para el equipo:

- **A) Aceptar el riesgo:** no se reescribe historial (el secreto es una
  credencial de desarrollo compartida del curso). Se corrige solo hacia
  adelante. **Recomendado para proyecto académico.**
- **B) Reescribir historial:** `git filter-branch` / BFG para purgar el
  secreto; requiere force-push y coordinación con ramas de Cristian y José.

**Decisión tomada:** A (aceptar y corregir hacia adelante). Revisar de nuevo
si el repo se hace público.

## 2. Verificaciones pendientes (requieren entorno: .NET 10 + SQL Server)

| Verificación | Comando | Estado |
|---|---|---|
| Compilación | `dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj` | Pendiente (esta máquina tiene SDK 9, el proyecto apunta a net10.0) |
| Arranque | `dotnet run --launch-profile http` + GET `http://localhost:5156/` | Pendiente |
| Semilla área | `SELECT COUNT(*) FROM area_conocimiento;` → 218 | Pendiente |
| Semilla programa | `SELECT COUNT(*) FROM programa;` → 191 | Pendiente |
| Columna `activo` | `SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'area_conocimiento' AND COLUMN_NAME = 'activo';` | Pendiente |
| Tipo de `id` | `SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'area_conocimiento' AND COLUMN_NAME = 'id';` → varchar 10 | Pendiente |

## 3. Hallazgo adicional: script de BD sin semilla

`db/gestion_profesoral_v1.sql` solo crea la base y las 5 tablas (DDL).
**No incluye los INSERT** de los 218/191 registros. Si la base se reconstruye
desde cero (`docker-compose down -v`), quedará vacía.
Acción propuesta: extraer la semilla de la base actual
(`INSERT INTO ... SELECT` o `bcp`) y agregarla al script, o documentar que la
semilla se carga manualmente desde el Excel oficial.

## 4. Evidencia de pruebas de endpoints (issue #4)

Kit de peticiones en `ApiGestionProfesoral/ApiGestionProfesoral.http`
(30 endpoints). Ejecutar contra la API y marcar el checklist de la issue #4.