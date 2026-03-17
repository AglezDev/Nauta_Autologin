# Shared Queue — Cola de Turnos para Zona Compartida

> **⚠️ SOLO EL ORQUESTADOR (O) ASIGNA TURNOS**  
> Los agentes solicitan turnos, el Orquestador los asigna y libera.

---

## Turno Activo

| Desde | Hasta | Agente | Archivos | Estado |
|-------|-------|--------|----------|--------|
| — | — | — | — | **LIBRE** |

---

## Cola de Espera

| Prioridad | Agente | Archivos que necesita | Razón | Urgencia | Solicitado |
|-----------|--------|----------------------|-------|----------|------------|
| — | — | — | — | — | — |

---

## Solicitudes Pendientes

<!-- Plantilla para nueva solicitud:

### Solicitud #[N] — [YYYY-MM-DD HH:MM]
**Agente:** [A/B/C/CUSTOM]
**Archivos:** [paths exactos]
**Razón:** [por qué necesita estos archivos]
**Urgencia:** ALTA / MEDIA / BAJA
**Estado:** EN COLA / ASIGNADO / COMPLETADO / CANCELADO

-->

---

## Historial de Turnos

| # | Fecha | Agente | Archivos | Duración | Estado |
|---|-------|--------|----------|----------|--------|
| — | — | — | — | — | — |

---

## Protocolo de Solicitud

### Para agentes que necesitan zona compartida:

```markdown
### Solicitud #[N] — [FECHA]
**Agente:** [tu agente]
**Archivos:** [paths exactos]
**Razón:** [por qué necesitas estos archivos]
**Urgencia:** ALTA / MEDIA / BAJA
**Estado:** EN COLA
```

### Para el Orquestador al asignar:

1. Verificar que no hay turno activo
2. Mover solicitud de "EN COLA" a "ASIGNADO"
3. Actualizar "Turno Activo" con los datos
4. Notificar al agente que puede comenzar
5. Establecer tiempo límite (máximo 30 min)

### Para el Orquestador al liberar:

1. Verificar que el agente terminó (confirmación o timeout)
2. Marcar turno como "COMPLETADO" en historial
3. Limpiar "Turno Activo"
4. Asignar siguiente turno en cola (si hay)
5. Notificar al siguiente agente

---

## Reglas de Turnos

1. **Máximo 30 minutos** por turno (extensible si no hay cola)
2. **Primero en solicitar, primero en atender** (salvo urgencia ALTA)
3. **Liberar inmediatamente** al terminar
4. **No tocar archivos** sin turno asignado
5. **Commit frecuente** mientras tienes el turno
6. **Notificar al Orquestador** al terminar

---

## Conflictos de Concurrencia

Si dos agentes necesitan los mismos archivos simultáneamente:

1. El Orquestador decide prioridad
2. El de menor prioridad espera o trabaja en otra cosa
3. Si es crítico → el Orquestador puede dividir los archivos
4. Documentar en ERRORS.md si es patrón recurrente

---

**FIN DEL SHARED QUEUE**

Guardar en: `[RUTA_PROYECTO]/.ai/coordinacion/SHARED_QUEUE.md`
