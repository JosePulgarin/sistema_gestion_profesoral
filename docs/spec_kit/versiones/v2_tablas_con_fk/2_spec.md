# Especificación Versión 2 (v2): Tablas Relacionales con Claves Foráneas

> **Módulo:** Gestión Profesoral  
> **Estado:** Cerrada (tag v2)  
> **Metodología:** Spec-Driven Development (SDD)  

---

## 1. Propósito de la Versión

Evolucionar el Módulo de **Gestión Profesoral** desde el modelo plano inicial de la V1 hacia un **modelo relacional jerárquico completo**, implementando el CRUD de las **11 tablas con claves foráneas (FK)**, garantizando la integridad referencial en la API REST, proveyendo selectores dinámicos (`<select>`) en el Frontend y asegurando la **no regresión** de las 5 tablas base de la V1.

Al culminar esta versión, el sistema contará con **16 entidades operativas de extremo a extremo** (5 de V1 + 11 de V2).

---

## 2. Alcance (11 Tablas Relacionales Nuevas)

Las 11 entidades que componen el alcance de la V2 se dividen según su cardinalidad y dependencia:

### 2.1 Entidad Corazón (1)
1. **`docente`**: Entidad central del módulo docente (cédula como PK, vinculada opcionalmente a `linea_investigacion`).

### 2.2 Entidades Hijas Directas 1:N (4)
2. **`estudios_realizados`**: Registro de títulos y estudios de posgrado/pregrado vinculados a `docente(cedula)`.
3. **`evaluacion_docente`**: Calificaciones semestrales vinculadas a `docente(cedula)` (PK identity).
4. **`reconocimiento`**: Distinciones y premios vinculados a `docente(cedula)` (PK identity).
5. **`experiecia`**: Trayectoria laboral vinculada a `docente(cedula)` (PK identity; respeta la errata histórica del script original).

### 2.3 Entidades Dependientes 1:1 (2)
6. **`apoyo_profesoral`**: Registro de auxilio o apoyo institucional para un estudio. Clave `estudios` es a la vez PK y FK apuntando a `estudios_realizados(id)`.
7. **`beca`**: Información de becas asignadas para un estudio. Clave `estudios` es a la vez PK y FK apuntando a `estudios_realizados(id)`.

### 2.4 Tablas Puente N:M con Claves Compuestas (4)
8. **`docente_departamento`**: Relación muchos a muchos entre docentes y programas académicos. PK compuesta `(docente, departamento)` con FKs a `docente(cedula)` y `programa(id)`.
9. **`intereses_futuros`**: Relación muchos a muchos entre docentes y palabras clave investigativas. PK compuesta `(docente, termino_clave)` con FKs a `docente(cedula)` y `termino_clave(termino)`.
10. **`red_docente`**: Vinculación de docentes con redes académicas. PK compuesta `(red, docente)` con FKs a `red(idr)` y `docente(cedula)`.
11. **`estudio_ac`**: Relación entre un estudio y las áreas de conocimiento. PK compuesta `(estudio, area_conocimiento)` con FKs a `estudios_realizados(id)` y `area_conocimiento(id)` (mapeada a `VARCHAR(10)`).

---

## 3. Exclusiones Deliberadas (YAGNI)

Para preservar la disciplina de desarrollo y acotar el riesgo, queda estrictamente **fuera del alcance de la V2**:

- Autenticación, generación o validación de tokens JWT.
- Pantalla de Login o recuperación de contraseñas.
- Las tablas del módulo de usuarios: `rol`, `usuario`, `rol_usuario`.
- Estas características pertenecen exclusivamente a la **Versión 3 (v3)**.

---

## 4. Criterios de Aceptación (Definición de "Terminado" para V2)

Para declarar la V2 terminada, aprobar la compuerta final y generar el tag `v2` en `main`, el software debe satisfacer:

- [x] **11 Endpoints REST Específicos:** Cada una de las 11 entidades tiene su controlador propio (`/api/docente`, `/api/estudios_realizados`, etc.). No existen rutas comodín ni controladores genéricos.
- [x] **Soporte de Claves Compuestas:** Las operaciones individuales sobre tablas intermedias admiten sus identificadores en la URL (p. ej., `GET /api/docente_departamento/{docente}/{departamento}`).
- [x] **Integridad Referencial Controlada:** Si un cliente envía una FK inexistente (p. ej., un estudio para un docente no registrado), la API captura el error del motor y responde con un código semántico `400 Bad Request` indicando la violación de clave foránea de forma comprensible.
- [x] **Borrado Lógico Estricto:** Toda eliminación ejecuta `UPDATE tabla SET activo = 0` y responde `204 No Content`. Las listas `GET` excluyen inactivos y el `GET` individual sobre un registro inactivo responde `404 Not Found`.
- [x] **Frontend con Selectores Dinámicos:** En la interfaz de usuario, ningún campo que sea clave foránea se ingresa mediante texto libre. Todos los formularios emplean desplegables `<select>` alimentados asíncronamente desde los endpoints de la API.
- [x] **No Regresión de la V1:** La suite de pruebas de las 5 entidades maestras de la V1 continúa ejecutándose al 100% con éxito.
- [x] **Compilación sin Errores:** La solución compila limpiamente (`dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj` con 0 errores).
- [x] **Cero Credenciales Expuestas:** No se incluyen cadenas de conexión ni contraseñas en el código fuente. Se utiliza `.env` ignorado por Git y documentado con `.env.example`.
