# Quickstart y Guía de Verificación — V2 Tablas con Claves Foráneas

> **Módulo:** Gestión Profesoral  
> **Propósito:** Guía de arranque rápido, ejecución del smoke test de la V2 y verificación de no regresión de la V1.

---

## 1. Prerrequisitos

- Docker activo y contenedor SQL Server corriendo (`gestion-profesoral-sqlserver` en puerto `11467`).
- SDK de .NET instalado (versión 10).
- Archivo `.env` configurado con `DB_CONNECTION_STRING`.

---

## 2. Aplicar Migración de Base de Datos V2

Ejecutar el script DDL de la V2 contra SQL Server para crear las 11 tablas con sus restricciones de clave foránea y columna `activo`:

```bash
/opt/mssql-tools18/bin/sqlcmd -S localhost,11467 -U sa -P 'Paradigmas123!' -C -d gestion_profesoral -i db/gestion_profesoral_v2.sql
```

---

## 3. Iniciar la API REST

Desde el directorio raíz `equipo-api/`:

```bash
dotnet run --project ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

La API estará escuchando en `http://localhost:5156`.

---

## 4. Suite de Regresión V1 (Verificación Obligatoria)

Antes de validar las nuevas tablas, demostrar que los endpoints maestros de la V1 siguen respondiendo al 100%:

```bash
# 1. area_conocimiento
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5156/api/area_conocimiento
# Esperado: 200

# 2. termino_clave
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5156/api/termino_clave
# Esperado: 200

# 3. linea_investigacion
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5156/api/linea_investigacion
# Esperado: 200

# 4. programa
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5156/api/programa
# Esperado: 200

# 5. red
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5156/api/red
# Esperado: 200
```

---

## 5. Smoke Test Secuencial de la V2 (Orden de Dependencias)

Dado que las claves foráneas exigen la existencia previa del registro padre, el flujo de prueba debe seguir estrictamente este orden:

### Paso 5.1: Crear Entidad Núcleo (`docente`)
```bash
curl -s -X POST http://localhost:5156/api/docente \
  -H "Content-Type: application/json" \
  -d '{
    "cedula": 99887766,
    "nombres": "Ana María",
    "apellidos": "Jaramillo Pérez",
    "genero": "Femenino",
    "cargo": "Docente Titular",
    "fecha_nacimiento": "1985-04-10",
    "correo": "ana.jaramillo@itm.edu.co",
    "telefono": "3109876543",
    "url_cvlac": "https://scienti.minciencias.gov.co/cvlac/99887766",
    "fecha_actualizacion": "2026-02-01",
    "escalafon": "Titular",
    "perfil": "Especialista en computación en la nube.",
    "cat_minciencia": "Asociado",
    "conv_minciencia": "894 de 2021",
    "nacionalidaad": "Colombiana",
    "linea_investigacion_principal": 1
  }'
# Esperado: 201 Created
```

### Paso 5.2: Hijas 1:N Directas
```bash
# Evaluacion docente
curl -s -X POST http://localhost:5156/api/evaluacion_docente \
  -H "Content-Type: application/json" \
  -d '{"calificacion": 4.9, "semestre": "2025-2", "docente": 99887766}'
# Esperado: 201 Created

# Reconocimiento
curl -s -X POST http://localhost:5156/api/reconocimiento \
  -H "Content-Type: application/json" \
  -d '{"tipo": "Docencia", "fecha": "2024-11-15", "institucion": "ITM", "nombre": "Docente del Año", "ambito": "Institucional", "docente": 99887766}'
# Esperado: 201 Created

# Experiencia
curl -s -X POST http://localhost:5156/api/experiecia \
  -H "Content-Type: application/json" \
  -d '{"nombre_cargo": "Docente de Cátedra", "institucion": "ITM", "tipo": "Docente", "fecha_inicio": "2015-02-01", "fecha_fin": null, "docente": 99887766}'
# Esperado: 201 Created
```

### Paso 5.3: Estudios Realizados y Relaciones 1:1
```bash
# Estudios realizados
curl -s -X POST http://localhost:5156/api/estudios_realizados \
  -H "Content-Type: application/json" \
  -d '{"id": 501, "titulo": "Maestría en TI", "universidad": "ITM", "fecha": "2018-12-10", "tipo": "Maestría", "ciudad": "Medellín", "docente": 99887766, "ins_acreditada": 1, "metodologia": "Presencial", "perfil_egresado": "Gestión de TI", "pais": "Colombia"}'
# Esperado: 201 Created

# Apoyo profesoral (1:1 con estudio 501)
curl -s -X POST http://localhost:5156/api/apoyo_profesoral \
  -H "Content-Type: application/json" \
  -d '{"estudios": 501, "con_apoyo": 1, "institucion": "ITM", "tipo": "Beca Parcial"}'
# Esperado: 201 Created

# Beca (1:1 con estudio 501)
curl -s -X POST http://localhost:5156/api/beca \
  -H "Content-Type: application/json" \
  -d '{"estudios": 501, "tipo": "Beca de Maestría", "institucion": "Sapiencia", "fecha_inicio": "2016-01-15", "fecha_fin": "2018-12-10"}'
# Esperado: 201 Created
```

### Paso 5.4: Tablas Puente N:M
```bash
# Docente - Departamento
curl -s -X POST http://localhost:5156/api/docente_departamento \
  -H "Content-Type: application/json" \
  -d '{"docente": 99887766, "departamento": 1, "dedicacion": "Tiempo Completo", "modalidad": "Presencial", "fecha_ingreso": "2019-01-15", "fecha_salida": null}'
# Esperado: 201 Created

# Intereses Futuros
curl -s -X POST http://localhost:5156/api/intereses_futuros \
  -H "Content-Type: application/json" \
  -d '{"docente": 99887766, "termino_clave": "machine learning"}'
# Esperado: 201 Created

# Red Docente
curl -s -X POST http://localhost:5156/api/red_docente \
  -H "Content-Type: application/json" \
  -d '{"red": 1, "docente": 99887766, "fecha_inicio": "2020-05-01", "fecha_fin": null, "act_destacadas": "Miembro activo de investigación"}'
# Esperado: 201 Created

# Estudio - Area Conocimiento
curl -s -X POST http://localhost:5156/api/estudio_ac \
  -H "Content-Type: application/json" \
  -d '{"estudio": 501, "area_conocimiento": "1A01"}'
# Esperado: 201 Created
```

---

## 6. Verificación de Violación de Integridad Referencial (Error 400)

Verificar que la API no permita crear registros dependientes huérfanos:

```bash
# Intento de crear estudio para docente inexistente (cédula 000000)
curl -s -w "\nStatus: %{http_code}\n" -X POST http://localhost:5156/api/estudios_realizados \
  -H "Content-Type: application/json" \
  -d '{"id": 999, "titulo": "Fantasma", "universidad": "U", "fecha": "2020-01-01", "tipo": "Pregrado", "ciudad": "Medellín", "docente": 000000, "ins_acreditada": 1, "metodologia": "Virtual", "perfil_egresado": "Test", "pais": "Colombia"}'
# Esperado: Status 400 Bad Request con mensaje de violación referencial.
```

---

## 7. Verificación de Borrado Lógico

```bash
# Eliminar reconocimiento recién creado (ej. id 1)
curl -s -w "%{http_code}\n" -X DELETE http://localhost:5156/api/reconocimiento/1
# Esperado: 204 No Content

# Re-consultar el registro eliminado
curl -s -w "%{http_code}\n" http://localhost:5156/api/reconocimiento/1
# Esperado: 404 Not Found
```
