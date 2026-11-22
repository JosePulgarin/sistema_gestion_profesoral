# Quickstart y Guía de Verificación — V4 Analítica y Dashboard

> **Módulo:** Gestión Profesoral  
> **Propósito:** Comandos `curl` para probar rápidamente los 10 endpoints de analítica con autenticación JWT.  

---

## 1. Obtener Token de Acceso

```bash
# Iniciar sesión como Administrador o Consulta
TOKEN=$(curl -s -X POST http://localhost:5156/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"PasswordSegura123!"}' | jq -r .token)

echo "Token obtenido: $TOKEN"
```

---

## 2. Ejecución de las 10 Consultas Analíticas con `curl`

```bash
# 1. Docentes becados por programa
curl -s -X GET http://localhost:5156/api/analitica/docentes-becados-programa \
  -H "Authorization: Bearer $TOKEN" | jq .

# 2. Formación por área de conocimiento
curl -s -X GET http://localhost:5156/api/analitica/formacion-area-conocimiento \
  -H "Authorization: Bearer $TOKEN" | jq .

# 3. Rendimiento docente histórico
curl -s -X GET http://localhost:5156/api/analitica/rendimiento-historico-programa \
  -H "Authorization: Bearer $TOKEN" | jq .

# 4. Redes internacionales por programa
curl -s -X GET http://localhost:5156/api/analitica/redes-internacionales-programa \
  -H "Authorization: Bearer $TOKEN" | jq .

# 5. Alineación de intereses de investigación
curl -s -X GET http://localhost:5156/api/analitica/alineacion-intereses-investigacion \
  -H "Authorization: Bearer $TOKEN" | jq .

# 6. Reconocimientos por programa
curl -s -X GET http://localhost:5156/api/analitica/reconocimientos-programa \
  -H "Authorization: Bearer $TOKEN" | jq .

# 7. Inversión institucional en apoyos
curl -s -X GET http://localhost:5156/api/analitica/apoyos-profesorales-inversion \
  -H "Authorization: Bearer $TOKEN" | jq .

# 8. Experiencia vs escalafón
curl -s -X GET http://localhost:5156/api/analitica/experiencia-vs-escalafon \
  -H "Authorization: Bearer $TOKEN" | jq .

# 9. Becarios por línea de investigación
curl -s -X GET http://localhost:5156/api/analitica/becarios-linea-investigacion \
  -H "Authorization: Bearer $TOKEN" | jq .

# 10. Distinciones vs evaluación docente
curl -s -X GET http://localhost:5156/api/analitica/distinciones-vs-evaluacion \
  -H "Authorization: Bearer $TOKEN" | jq .
```
