# Launch Protocol — Protocolo de Lanzamiento de Subagentes

> **Propósito**: Instrucciones paso a paso para que el Orquestador lance y gestione múltiples subagentes en paralelo usando diferentes CLIs.

---

## 1. Configuración Inicial

### 1.1 Verificar CLIs disponibles

Antes de lanzar cualquier subagente, verificar qué CLIs están instalados:

```bash
# Verificar Qwen Code
qwen code --version

# Verificar OpenCode
opencode --version

# Verificar Gemini CLI
gemini --version

# Verificar Cursor (si aplica)
cursor --version
```

### 1.2 Variables de entorno requeridas

Asegurar que las siguientes variables estén configuradas:

```bash
# Para Qwen Code
QWEN_API_KEY=tu_api_key

# Para Gemini
GEMINI_API_KEY=tu_api_key

# Para OpenCode (según configuración)
OPENCODE_API_KEY=tu_api_key

# Ruta base del proyecto
PROJECT_ROOT=D:\PROYECTOS\nombre-proyecto
```

---

## 2. Comandos de Lanzamiento por CLI

### 2.1 Qwen Code

```bash
# Lanzar en ventana nueva (Windows)
start cmd /k "qwen code --prompt 'Lee [RUTA]/subagentes/AGENT_X.md y ejecuta el Protocolo de Inicio de Sesión'"

# Lanzar con contexto adicional
start cmd /k "qwen code --prompt 'Lee [RUTA]/subagentes/AGENT_X.md. Contexto adicional: [instrucción específica]'"

# Lanzar en modo silencioso (solo output)
start cmd /k "qwen code --no-interactive --prompt 'Lee [RUTA]/subagentes/AGENT_X.md'"
```

### 2.2 OpenCode

```bash
# Lanzar en ventana nueva (Windows)
start cmd /k "opencode --prompt 'Lee [RUTA]/subagentes/AGENT_X.md y ejecuta el Protocolo de Inicio de Sesión'"

# Lanzar con archivo de contexto
start cmd /k "opencode --context [RUTA]/coordinacion/SESSION_SYNC.md --prompt 'Lee [RUTA]/subagentes/AGENT_X.md'"

# Lanzar en modo agente
start cmd /k "opencode agent --prompt 'Lee [RUTA]/subagentes/AGENT_X.md'"
```

### 2.3 Gemini CLI

```bash
# Lanzar en ventana nueva (Windows)
start cmd /k "gemini --prompt 'Lee [RUTA]/subagentes/AGENT_X.md y ejecuta el Protocolo de Inicio de Sesión'"

# Lanzar con modo de proyecto
start cmd /k "gemini project --prompt 'Lee [RUTA]/subagentes/AGENT_X.md'"

# Lanzar con contexto de archivos
start cmd /k "gemini --files [RUTA]/coordinacion/SESSION_SYNC.md --prompt 'Lee [RUTA]/subagentes/AGENT_X.md'"
```

### 2.4 Cursor (si está disponible)

```bash
# Cursor no soporta lanzamiento por CLI directo
# Usar la UI de Cursor para abrir el proyecto y luego:
# 1. Abrir chat de agente (Ctrl+L)
# 2. Pegar: "Lee [RUTA]/subagentes/AGENT_X.md y ejecuta el Protocolo de Inicio de Sesión"
```

---

## 3. Plantillas de Lanzamiento por Agente

### 3.1 Lanzar Agente A (Backend/API)

```bash
# === QWEN CODE ===
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_A.md. Eres el Subagente A (Backend/API). Ejecuta tu Protocolo de Inicio de Sesión en orden: 1) Lee SESSION_LOG_A.md, 2) Lee SESSION_SYNC.md, 3) Lee TASKS.md filtrando tareas [A], 4) Lee CONTRACTS.md, 5) Lee CONVENTIONS.md. Luego reporta con el formato especificado.'"

# === OPENCODE ===
start cmd /k "opencode --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_A.md. Eres el Subagente A (Backend/API). Ejecuta tu Protocolo de Inicio de Sesión y reporta con el formato especificado.'"

# === GEMINI CLI ===
start cmd /k "gemini --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_A.md. Eres el Subagente A (Backend/API). Ejecuta tu Protocolo de Inicio de Sesión en orden y reporta con el formato especificado.'"
```

### 3.2 Lanzar Agente B (Frontend/UI)

```bash
# === QWEN CODE ===
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_B.md. Eres el Subagente B (Frontend/UI). Ejecuta tu Protocolo de Inicio de Sesión en orden: 1) Lee SESSION_LOG_B.md, 2) Lee SESSION_SYNC.md, 3) Lee TASKS.md filtrando tareas [B], 4) Lee CONTRACTS.md, 5) Lee CONVENTIONS.md. Luego reporta con el formato especificado.'"

# === OPENCODE ===
start cmd /k "opencode --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_B.md. Eres el Subagente B (Frontend/UI). Ejecuta tu Protocolo de Inicio de Sesión y reporta con el formato especificado.'"

# === GEMINI CLI ===
start cmd /k "gemini --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_B.md. Eres el Subagente B (Frontend/UI). Ejecuta tu Protocolo de Inicio de Sesión en orden y reporta con el formato especificado.'"
```

### 3.3 Lanzar Agente C (Tests/Infra)

```bash
# === QWEN CODE ===
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_C.md. Eres el Subagente C (Tests/Infra). Ejecuta tu Protocolo de Inicio de Sesión en orden: 1) Lee SESSION_LOG_C.md, 2) Lee SESSION_SYNC.md, 3) Lee TASKS.md filtrando tareas [C], 4) Lee CONTRACTS.md, 5) Lee CONVENTIONS.md. Luego reporta con el formato especificado.'"

# === OPENCODE ===
start cmd /k "opencode --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_C.md. Eres el Subagente C (Tests/Infra). Ejecuta tu Protocolo de Inicio de Sesión y reporta con el formato especificado.'"

# === GEMINI CLI ===
start cmd /k "gemini --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_C.md. Eres el Subagente C (Tests/Infra). Ejecuta tu Protocolo de Inicio de Sesión en orden y reporta con el formato especificado.'"
```

### 3.4 Lanzar Agente CUSTOM (Personalizado)

```bash
# === QWEN CODE ===
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_CUSTOM.md. Eres un Subagente CUSTOM. Ejecuta tu Protocolo de Inicio de Sesión según lo definido en tu instructivo y reporta con el formato especificado.'"

# === OPENCODE ===
start cmd /k "opencode --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_CUSTOM.md. Eres un Subagente CUSTOM. Ejecuta tu Protocolo de Inicio de Sesión y reporta con el formato especificado.'"

# === GEMINI CLI ===
start cmd /k "gemini --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_CUSTOM.md. Eres un Subagente CUSTOM. Ejecuta tu Protocolo de Inicio de Sesión según lo definido en tu instructivo.'"
```

---

## 4. Secuencia de Lanzamiento Recomendada

### 4.1 Para proyecto nuevo

```
TIEMPO 0:00 — Lanzar Orquestador (tú)
  └─ Leer AGENT_O.md
  └─ Reportar estado inicial

TIEMPO 0:05 — Lanzar Agente A (Backend)
  └─ Esperar confirmación de inicio (~2 min)
  └─ Verificar que reportó correctamente

TIEMPO 0:10 — Lanzar Agente B (Frontend)
  └─ Esperar confirmación de inicio (~2 min)
  └─ Verificar que reportó correctamente

TIEMPO 0:15 — Lanzar Agente C (Tests/Infra)
  └─ Esperar confirmación de inicio (~2 min)
  └─ Verificar que reportó correctamente

TIEMPO 0:20 — Inicio de trabajo paralelo
  └─ Checkpoint cada 15 minutos
  └─ Coordinar turnos para zonas compartidas
```

### 4.2 Para retomar proyecto existente

```
TIEMPO 0:00 — Leer estado consolidado
  └─ SESSION_SYNC.md
  └─ SESSION_LOG_*.md (todos)
  └─ ERRORS.md

TIEMPO 0:05 — Identificar agentes necesarios
  └─ ¿Hay bloqueos? → Lanzar solo agentes para desbloquear
  └─ ¿Trabajo normal? → Lanzar todos los agentes activos

TIEMPO 0:10 — Lanzar agentes en paralelo
  └─ Lanzar A, B, C simultáneamente (ya tienen contexto)
  └─ Cada uno lee su SESSION_LOG y retoma donde quedó

TIEMPO 0:15 — Inicio de trabajo paralelo
  └─ Checkpoint cada 15 minutos
```

---

## 5. Gestión de Ventanas/Terminales

### 5.1 Identificar cada terminal

Cada terminal lanzada debe ser identificable:

```
Terminal 1: [ORQUESTADOR] — qwen code (este CLI)
Terminal 2: [AGENTE A] — qwen code --prompt 'AGENT_A.md'
Terminal 3: [AGENTE B] — qwen code --prompt 'AGENT_B.md'
Terminal 4: [AGENTE C] — qwen code --prompt 'AGENT_C.md'
```

### 5.2 Comandos para gestionar ventanas

```bash
# Windows — Abrir terminal con título personalizado
start "AGENTE A - Backend" cmd /k "qwen code --prompt '...'"

# Windows — Abrir en posición específica (usando PowerShell)
powershell -Command "Start-Process cmd -ArgumentList '/k', 'qwen code --prompt ''...''' -WindowStyle Normal"

# Linux/Mac — Abrir terminal con título
gnome-terminal --title="AGENTE A - Backend" -- qwen code --prompt '...'

# Linux/Mac — iTerm2 en Mac
osascript -e 'tell app "iTerm" to activate' -e 'tell app "iTerm" to create window with default profile'
```

---

## 6. Monitoreo de Agentes Activos

### 6.1 Checkpoint cada 15 minutos

```markdown
## Checkpoint — [FECHA HORA]

### Estado de agentes
| Agente | Terminal | Estado | Actividad actual |
|--------|----------|--------|------------------|
| A | 2 | ✅ ACTIVO | Implementando endpoint /api/users |
| B | 3 | ✅ ACTIVO | Creando componente HomePage |
| C | 4 | ⏸️ ESPERA | Esperando turno para tests |

### Próximas acciones
- A: Continuar con endpoint (50% completo)
- B: Esperar contrato de A para continuar
- C: Turno asignado en 5 minutos
```

### 6.2 Detectar agente inactivo

Señales de que un agente está bloqueado o inactivo:

```
- No ha actualizado SESSION_LOG en >15 minutos
- No ha hecho commit en >20 minutos
- Terminal muestra error o prompt sin actividad
- Reportó estado [BLOCKED] en SESSION_LOG
```

**Acción correctiva**:
```
1. Leer SESSION_LOG del agente
2. Identificar causa del bloqueo
3. Si es técnico → buscar solución en ERRORS.md
4. Si es dependencia → coordinar con otro agente
5. Si es crítico → notificar al humano
```

---

## 7. Protocolo de Cierre Coordinado

### 7.1 Notificar preparación de cierre

```
[Comando a todos los agentes]

"ATENCIÓN: Preparar cierre de sesión en 5 minutos.

Por favor:
1. Terminar cambios en curso (o marcar como interrumpido)
2. Actualizar SESSION_LOG_*.md con handoff completo
3. Liberar locks en .locks/ si tienen alguno
4. Reportar estado final

Confirmar cuando estén listos para cerrar."
```

### 7.2 Verificar handoffs

Cada SESSION_LOG debe tener:

```markdown
## [FECHA] — Sesión [N]

### Completado esta sesión
- [x] [Tarea 1]
- [x] [Tarea 2]

### En progreso (INTERRUMPIDO)
- [ ] [Tarea] — [N]% completo
  - Archivo: [path]
  - Línea: [N]
  - Qué falta: [descripción]

### Próximo paso exacto
1. [Paso 1 con archivo y línea]
2. [Paso 2]

### Handoff
[3-5 líneas para retomar]
```

### 7.3 Consolidar estado

```bash
# Verificar que no haya locks pendientes
dir .locks\*.lock

# Si hay locks → forzar liberación o contactar agente
del .locks\*.lock  # Solo si el agente ya cerró

# Actualizar SESSION_SYNC.md con estado final
# Actualizar TASKS.md con progreso
```

### 7.4 Cerrar terminales

```bash
# Windows — Cerrar terminal por nombre de ventana
taskkill /FI "WINDOWTITLE eq AGENTE A*" /T /F

# O simplemente cerrar manualmente cada ventana
# O dejar que el usuario las cierre si quiere mantener sesión
```

---

## 8. Solución de Problemas

### Problema 1: Agente no inicia

```
Causas posibles:
- CLI no está instalado o no está en PATH
- API key no configurada
- Prompt mal formado
- Archivo AGENT_X.md no existe

Solución:
1. Verificar instalación: qwen code --version
2. Verificar API key: echo %QWEN_API_KEY%
3. Verificar ruta del archivo: dir subagentes\AGENT_A.md
4. Simplificar prompt y reintentar
```

### Problema 2: Agente inicia pero no reporta

```
Causas posibles:
- No leyó el archivo AGENT_X.md completo
- No entendió el protocolo de inicio
- Se bloqueó en la lectura de algún archivo

Solución:
1. Esperar 2 minutos (puede estar leyendo)
2. Si no reporta → Reenviar prompt más simple
3. Si persiste → Cerrar y relanzar con instrucciones explícitas
```

### Problema 3: Múltiples agentes escriben el mismo archivo

```
Causa: No respetaron dominios o locks

Solución inmediata:
1. PAUSAR ambos agentes
2. Leer SESSION_LOG de ambos
3. Comparar cambios con git diff
4. Decidir qué versión mantener
5. Documentar en ERRORS.md
6. Reanudar con advertencia

Prevención:
- Reforzar protocolo de locks
- Verificar SHARED_QUEUE.md antes de asignar turnos
- Checkpoint más frecuentes (cada 10 min)
```

### Problema 4: Terminal se cierra inesperadamente

```
Solución:
1. Leer SESSION_LOG del agente (debería estar actualizado)
2. Si el handoff está incompleto → intentar recuperar contexto
3. Relanzar agente con instrucción: "Tu sesión anterior se interrumpió. Lee tu SESSION_LOG para retomar donde quedaste."
4. Verificar que no haya cambios perdidos (git status)
```

---

## 9. Comandos Rápidos de Referencia

```bash
# === LANZAMIENTO RÁPIDO (copiar y pegar) ===

# Lanzar Agente A con Qwen
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_A.md y ejecuta el Protocolo de Inicio'"

# Lanzar Agente B con Qwen
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_B.md y ejecuta el Protocolo de Inicio'"

# Lanzar Agente C con Qwen
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\[PROYECTO]\subagentes\AGENT_C.md y ejecuta el Protocolo de Inicio'"

# === VERIFICACIÓN ===

# Ver agentes activos (por ventanas)
tasklist /FI "WINDOWTITLE eq *AGENTE*"

# Ver locks activos
dir .locks\*.lock

# Ver estado de git
git status

# === CIERRE ===

# Cerrar todas las terminales de agentes
taskkill /FI "WINDOWTITLE eq *AGENTE*" /T /F
```

---

## 10. Checklist de Lanzamiento

```
[ ] CLIs verificados y funcionando
[ ] API keys configuradas
[ ] Ruta del proyecto confirmada
[ ] Archivos AGENT_*.md existen y están actualizados
[ ] SESSION_SYNC.md existe (o crear si es proyecto nuevo)
[ ] SESSION_LOG_*.md existen (o crear si es proyecto nuevo)
[ ] Directorio .locks/ existe
[ ] TASKS.md tiene tareas definidas
[ ] Humano confirmó qué agentes lanzar y con qué CLI
```

---

**FIN DEL PROTOCOLO DE LANZAMIENTO**

Guardar en: `[RUTA_PROYECTO]/.ai/orquestador/LAUNCH_PROTOCOL.md`
