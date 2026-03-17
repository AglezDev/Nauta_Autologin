# Errors — Base de Conocimiento de Errores

> **✏️ TODOS LOS AGENTES PUEDEN AGREGAR**  
> Este archivo documenta errores conocidos y sus soluciones para evitar pérdida de tiempo.

---

## Cómo usar este archivo

### Al encontrar un error:

```markdown
## [ID del error] — [Título descriptivo]

**Estado:** ACTIVO | INVESTIGANDO | RESUELTO | NO REPRODUCIBLE
**Reportado por:** [Agente]
**Fecha:** [YYYY-MM-DD]
**Prioridad:** CRÍTICA | ALTA | MEDIA | BAJA

### Síntomas
[Qué se observa cuando ocurre el error]

### Causa raíz
[Qué lo provoca — si se conoce]

### Componente afectado
[Backend / Frontend / Infra / DB / etc.]

### Frecuencia
[Siempre / Intermitente / Bajo condición X]

### Intentos fallidos
1. [Intento 1] — Resultado: [qué pasó]
2. [Intento 2] — Resultado: [qué pasó]

### Solución (si se conoce)
[Pasos para resolver]

### Workaround (si no hay solución definitiva)
[Cómo evitar o mitigar el error]

### Referencias
- [Links a issues, stackoverflow, docs, etc.]
```

---

## Errores Activos

<!-- Los errores activos van aquí -->

---

## Errores Resueltos

<!-- Los errores resueltos se mueven aquí con la solución documentada -->

---

## Índice de Errores

| ID | Título | Estado | Prioridad | Componente |
|----|--------|--------|-----------|------------|
| — | — | — | — | — |

---

## Errores por Componente

### Backend (Agente A)

| ID | Título | Estado | Prioridad |
|----|--------|--------|-----------|
| — | — | — | — |

### Frontend (Agente B)

| ID | Título | Estado | Prioridad |
|----|--------|--------|-----------|
| — | — | — | — |

### Infraestructura (Agente C)

| ID | Título | Estado | Prioridad |
|----|--------|--------|-----------|
| — | — | — | — |

---

## Tests Flaky

| ID | Test | Frecuencia | Causa probable | Estado |
|----|------|------------|----------------|--------|
| — | — | — | — | — |

---

## Plantilla para Nuevo Error

```markdown
## [ERR-XXX] — [Título descriptivo]

**Estado:** ACTIVO
**Reportado por:** [Agente]
**Fecha:** [YYYY-MM-DD]
**Prioridad:** [CRÍTICA/ALTA/MEDIA/BAJA]

### Síntomas
[Descripción]

### Causa raíz
[Si se conoce]

### Componente afectado
[Backend/Frontend/Infra/DB]

### Frecuencia
[Siempre/Intermitente]

### Intentos fallidos
1. [Intento] — Resultado: [qué pasó]

### Workaround
[Cómo mitigar]
```

---

## Protocolo de Errores

### Al encontrar un error:

1. **Buscar en ERRORS.md** — ¿Ya está documentado?
2. **Si no está** → Agregar nuevo error con todos los detalles
3. **Intentar resolver** (máximo 2 intentos distintos)
4. **Si no se resuelve** → Documentar intentos fallidos
5. **Notificar al Orquestador** si es prioridad CRÍTICA o ALTA
6. **Continuar con otra tarea** si es bloqueante

### Al resolver un error:

1. **Actualizar estado** a RESUELTO
2. **Documentar solución** detalladamente
3. **Agregar a SESSION_LOG** como aprendizaje
4. **Notificar a otros agentes** si pueden verse afectados
5. **Considerar ADR** si la solución cambia arquitectura

### Para errores intermitentes (flaky):

1. **Documentar patrón** de cuándo ocurre
2. **Intentar reproducir** consistentemente
3. **Agregar logs** para capturar más contexto
4. **Considerar deshabilitar** test si es flaky y no crítico

---

## Errores Comunes y Soluciones Rápidas

### Database connection refused

```bash
# Verificar que el contenedor está corriendo
docker-compose ps

# Si no está, levantar
docker-compose up -d db

# Verificar logs
docker-compose logs db
```

### Port already in use

```bash
# Windows — Verificar qué usa el puerto
netstat -ano | findstr :3000

# Matar proceso (reemplazar PID)
taskkill /PID [PID] /F
```

### Module not found

```bash
# Reinstalar dependencias
rm -rf node_modules package-lock.json
npm install

# O verificar imports
# - Rutas relativas correctas
# - Extensions en imports (.ts, .tsx)
```

### Type errors después de instalar paquete

```bash
# Regenerar tipos
npm run typecheck

# O instalar tipos
npm install -D @types/[paquete]
```

---

## Métricas de Errores

| Métrica | Objetivo | Actual |
|---------|----------|--------|
| Errores activos | <5 | — |
| Errores críticos | 0 | — |
| Tiempo promedio de resolución | <24h | — |
| Tests flaky | 0 | — |

---

**FIN DE ERRORS**

Guardar en: `[RUTA_PROYECTO]/.ai/coordinacion/ERRORS.md`
