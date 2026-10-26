# Lista de Chequeo y Compuerta 3 — Especificación V2

> **Compuerta 3:** Verificación humana previa al inicio de codificación.  
> Ningún miembro del equipo escribe código de la V2 hasta que todos los puntos de esta lista estén formalmente verificados.

---

## 1. Alcance y Delimitación Técnica
- [x] **11 Tablas Identificadas:** Se especificaron las 11 entidades relacionales (`docente`, `estudios_realizados`, `evaluacion_docente`, `reconocimiento`, `experiecia`, `apoyo_profesoral`, `beca`, `docente_departamento`, `intereses_futuros`, `red_docente`, `estudio_ac`).
- [x] **Cero Anticipación (YAGNI):** Se excluyeron explícitamente las tablas `usuario`, `rol`, `rol_usuario` y la autenticación JWT, las cuales pertenecen con exclusividad a la V3.
- [x] **Total de 16 Entidades:** Queda claro que al finalizar la V2 el sistema tendrá 16 tablas operando de extremo a extremo.

---

## 2. Modelo de Datos e Integridad Referencial
- [x] **Borrado Lógico Obligatorio:** Las 11 tablas definen el campo `activo BIT NOT NULL DEFAULT 1`.
- [x] **Alineación de Tipos de Datos:** En `estudio_ac`, el campo `area_conocimiento` está tipado como `VARCHAR(10)` para ser compatible con `area_conocimiento(id)` de la V1.
- [x] **Erratas Históricas Respetadas:** Se conservan las denominaciones oficiales `experiecia` (sin 'n') y `nacionalidaad` (con doble 'a').
- [x] **Identificadores Claros:**
  - `docente.cedula`: `INT` (cliente).
  - `estudios_realizados.id`: `INT` (cliente).
  - `evaluacion_docente`, `reconocimiento`, `experiecia`: `INT IDENTITY(1,1)`.
  - `apoyo_profesoral` y `beca`: `estudios` es PK y FK (1:1).
  - Tablas intermedias: PK compuestas por pares de FKs.

---

## 3. Contratos HTTP y Manejo de Errores
- [x] **Rutas Específicas:** No existen controladores comodín (`/api/{tabla}`); cada recurso tiene su ruta propia.
- [x] **Rutas Compuestas:** Se especificaron las firmas para tablas intermedias (ej. `/api/docente_departamento/{docente}/{departamento}`).
- [x] **Traducción de Errores FK:** Se definió la captura de `SqlException` 547 traduciéndola a `400 Bad Request` amigable.
- [x] **Códigos Semánticos:** Listas responden 200 `[]`, inserciones 201, eliminaciones lógicas 204, registros no encontrados 404 y datos inválidos 422.

---

## 4. Frontend y Experiencia de Usuario
- [x] **Selectores Dinámicos:** Se definió que ninguna clave foránea se ingrese como texto libre; se deben emplear elementos `<select>` poblados dinámicamente desde los endpoints `GET` de las entidades padre.
- [x] **Visualización Amigable:** Los selectores mostrarán etiquetas legibles (ej. nombres y apellidos del docente, nombres de programas y áreas).

---

## 5. Calidad, Regresión y Git
- [x] **No Regresión de la V1:** Se incluye la suite de regresión para garantizar que las 5 tablas base sigan operando sin fallos.
- [x] **Flujo Secuencial en Posta:** El equipo se organiza en tres días secuenciales (**José** → **Cristian** → **Juan**) para evitar bloqueos y conflictos de fusión en Git.
- [x] **Cero Secretos:** Se mantiene la política estricta de no versionar contraseñas ni cadenas de conexión en el repositorio.
