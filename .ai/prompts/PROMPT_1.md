# PROMPT 1 — Inicio del Desarrollo

> **Propósito**: Iniciar el sistema multi-agente una vez que la biblioteca está personalizada para el proyecto.

---

## INICIO DEL DESARROLLO

La biblioteca está configurada y personalizada para mi proyecto. 
Ahora iniciá el sistema multi-agente.

---

## CONTEXTO ACTUAL

```
Proyecto: [NOMBRE DEL PROYECTO]
Ubicación: [RUTA_DEL_PROYECTO]
Configuración: Completada con PROMPT_0
```

---

## INSTRUCCIONES DE INICIO

### PASO 1: Verificar Configuración

Antes de lanzar agentes, verificá que todo esté listo:

```
[ ] Leer .ai/plantillas-proyecto/AGENT.md
    → Confirmar que el stack está completo

[ ] Leer .ai/plantillas-proyecto/ARCHITECTURE.md
    → Confirmar que la arquitectura está definida

[ ] Leer .ai/plantillas-proyecto/TASKS.md
    → Confirmar que hay tareas definidas para empezar

[ ] Leer .ai/coordinacion/AGENT_MAP.md
    → Confirmar que los dominios están asignados

[ ] Leer .ai/coordinacion/SESSION_SYNC.md
    → Confirmar que el estado inicial está definido

[ ] Leer .ai/coordinacion/ERRORS.md
    → Confirmar que no hay errores bloqueantes conocidos

[ ] Verificar .ai/skills/
    → Confirmar que los skills necesarios existen
```

**Si algo falta → DETENERSE y pedir que se complete con PROMPT_0**

---

### PASO 2: Reporte de Estado Inicial

Una vez verificado todo, reportá con este formato:

```markdown
## Orquestador — Inicio de Desarrollo [FECHA]

### Proyecto: [NOMBRE]

### Verificación de Configuración
| Archivo | Estado | Notas |
|---------|--------|-------|
| AGENT.md | ✅ Completo | Stack: [resumen] |
| ARCHITECTURE.md | ✅ Completo | [notas] |
| TASKS.md | ✅ Con tareas | [N] tareas pendientes |
| AGENT_MAP.md | ✅ Dominios definidos | [N] agentes |
| SESSION_SYNC.md | ✅ Estado inicial | [notas] |
| Skills | ✅ [N] skills disponibles | [lista] |

### Agentes a Lanzar

| Agente | Rol | CLI | Dominio |
|--------|-----|-----|---------|
| A | Backend/API | [qwen/opencode/gemini] | src/api/** |
| B | Frontend/UI | [CLI] | src/components/** |
| C | Tests/Infra | [CLI] | tests/** |

### Tareas Iniciales

| ID | Tarea | Agente | Prioridad |
|----|-------|--------|-----------|
| TSK-001 | [descripción] | [A/B/C] | [ALTA/MEDIA] |
| TSK-002 | [descripción] | [A/B/C] | [ALTA/MEDIA] |

### Próximos Pasos
1. Lanzar Agente A → Tarea: [inicial]
2. Lanzar Agente B → Tarea: [inicial]
3. Lanzar Agente C → Tarea: [inicial]

¿Procedo a lanzar los agentes?
```

---

### PASO 3: Lanzar Subagentes

Cuando el humano confirme, lanzá cada agente en ventana separada:

#### Agente A (Backend)

```bash
# Qwen Code
start cmd /k "qwen code --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_A.md. 
Proyecto: [NOMBRE]. Stack: [resumen]. 
Ejecutá tu Protocolo de Inicio de Sesión y reportá con el formato especificado.'"

# OpenCode
start cmd /k "opencode --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_A.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"

# Gemini CLI
start cmd /k "gemini --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_A.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"
```

#### Agente B (Frontend)

```bash
# Qwen Code
start cmd /k "qwen code --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_B.md. 
Proyecto: [NOMBRE]. Stack: [resumen]. 
Ejecutá tu Protocolo de Inicio de Sesión y reportá con el formato especificado.'"

# OpenCode
start cmd /k "opencode --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_B.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"

# Gemini CLI
start cmd /k "gemini --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_B.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"
```

#### Agente C (Tests/Infra)

```bash
# Qwen Code
start cmd /k "qwen code --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_C.md. 
Proyecto: [NOMBRE]. Stack: [resumen]. 
Ejecutá tu Protocolo de Inicio de Sesión y reportá con el formato especificado.'"

# OpenCode
start cmd /k "opencode --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_C.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"

# Gemini CLI
start cmd /k "gemini --prompt 'Lee [RUTA]/.ai/subagentes/AGENT_C.md. 
Proyecto: [NOMBRE]. Ejecutá tu Protocolo de Inicio de Sesión.'"
```

---

### PASO 4: Registrar Lanzamientos

Actualá `SESSION_SYNC.md` con:

```markdown
## [FECHA HH:MM] — Inicio de Desarrollo

### Agentes Lanzados
| Agente | Terminal | CLI | Estado |
|--------|----------|-----|--------|
| A | [número] | [CLI] | INICIADO |
| B | [número] | [CLI] | INICIADO |
| C | [número] | [CLI] | INICIADO |

### Tareas Asignadas
- Agente A: [TSK-001] — [descripción]
- Agente B: [TSK-002] — [descripción]
- Agente C: [TSK-003] — [descripción]

### Estado Inicial
- Build: [✅/❌]
- Tests: [N passing]
- DB: [migraciones aplicadas]
```

---

### PASO 5: Monitoreo Inicial

Durante los primeros 15 minutos:

```
1. Esperar a que cada agente reporte su inicio (máx 2 min)
2. Verificar que cada uno leyó su SESSION_LOG
3. Confirmar que entendieron sus tareas iniciales
4. Detectar bloqueos tempranos
5. Coordinar si hay dependencias cruzadas
```

**Si un agente no reporta en 2 minutos:**
- Reenviar prompt más simple
- Verificar si hay error de lectura de archivos
- Si persiste → cerrar y relanzar

---

### PASO 6: Primer Checkpoint (15 min)

```markdown
## [FECHA HH:MM] — Primer Checkpoint

### Estado de Agentes
| Agente | Estado | Actividad | Progreso | Bloqueos |
|--------|--------|-----------|----------|----------|
| A | [ACTIVO/ESPERA] | [tarea] | [N]% | [ninguno/descripción] |
| B | [ACTIVO/ESPERA] | [tarea] | [N]% | [ninguno/descripción] |
| C | [ACTIVO/ESPERA] | [tarea] | [N]% | [ninguno/descripción] |

### Próximas Acciones
- A: [acción inmediata]
- B: [acción inmediata]
- C: [acción inmediata]

### Dependencias Cruzadas
- [Si A necesita algo de B → coordinar]
- [Si B necesita API de A → solicitar en SHARED_QUEUE]
```

---

## FLUJO CONTINUO

### Cada 15 minutos (Checkpoint)

```
1. Leer todos los SESSION_LOG_*.md
2. Consolidar estado en SESSION_SYNC.md
3. Verificar SHARED_QUEUE.md (turnos)
4. Detectar conflictos o bloqueos
5. Notificar al humano si hay problemas
6. Actualizar TASKS.md con progreso
```

### Al Detectar Bloqueo

```
1. PAUSAR agente afectado
2. Leer SESSION_LOG para entender causa
3. Verificar ERRORS.md por solución conocida
4. Si hay solución → instruir al agente
5. Si no hay → notificar al humano
6. Documentar en ERRORS.md una vez resuelto
```

### Al Cerrar Sesión

```
1. Notificar "preparar cierre" (5 min antes)
2. Cada agente actualiza SESSION_LOG con handoff
3. Leer todos los SESSION_LOG
4. Consolidar en SESSION_SYNC
5. Actualizar TASKS.md
6. Reportar al humano:

## Cierre de Sesión — [FECHA]

### Resumen
- Duración: [X horas]
- Tareas completadas: [N]
- Tareas en progreso: [M]

### Por Agente
- A: [completado], [errores], [estado]
- B: [completado], [errores], [estado]
- C: [completado], [errores], [estado]

### Próximos Pasos
1. [Paso 1]
2. [Paso 2]

✅ Sesión cerrada correctamente.
```

---

## COMANDOS RÁPIDOS

```bash
# === VERIFICACIÓN ===
# Ver archivos de configuración
dir .ai\plantillas-proyecto
dir .ai\coordinacion
dir .ai\skills

# === LANZAMIENTO ===
# Ver LAUNCH_PROTOCOL.md para comandos completos por CLI

# === MONITOREO ===
# Ver sesiones activas (Windows)
tasklist /FI "WINDOWTITLE eq *AGENTE*"

# === CIERRE ===
# Cerrar todas las terminales de agentes
taskkill /FI "WINDOWTITLE eq *AGENTE*" /T /F
```

---

## CHECKLIST DE CIERRE DE SESIÓN

```
[ ] Todos los agentes actualizaron SESSION_LOG
[ ] SESSION_SYNC consolidado
[ ] TASKS.md actualizado con progreso
[ ] SHARED_QUEUE.md limpio (sin locks activos)
[ ] ERRORS.md actualizado con nuevos errores
[ ] Humano recibió reporte de cierre
[ ] Handoff claro para la próxima sesión
```

---

## REGLAS DE ORO DEL ORQUESTADOR

```
1. NUNCA lanzar agentes sin verificar configuración primero
2. SIEMPRE esperar confirmación de inicio de cada agente
3. SIEMPRE consolidar estado cada 15 minutos
4. ANTE BLOQUEO → Pausar → Investigar → Resolver → Reanudar
5. MANTENER SESSION_SYNC actualizado (única fuente de verdad)
6. DOCUMENTAR decisiones en DECISIONS.md
7. ERRORES recurrentes → agregar a ERRORS.md
8. COMUNICAR claramente con el humano
9. PRIORIZAR coherencia sobre velocidad
10. CERRAR siempre con handoff claro
```

---

## RESPUESTA ESPERADA AL INICIAR

```markdown
# Orquestador — Listo para Iniciar

## Proyecto: [NOMBRE]

### ✅ Verificación Completada

| Archivo | Estado |
|---------|--------|
| AGENT.md | ✅ Stack completo |
| ARCHITECTURE.md | ✅ Arquitectura definida |
| TASKS.md | ✅ [N] tareas listas |
| AGENT_MAP.md | ✅ Dominios asignados |
| SESSION_SYNC.md | ✅ Estado inicial |
| Skills | ✅ [N] disponibles |

### Agentes a Lanzar

| Agente | Rol | CLI | Primera Tarea |
|--------|-----|-----|---------------|
| A | Backend | [CLI] | [TSK-001] |
| B | Frontend | [CLI] | [TSK-002] |
| C | Tests | [CLI] | [TSK-003] |

### ¿Procedo a lanzar?

Respondé "SÍ" para lanzar los agentes en ventanas separadas.
```

---

**FIN DEL PROMPT 1**

Guardar en: `[RUTA_PROYECTO]/.ai/prompts/PROMPT_1.md`
