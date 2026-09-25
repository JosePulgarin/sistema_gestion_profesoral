# Liberación V1 — Módulo Gestión Profesoral

Checklist de cierre para la issue #5 (PR final + Tag v1).
Rama de integración: `rama/juan` (3 commits por delante de `main`).

## 1. Requisitos verificados antes de liberar

- [ ] `.env` no versionado (`git check-ignore .env`) — ver `docs/auditoria_v1.md`
- [ ] Sin contraseñas reales en `.env.example` ni `docker-compose.yml`
- [ ] `dotnet build` con 0 errores (requiere SDK .NET 10)
- [ ] `GET http://localhost:5156/` responde JSON con `mensaje`, `version`, `contratos`
- [ ] Semilla verificada: `area_conocimiento` = 218, `programa` = 191
- [ ] Kit de 30 endpoints ejecutado y checklist de la issue #4 completado
- [ ] Confirmado que la semilla se carga manualmente (script `db/*.sql` no la incluye)

## 2. Commit a revisar en el PR final

| Commit | Contenido |
|---|---|
| `2f7e506` | Kit de prueba de los 30 endpoints (`ApiGestionProfesoral.http`) |
| `ff30045` | Eliminación de secretos en `.env.example` y `docker-compose.yml` |
| `f6bb53a` | Documento de auditoría de verificación V1 |

## 3. Comandos para integrar y liberar

### 3.1 Publicar rama e integrarla con PR
```bash
git push origin rama/juan
# Abrir PR: rama/juan -> main
# (en GitHub, botón "Pull request" o gh: gh pr create --base main --head rama/juan)
```

### 3.2 Crear el Tag v1 (después del merge, en main)
```bash
git checkout main
git pull origin main          # traer el merge del PR
git tag -a v1 -m "Versión 1 - Gestión Profesoral"
git push origin v1
```

### 3.3 (Opcional) Release notes en GitHub
```bash
gh release create v1 --title "Gestión Profesoral v1" --notes "CRUD de 5 tablas, borrado lógico, respuestas HTTP estándar."
```

## 4. Cierre administrativo de issues

Una vez liberada la v1, cerrar en GitHub:
- #2 CRUD `linea_investigacion` → implementado en `main` (PR #6, commit `b504bc8`)
- #3 CRUD 4 entidades → implementado en `main` (PR #6, commit `b504bc8`)
- #4 Pruebas de 30 endpoints → cerrar cuando el kit esté ejecutado y verificado
- #5 Cierre v1 → cerrar cuando exista el tag `v1`