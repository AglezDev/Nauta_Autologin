# Tasks — Backlog Activo del Proyecto

> **⚠️ SOLO EL ORQUESTADOR (O) PUEDE MODIFICAR ESTE ARCHIVO**  
> Los agentes leen sus tareas asignadas y reportan progreso.

---

## Cómo usar este archivo

### Formato de tarea

```markdown
### [ID] — [Título descriptivo]

**Estado:** PENDIENTE | EN PROGRESO | EN REVISIÓN | COMPLETADO | BLOQUEADO
**Prioridad:** CRÍTICA | ALTA | MEDIA | BAJA
**Agente:** [A/B/C/CUSTOM]
**Estimado:** [X] horas
**Real:** [X] horas (completar al finalizar)

### Descripción
[Qué hay que hacer y por qué]

### Criterios de aceptación
- [ ] [Criterio 1]
- [ ] [Criterio 2]
- [ ] [Criterio 3]

### Dependencias
- [Tarea ID de la que depende, si aplica]

### Notas
[Información adicional, links, referencias]
```

---

## Sprint Actual — 2026-03-15 en adelante

### Por hacer (Backlog)

| ID | Tarea | Agente | Prioridad | Estimado |
|----|-------|--------|-----------|----------|
| TSK-001 | Encriptar credenciales (usar DPAPI o AES) | CUSTOM | ALTA | 4h |
| TSK-002 | Agregar logging estructurado | CUSTOM | MEDIA | 2h |
| TSK-003 | Implementar auto-reconexión | CUSTOM | ALTA | 3h |
| TSK-004 | Tests unitarios para Services | CUSTOM | MEDIA | 4h |
| TSK-005 | Validación de entrada robusta | CUSTOM | MEDIA | 2h |
| TSK-006 | Sistema de notificaciones mejoradas | CUSTOM | BAJA | 3h |

### En progreso

| ID | Tarea | Agente | Desde | Bloqueos |
|----|-------|--------|-------|----------|
| — | — | — | — | — |

### En revisión

| ID | Tarea | Agente | Revisor | Estado |
|----|-------|--------|---------|--------|
| — | — | — | — | — |

### Completado (este sprint)

| ID | Tarea | Agente | Completado | Real |
|----|-------|--------|------------|------|
| TSK-000 | Configurar entorno IA (PROMPT_0) | O | 2026-03-15 | 1h |

---

## Tareas Detalladas

### TSK-001 — Encriptar credenciales de usuario

**Estado:** PENDIENTE
**Prioridad:** ALTA
**Agente:** CUSTOM
**Estimado:** 4h

### Descripción
Actualmente las contraseñas se almacenan codificadas con Base64. Necesitamos usar encriptación más robusta para proteger las credenciales de los usuarios.

### Criterios de aceptación
- [ ] Usar DPAPI (Data Protection API) de Windows
- [ ] O usar AES-256 con clave derivada
- [ ] Mantener compatibilidad con usuarios existentes
- [ ] Actualizar ConfigurationService para encriptar/desencriptar

### Dependencias
- Ninguna

### Notas
- DPAPI es la opción preferida por estar integrada en Windows
- Alternativa: MAUI SecureStorage pero requiere trabajo extra

---

### TSK-002 — Agregar logging estructurado

**Estado:** PENDIENTE
**Prioridad:** MEDIA
**Agente:** CUSTOM
**Estimado:** 2h

### Descripción
Agregar sistema de logging para facilitar debugging y diagnóstico de problemas.

### Criterios de aceptación
- [ ] Usar Microsoft.Extensions.Logging
- [ ] Loggear: login attempts, network changes, errors
- [ ] Guardar logs en archivo con rotación
- [ ] Incluir timestamps y niveles

### Dependencias
- Ninguna

### Notas
- Ya tenemos Microsoft.Extensions.Logging.Debug agregado

---

### TSK-003 — Implementar auto-reconexión

**Estado:** PENDIENTE
**Prioridad:** ALTA
**Agente:** CUSTOM
**Estimado:** 3h

### Descripción
Implementar reconexión automática cuando se detecta que la conexión se perdió.

### Criterios de aceptación
- [ ] Detectar pérdida de conexión periódicamente
- [ ] Auto-reconectar con credenciales guardadas
- [ ] Notificar al usuario del intento
- [ ] Límite de reintentos configurables

### Dependencias
- TSK-001 (para seguridad de credenciales)

---

### TSK-004 — Tests unitarios para Services

**Estado:** PENDIENTE
**Prioridad:** MEDIA
**Agente:** CUSTOM
**Estimado:** 4h

### Descripción
Crear tests unitarios para los servicios existentes.

### Criterios de aceptación
- [ ] Tests para NautaAuthService
- [ ] Tests para ConfigurationService
- [ ] Tests para NetworkMonitorService
- [ ] Mocks para HttpClient y FileSystem

### Dependencias
- Ninguna

---

### TSK-005 — Validación de entrada robusta

**Estado:** PENDIENTE
**Prioridad:** MEDIA
**Agente:** CUSTOM
**Estimado:** 2h

### Descripción
Validar username (formato email nauta) y contraseña antes de guardar.

### Criterios de aceptación
- [ ] Validar formato email: usuario@nauta.com.cu
- [ ] Validar contraseña no vacía
- [ ] Mostrar errores de validación en UI
- [ ] Prevenir guardado de datos inválidos

### Dependencias
- Ninguna

---

### TSK-006 — Sistema de notificaciones mejoradas

**Estado:** PENDIENTE
**Prioridad:** BAJA
**Agente:** CUSTOM
**Estimado:** 3h

### Descripción
Mejorar el sistema de notificaciones existente.

### Criterios de evaluación
- [ ] Tipos de notificación: info, success, warning, error
- [ ] Notificaciones toast automáticas
- [ ] Historial de notificaciones
- [ ] Animaciones suaves

### Dependencias
- Ninguna

---

## Historial de Sprints

### Sprint 1 — 2026-03-15

**Completado:** 1 tarea  
**Velocidad:** 1 tarea

| ID | Tarea | Agente | Estado |
|----|-------|--------|--------|
| TSK-000 | Configurar entorno IA | O | COMPLETADO |

---

## Métricas del Proyecto

| Métrica | Valor |
|---------|-------|
| Total tareas | 6 |
| Completadas | 0 |
| En progreso | 0 |
| Bloqueadas | 0 |
| Velocidad promedio | — tareas/sprint |

---

**Última actualización:** 2026-03-15 por Orquestador
