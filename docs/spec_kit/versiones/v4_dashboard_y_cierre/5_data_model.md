# Modelo de Datos y Consultas Multitabla — Versión 4 (v4)

> **Módulo:** Gestión Profesoral  
> **Motor de Base de Datos:** SQL Server 2022  
> **Exigencia:** Cada consulta analítica debe cruzar como mínimo **4 tablas relacionales**.  

---

## 1. Matriz de Relaciones y SQL de las 10 Consultas

### Consulta 1: Docentes posgraduados becados por programa (5 tablas)
- **Tablas:** `docente d` + `estudios_realizados er` + `beca b` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, er.tipo AS nivel_estudio, COUNT(DISTINCT d.cedula) AS total_docentes_becados
  FROM docente d
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
  INNER JOIN beca b ON er.id = b.estudios AND b.activo = 1
  WHERE d.activo = 1
  GROUP BY p.nombre, er.tipo
  ORDER BY total_docentes_becados DESC;
  ```

---

### Consulta 2: Formación docente por área de conocimiento (4 tablas)
- **Tablas:** `docente d` + `estudios_realizados er` + `estudio_ac eac` + `area_conocimiento ac`
- **Condición de JOIN:**
  ```sql
  SELECT ac.gran_area, ac.disciplina, COUNT(DISTINCT d.cedula) AS total_docentes
  FROM docente d
  INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
  INNER JOIN estudio_ac eac ON er.id = eac.estudio AND eac.activo = 1
  INNER JOIN area_conocimiento ac ON eac.area_conocimiento = ac.id AND ac.activo = 1
  WHERE d.activo = 1
  GROUP BY ac.gran_area, ac.disciplina
  ORDER BY total_docentes DESC;
  ```

---

### Consulta 3: Rendimiento docente histórico por programa (4 tablas)
- **Tablas:** `docente d` + `evaluacion_docente ed` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, ed.semestre, CAST(AVG(ed.calificacion) AS DECIMAL(4,2)) AS promedio_calificacion
  FROM docente d
  INNER JOIN evaluacion_docente ed ON d.cedula = ed.docente AND ed.activo = 1
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  WHERE d.activo = 1
  GROUP BY p.nombre, ed.semestre
  ORDER BY ed.semestre DESC, promedio_calificacion DESC;
  ```

---

### Consulta 4: Internacionalización y participación en redes (5 tablas)
- **Tablas:** `docente d` + `red_docente rd` + `red r` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT r.pais, p.nombre AS programa, COUNT(DISTINCT d.cedula) AS total_docentes_en_red
  FROM docente d
  INNER JOIN red_docente rd ON d.cedula = rd.docente AND rd.activo = 1
  INNER JOIN red r ON rd.red = r.idr AND r.activo = 1
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  WHERE d.activo = 1
  GROUP BY r.pais, p.nombre
  ORDER BY total_docentes_en_red DESC;
  ```

---

### Consulta 5: Alineación de intereses de investigación (4 tablas)
- **Tablas:** `docente d` + `intereses_futuros ifu` + `termino_clave tc` + `linea_investigacion li`
- **Condición de JOIN:**
  ```sql
  SELECT li.nombre AS linea_investigacion, tc.termino, COUNT(DISTINCT d.cedula) AS docentes_interesados
  FROM docente d
  INNER JOIN intereses_futuros ifu ON d.cedula = ifu.docente AND ifu.activo = 1
  INNER JOIN termino_clave tc ON ifu.termino_clave = tc.termino AND tc.activo = 1
  INNER JOIN linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
  WHERE d.activo = 1
  GROUP BY li.nombre, tc.termino
  ORDER BY docentes_interesados DESC;
  ```

---

### Consulta 6: Reconocimientos académicos por programa (4 tablas)
- **Tablas:** `docente d` + `reconocimiento rec` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, rec.ambito, COUNT(rec.id) AS total_reconocimientos
  FROM docente d
  INNER JOIN reconocimiento rec ON d.cedula = rec.docente AND rec.activo = 1
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  WHERE d.activo = 1
  GROUP BY p.nombre, rec.ambito
  ORDER BY total_reconocimientos DESC;
  ```

---

### Consulta 7: Inversión institucional en apoyos profesorales (5 tablas)
- **Tablas:** `docente d` + `estudios_realizados er` + `apoyo_profesoral ap` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, ap.tipo AS tipo_apoyo, COUNT(DISTINCT d.cedula) AS total_beneficiarios
  FROM docente d
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
  INNER JOIN apoyo_profesoral ap ON er.id = ap.estudios AND ap.activo = 1
  WHERE d.activo = 1 AND ap.con_apoyo = 1
  GROUP BY p.nombre, ap.tipo
  ORDER BY total_beneficiarios DESC;
  ```

---

### Consulta 8: Experiencia externa vs. escalafón docente (4 tablas)
- **Tablas:** `docente d` + `experiecia exp` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, d.escalafon, exp.tipo AS tipo_experiencia, COUNT(exp.id) AS registros_experiencia
  FROM docente d
  INNER JOIN experiecia exp ON d.cedula = exp.docente AND exp.activo = 1
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  WHERE d.activo = 1 AND d.escalafon IS NOT NULL
  GROUP BY p.nombre, d.escalafon, exp.tipo
  ORDER BY registros_experiencia DESC;
  ```

---

### Consulta 9: Científicos y becarios por línea de investigación (4 tablas)
- **Tablas:** `docente d` + `estudios_realizados er` + `beca b` + `linea_investigacion li`
- **Condición de JOIN:**
  ```sql
  SELECT li.nombre AS linea_investigacion, ISNULL(d.cat_minciencia, 'Sin categoría') AS categoria_minciencias, COUNT(DISTINCT d.cedula) AS total_becarios
  FROM docente d
  INNER JOIN linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
  INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
  INNER JOIN beca b ON er.id = b.estudios AND b.activo = 1
  WHERE d.activo = 1
  GROUP BY li.nombre, d.cat_minciencia
  ORDER BY total_becarios DESC;
  ```

---

### Consulta 10: Perfil integral: distinciones vs. evaluación docente (5 tablas)
- **Tablas:** `docente d` + `evaluacion_docente ed` + `reconocimiento rec` + `docente_departamento dd` + `programa p`
- **Condición de JOIN:**
  ```sql
  SELECT p.nombre AS programa, d.nombres + ' ' + d.apellidos AS docente_nombre,
         CAST(AVG(ed.calificacion) AS DECIMAL(4,2)) AS promedio_evaluacion,
         COUNT(DISTINCT rec.id) AS total_reconocimientos
  FROM docente d
  INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
  INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
  INNER JOIN evaluacion_docente ed ON d.cedula = ed.docente AND ed.activo = 1
  LEFT JOIN reconocimiento rec ON d.cedula = rec.docente AND rec.activo = 1
  WHERE d.activo = 1
  GROUP BY p.nombre, d.cedula, d.nombres, d.apellidos
  ORDER BY total_reconocimientos DESC, promedio_evaluacion DESC;
  ```
