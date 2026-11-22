# Contratos de API Versión 4 (v4): Módulo de Analítica y Dashboard

> **Módulo:** Gestión Profesoral  
> **Prefijo común:** `/api/analitica`  
> **Autorización:** `[Authorize(Roles = "Administrador,Consulta")]` (Requiere `Authorization: Bearer <token>`)  
> **Formato:** JSON `snake_case`  

---

## Resumen de Endpoints

| Verbo | Ruta | Permiso | Descripción |
|---|---|---|---|
| `GET` | `/api/analitica/docentes-becados-programa` | `Administrador,Consulta` | Total de docentes becados agrupados por programa y nivel de estudio. |
| `GET` | `/api/analitica/formacion-area-conocimiento` | `Administrador,Consulta` | Distribución de docentes con posgrados por gran área y disciplina. |
| `GET` | `/api/analitica/rendimiento-historico-programa` | `Administrador,Consulta` | Promedio histórico de calificaciones docentes por programa y semestre. |
| `GET` | `/api/analitica/redes-internacionales-programa` | `Administrador,Consulta` | Cobertura internacional de docentes por país de red y programa. |
| `GET` | `/api/analitica/alineacion-intereses-investigacion` | `Administrador,Consulta` | Coincidencias entre intereses futuros y líneas de investigación. |
| `GET` | `/api/analitica/reconocimientos-programa` | `Administrador,Consulta` | Premios y distinciones por programa y ámbito (nacional/internacional). |
| `GET` | `/api/analitica/apoyos-profesorales-inversion` | `Administrador,Consulta` | Docentes con apoyo institucional agrupados por programa y tipo de apoyo. |
| `GET` | `/api/analitica/experiencia-vs-escalafon` | `Administrador,Consulta` | Registros de experiencia laboral según escalafón docente y programa. |
| `GET` | `/api/analitica/becarios-linea-investigacion` | `Administrador,Consulta` | Becarios por línea de investigación y categoría Minciencias. |
| `GET` | `/api/analitica/distinciones-vs-evaluacion` | `Administrador,Consulta` | Correlación entre evaluación promedio y número de reconocimientos. |

---

## Contratos JSON de Respuesta (200 OK)

### 1. `GET /api/analitica/docentes-becados-programa`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "nivel_estudio": "Maestría",
    "total_docentes_becados": 5
  }
]
```

### 2. `GET /api/analitica/formacion-area-conocimiento`
```json
[
  {
    "gran_area": "Ingeniería y Tecnología",
    "disciplina": "Ingeniería de Software",
    "total_docentes": 8
  }
]
```

### 3. `GET /api/analitica/rendimiento-historico-programa`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "semestre": "2025-2",
    "promedio_calificacion": 4.75
  }
]
```

### 4. `GET /api/analitica/redes-internacionales-programa`
```json
[
  {
    "pais": "España",
    "programa": "Ingeniería de Sistemas",
    "total_docentes_en_red": 3
  }
]
```

### 5. `GET /api/analitica/alineacion-intereses-investigacion`
```json
[
  {
    "linea_investigacion": "Sistemas Inteligentes",
    "termino": "Machine Learning",
    "docentes_interesados": 4
  }
]
```

### 6. `GET /api/analitica/reconocimientos-programa`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "ambito": "Internacional",
    "total_reconocimientos": 2
  }
]
```

### 7. `GET /api/analitica/apoyos-profesorales-inversion`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "tipo_apoyo": "Comisión de Estudios",
    "total_beneficiarios": 3
  }
]
```

### 8. `GET /api/analitica/experiencia-vs-escalafon`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "escalafon": "Titular",
    "tipo_experiencia": "Docente Investigador",
    "registros_experiencia": 6
  }
]
```

### 9. `GET /api/analitica/becarios-linea-investigacion`
```json
[
  {
    "linea_investigacion": "Sistemas Inteligentes",
    "categoria_minciencias": "Senior",
    "total_becarios": 2
  }
]
```

### 10. `GET /api/analitica/distinciones-vs-evaluacion`
```json
[
  {
    "programa": "Ingeniería de Sistemas",
    "docente_nombre": "Laura Patricia Morales Zapata",
    "promedio_evaluacion": 4.85,
    "total_reconocimientos": 3
  }
]
```

---

## Respuestas de Error
- **401 Unauthorized:** Sin cabecera `Authorization: Bearer <token>` o token expirado/inválido.
- **403 Forbidden:** Si el token no cuenta con rol `Administrador` o `Consulta`.
