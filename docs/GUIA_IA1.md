# Guía IA — V1 Gestión Profesoral

> Guía para continuar o corregir la V1 con ayuda de IA.  
> La IA propone; el estudiante revisa, ejecuta y verifica.

## 1. Regla principal

La IA debe seguir el spec kit del proyecto.

No debe inventar:

- Nuevas tablas
- Entidades fuera de las cinco de V1
- Entity Framework
- Dapper
- Paquetes NuGet no solicitados
- Endpoints diferentes de los contratos
- Campos nuevos
- Cambios en la base de datos sin autorización

## 2. Documentos que debe leer

Antes de generar o modificar código, la IA debe leer en este orden:

```text
docs/spec_kit/1_constitucion.md
docs/spec_kit/versiones/v1_gestion_profesoral/2_spec.md
docs/spec_kit/versiones/v1_gestion_profesoral/3_plan.md
docs/spec_kit/versiones/v1_gestion_profesoral/4_research.md
docs/spec_kit/versiones/v1_gestion_profesoral/5_data_model.md
docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md
docs/spec_kit/versiones/v1_gestion_profesoral/7_quickstart.md
docs/spec_kit/versiones/v1_gestion_profesoral/8_tasks.md
```

## 3. Alcance de la V1

Solo existen estas entidades:

```text
area_conocimiento
termino_clave
linea_investigacion
programa
red
```

Cada entidad tiene seis operaciones:

```text
GET lista
GET por clave
POST
PUT
PATCH
DELETE lógico
```

La API corre localmente en:

```text
http://localhost:5156
```

SQL Server corre en Docker en:

```text
localhost,11467
```

La base de datos se llama:

```text
gestion_profesoral
```

## 4. Reglas técnicas

- Lenguaje: C#
- Framework: ASP.NET Core
- Base de datos: SQL Server 2022
- Acceso a datos: `Microsoft.Data.SqlClient`
- Arquitectura: Controllers → Servicios → Repositorios
- Todo el SQL debe estar parametrizado
- Todo debe estar escrito en español
- No usar Entity Framework
- No usar Dapper
- No incluir secretos en código
- La cadena de conexión se obtiene desde `.env`

## 5. Borrado lógico

Nunca usar:

```sql
DELETE FROM
```

El endpoint DELETE debe ejecutar:

```sql
UPDATE tabla
SET activo = 0
WHERE clave = @clave
  AND activo = 1;
```

Las listas deben usar:

```sql
WHERE activo = 1
```

Un registro inactivo debe comportarse como no encontrado y devolver `404`.

## 6. PUT, PATCH y validación

- PUT exige todos los campos de negocio.
- PATCH permite campos parciales.
- PATCH con body vacío devuelve `400`.
- POST y PUT inválidos devuelven `422`.
- GET inexistente devuelve `404`.
- POST exitoso devuelve `201`.
- DELETE exitoso devuelve `204`.

## 7. Forma de trabajo

La IA debe trabajar según `8_tasks.md`.

Por cada fase:

1. Explicar brevemente qué se hará.
2. Indicar qué archivos se revisarán o modificarán.
3. Entregar archivos completos, no fragmentos ambiguos.
4. Indicar el comando de verificación.
5. Esperar confirmación antes de avanzar.

No se debe afirmar que algo funciona sin evidencia real de:

```powershell
dotnet build ApiGestionProfesoral/ApiGestionProfesoral.csproj
```

o de las pruebas de `7_quickstart.md`.

## 8. Prompt para nueva conversación

Copiar este prompt al iniciar una nueva conversación con IA:

```text
Actúa como asistente de programación para continuar la V1 del proyecto Gestión Profesoral.

Antes de proponer cambios, lee los documentos del spec kit en este orden:

1. docs/spec_kit/1_constitucion.md
2. docs/spec_kit/versiones/v1_gestion_profesoral/2_spec.md
3. docs/spec_kit/versiones/v1_gestion_profesoral/3_plan.md
4. docs/spec_kit/versiones/v1_gestion_profesoral/4_research.md
5. docs/spec_kit/versiones/v1_gestion_profesoral/5_data_model.md
6. docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md
7. docs/spec_kit/versiones/v1_gestion_profesoral/7_quickstart.md
8. docs/spec_kit/versiones/v1_gestion_profesoral/8_tasks.md

El proyecto usa C#, ASP.NET Core, SQL Server 2022 en Docker y Microsoft.Data.SqlClient. No uses Entity Framework ni Dapper. Todo debe estar en español.

Solo se trabajan estas entidades: area_conocimiento, termino_clave, linea_investigacion, programa y red. Cada una debe tener GET lista, GET por clave, POST, PUT, PATCH y DELETE lógico.

La API local usa http://localhost:5156. SQL Server usa localhost,11467 y la base gestion_profesoral.

Respeta estrictamente los contratos HTTP, los códigos de respuesta y el borrado lógico. No agregues tablas, paquetes, endpoints ni funcionalidades fuera de la V1.

Primero resume en máximo 10 líneas el estado del proyecto y lo que falta según 8_tasks.md. Espera mi confirmación antes de modificar código.
```

## 9. Criterio de terminado

La V1 solo se considera terminada cuando:

- Compila sin errores.
- Docker ejecuta SQL Server.
- Existen las cinco tablas V1.
- Las 30 rutas se prueban.
- Los códigos HTTP esperados responden correctamente.
- El borrado es lógico.
- `.env` no está en Git.
- El Pull Request fue revisado e integrado.
- Existe el tag `v1`.