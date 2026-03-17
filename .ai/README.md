# AI Project Library — Biblioteca de Proyecto Asistido por IA

> **Compendio completo de archivos de configuración para lanzar proyectos de desarrollo asistidos por múltiples agentes de IA trabajando en paralelo.**

---

## 📖 ¿Qué es esto?

Esta biblioteca contiene todo lo necesario para configurar un sistema de **desarrollo multi-agente** donde:

- Un **Orquestador** coordina el trabajo
- Múltiples **Subagentes** especializados trabajan en paralelo
- Cada agente tiene **dominios exclusivos** para evitar conflictos
- Hay **coordinación explícita** para zonas compartidas
- La **memoria persistente** permite retomar trabajo entre sesiones

**Adaptable a cualquier proyecto, stack o equipo.**

---

## 📁 Estructura

```
ai-project-library/
│
├── README.md                   ← Este archivo
│
├── prompts/
│   ├── PROMPT_0.md             ← Especificación inicial (personalizar proyecto)
│   └── PROMPT_1.md             ← Inicio del desarrollo (lanzar agentes)
│
├── orquestador/
│   ├── AGENT_O.md              ← Instructivo del Orquestador
│   └── LAUNCH_PROTOCOL.md      ← Cómo lanzar subagentes
│
├── subagentes/
│   ├── AGENT_A.md              ← Subagente A (Backend/API)
│   ├── AGENT_B.md              ← Subagente B (Frontend/UI)
│   ├── AGENT_C.md              ← Subagente C (Tests/Infra)
│   └── AGENT_CUSTOM.md         ← Plantilla para agente personalizado
│
├── coordinacion/
│   ├── AGENT_MAP.md            ← Ownership de dominios y estado
│   ├── SESSION_SYNC.md         ← Estado global del proyecto
│   ├── SESSION_LOG_A.md        ← Bitácora del Agente A
│   ├── SESSION_LOG_B.md        ← Bitácora del Agente B
│   ├── SESSION_LOG_C.md        ← Bitácora del Agente C
│   ├── SHARED_QUEUE.md         ← Cola de turnos (zona compartida)
│   ├── CONTRACTS.md            ← Interfaces entre dominios
│   ├── DECISIONS.md            ← Registro de decisiones (ADRs)
│   └── ERRORS.md               ← Errores conocidos y soluciones
│
├── skills/
│   ├── api-design-patterns.md  ← Patrones de diseño de API
│   ├── testing-workflow.md     ← Workflow de tests
│   ├── git-advanced-workflows.md ← Git avanzado
│   ├── security-checklist.md   ← Checklist de seguridad
│   ├── database-migrations.md  ← Migraciones de DB
│   └── error-handling-patterns.md ← Manejo de errores
│
└── plantillas-proyecto/
    ├── AGENT.md                ← Configuración base del proyecto
    ├── ARCHITECTURE.md         ← Arquitectura del sistema
    ├── CONVENTIONS.md          ← Convenciones de código
    ├── TASKS.md                ← Backlog activo
    ├── TESTING.md              ← Estrategia de pruebas
    └── ENV_STATE.md            ← Estado del entorno
```

---

## 🚀 Inicio Rápido

### Paso 0: Personalizar para tu proyecto

**Primero**, ejecutá el PROMPT_0 para adaptar la biblioteca:

1. Copiá la biblioteca a tu proyecto:
   ```bash
   cp -r ai-project-library/ D:\PROYECTOS\tu-proyecto\.ai\
   ```

2. Abrí tu CLI de IA y ejecutá:
   ```
   Lee D:\PROYECTOS\tu-proyecto\.ai\prompts\PROMPT_0.md
   ```

3. Completá las 7 secciones de la especificación con los datos de tu proyecto

4. La IA analizará y modificará todos los archivos de configuración

5. Respondé las preguntas de la IA y confirmá los cambios

### Paso 1: Copiar al proyecto

```bash
# Si ya completaste el PROMPT_0, la biblioteca está personalizada
# Verificá que los archivos estén actualizados
```

### Paso 2: Iniciar el desarrollo

```bash
# Abrí tu CLI de IA preferido (Orquestador)
qwen code
# o
opencode
# o
gemini cli

# Instrucción de inicio:
"Lee D:\PROYECTOS\tu-proyecto\.ai\prompts\PROMPT_1.md"
```

### Paso 3: El Orquestador lanza subagentes

El Orquestador abrirá ventanas/terminales adicionales e iniciará cada subagente:

```bash
# El Orquestador ejecutará comandos como:
start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\tu-proyecto\.ai\subagentes\AGENT_A.md...'"

start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\tu-proyecto\.ai\subagentes\AGENT_B.md...'"

start cmd /k "qwen code --prompt 'Lee D:\PROYECTOS\tu-proyecto\.ai\subagentes\AGENT_C.md...'"
```

---

## 📋 Flujo de Trabajo Diario

```
┌─────────────────────────────────────────────────────────────┐
│                    INICIO DE SESIÓN                         │
├─────────────────────────────────────────────────────────────┤
│ 1. Humano abre CLI del Orquestador                         │
│ 2. Orquestador lee SESSION_SYNC.md (estado global)         │
│ 3. Orquestador lee SESSION_LOG_*.md (handoffs)             │
│ 4. Orquestador lanza subagentes en ventanas separadas      │
│ 5. Cada agente lee su SESSION_LOG y retoma donde quedó     │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                    TRABAJO EN PARALELO                      │
├─────────────────────────────────────────────────────────────┤
│ Agente A: Backend (dominio exclusivo)                      │
│ Agente B: Frontend (dominio exclusivo)                     │
│ Agente C: Tests/Infra (dominio exclusivo)                  │
│                                                             │
│ Checkpoint cada 15 minutos:                                │
│ - Cada agente actualiza su SESSION_LOG                     │
│ - Orquestador consolida en SESSION_SYNC                    │
│ - Coordinación de zonas compartidas                        │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                    CIERRE DE SESIÓN                         │
├─────────────────────────────────────────────────────────────┤
│ 1. Orquestador notifica "preparar cierre"                  │
│ 2. Cada agente actualiza SESSION_LOG con handoff           │
│ 3. Orquestador consolida estado en SESSION_SYNC            │
│ 4. Orquestador actualiza TASKS.md con progreso             │
│ 5. Reporte final al humano                                 │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎯 Roles de Agentes

### Orquestador (O)

| Responsabilidad | Descripción |
|-----------------|-------------|
| Coordinación | Gestionar trabajo de todos los agentes |
| Estado global | Mantener SESSION_SYNC actualizado |
| Conflictos | Resolver conflictos de concurrencia |
| Lanzamiento | Abrir ventanas de subagentes |
| Consolidación | Unificar progreso al cierre |

**Archivos que modifica:** `SESSION_SYNC.md`, `AGENT_MAP.md`, `SHARED_QUEUE.md`, `DECISIONS.md`, `ERRORS.md`, `TASKS.md`

---

### Agente A (Backend/API)

| Responsabilidad | Descripción |
|-----------------|-------------|
| APIs | Endpoints REST/GraphQL |
| Servicios | Lógica de negocio |
| Modelos | Estructuras de datos |
| Base de datos | Migraciones, queries |

**Dominio exclusivo:** `src/api/**`, `src/services/**`, `src/models/**`, `migrations/**`

---

### Agente B (Frontend/UI)

| Responsabilidad | Descripción |
|-----------------|-------------|
| Componentes | UI reusable |
| Páginas | Vistas/rutas |
| Estado | Store, contexto |
| Estilos | CSS, Tailwind |

**Dominio exclusivo:** `src/components/**`, `src/pages/**`, `src/hooks/**`, `src/stores/**`

---

### Agente C (Tests/Infra)

| Responsabilidad | Descripción |
|-----------------|-------------|
| Tests | Unitarios, integración, E2E |
| CI/CD | Pipelines, workflows |
| Docker | Contenedores, compose |
| Scripts | Utilidades de desarrollo |

**Dominio exclusivo:** `tests/**`, `.github/workflows/**`, `docker-compose.yml`, `scripts/**`

---

## 🔐 Sistema de Coordinación

### Dominios Exclusivos

Cada agente tiene **ownership exclusivo** de ciertos paths. Puede escribir sin coordinación:

```
Agente A: src/api/**          ← Solo A toca
Agente B: src/components/**   ← Solo B toca
Agente C: tests/**            ← Solo C toca
```

### Zona Compartida

Algunos paths son compartidos y requieren **turno**:

| Path | Protocolo |
|------|-----------|
| `src/types/**` | Solicitar turno en SHARED_QUEUE.md |
| `src/utils/**` | Solicitar turno en SHARED_QUEUE.md |
| `package.json` | Solo Orquestador autoriza cambios |

### Sistema de Turnos

1. Agente solicita turno en `SHARED_QUEUE.md`
2. Orquestador asigna turno (si está libre)
3. Agente trabaja con lock temporal
4. Agente libera turno al terminar
5. Orquestador asigna siguiente en cola

---

## 🧠 Memoria Persistente

### Archivos de Persistencia

| Archivo | Propósito | Duración |
|---------|-----------|----------|
| `SESSION_SYNC.md` | Estado global | Corto plazo (sesión actual) |
| `SESSION_LOG_*.md` | Handoff por agente | Corto/Medio (últimas sesiones) |
| `ERRORS.md` | Errores conocidos | Largo plazo (hasta resolver) |
| `TASKS.md` | Backlog | Todo el proyecto |
| `DECISIONS.md` | ADRs | Permanente |
| `CONTRACTS.md` | Interfaces | Mientras dure el proyecto |

### Handoff Efectivo

Cada `SESSION_LOG_*.md` debe incluir al cerrar:

```markdown
## [FECHA] — Sesión [N]

### Completado esta sesión
- [x] [Tarea] — Archivo: [path]

### En progreso (INTERRUMPIDO)
- [ ] [Tarea] — [N]% completo
  - Archivo: [path exacto]
  - Línea: [N]
  - Qué falta: [descripción]
  - NO tocar: [qué no modificar]

### Próximo paso exacto
1. [Paso 1 con archivo y línea]
2. [Paso 2]

### Handoff
[3-5 líneas para alguien que no estuvo]
```

---

## 🛠️ Skills (Habilidades Reusables)

La carpeta `skills/` contiene patrones y workflows reusables:

| Skill | Cuándo usar |
|-------|-------------|
| `api-design-patterns.md` | Crear nuevos endpoints |
| `testing-workflow.md` | Escribir tests |
| `git-advanced-workflows.md` | Resolver conflictos, rebase |
| `security-checklist.md` | Antes de cada PR |
| `database-migrations.md` | Cambios de schema |
| `error-handling-patterns.md` | Manejo de errores |

### Usar una Skill

```markdown
# En el prompt del agente:

"Para implementar este endpoint, usa la skill 'api-design-patterns.md' 
como referencia. Sigue los patrones de validación, response format 
y error handling descritos allí."
```

---

## 📊 Métricas de Éxito

| Métrica | Objetivo | Cómo medir |
|---------|----------|------------|
| **Throughput** | N tareas/semana | TASKS.md completadas |
| **Calidad** | <5% bugs en producción | ERRORS.md |
| **Coordinación** | 0 conflictos no resueltos | SESSION_SYNC |
| **Velocidad** | <2h bloqueo máximo | Tiempo en BLOCKED |
| **Documentación** | 100% handoffs completos | SESSION_LOG |

---

## 🔧 Adaptación a tu Proyecto

### Proyecto Nuevo

1. Copiar toda la biblioteca
2. Personalizar `plantillas-proyecto/*` con stack real
3. Definir dominios en `AGENT_MAP.md`
4. Crear TASKS.md con primeras tareas
5. Lanzar Orquestador

### Proyecto Existente

1. Copiar biblioteca a `.ai/`
2. Leer código existente para entender estructura
3. Actualizar `AGENT_*.md` con paths reales
4. Documentar arquitectura en `ARCHITECTURE.md`
5. Empezar con Orquestador + 1 subagente
6. Agregar más agentes gradualmente

### Equipo con Humanos

1. Humanos pueden tomar rol de cualquier agente
2. Humanos revisan TASKS.md y asignan prioridades
3. Humanos aprueban decisiones en DECISIONS.md
4. Humanos hacen code review de PRs

---

## ⚠️ Reglas de Oro

```
1. NUNCA modificar archivos fuera de tu dominio sin aprobación
2. SIEMPRE actualizar SESSION_LOG antes de cerrar
3. SIEMPRE verificar SHARED_QUEUE antes de tocar zona compartida
4. ANTE CONFLICTO → Pausar → Investigar → Resolver → Reanudar
5. MANTENER SESSION_SYNC actualizado (única fuente de verdad)
6. CHECKPOINT cada 15 minutos en trabajo paralelo
7. DOCUMENTAR decisiones en DECISIONS.md
8. ERRORES recurrentes → agregar a ERRORS.md
9. COMUNICA claramente con el humano
10. PRIORIZAR coherencia sobre velocidad
```

---

## 📚 Recursos Adicionales

### Archivos Clave para Leer

| Archivo | Quién lee | Cuándo |
|---------|-----------|--------|
| `AGENT_O.md` | Orquestador | Inicio de sesión |
| `AGENT_A.md`, `B.md`, `C.md` | Subagentes | Inicio de sesión |
| `SESSION_SYNC.md` | Todos | Inicio de sesión |
| `SESSION_LOG_*.md` | Cada agente | Inicio de sesión |
| `CONTRACTS.md` | Todos | Antes de consumir interfaces |
| `ERRORS.md` | Todos | Antes de empezar (evitar errores conocidos) |
| `TASKS.md` | Todos | Para saber qué hacer |

### Comandos del Orquestador

```bash
# Ver LAUNCH_PROTOCOL.md para comandos completos

# Lanzar Agente A
start cmd /k "qwen code --prompt 'Lee [RUTA]/subagentes/AGENT_A.md...'"

# Lanzar Agente B
start cmd /k "qwen code --prompt 'Lee [RUTA]/subagentes/AGENT_B.md...'"

# Lanzar Agente C
start cmd /k "qwen code --prompt 'Lee [RUTA]/subagentes/AGENT_C.md...'"
```

---

## 🤝 Contribuciones

Esta biblioteca es una plantilla base. Adapta según las necesidades de tu proyecto:

- Agrega más agentes en `subagentes/AGENT_CUSTOM.md`
- Crea skills específicas de tu dominio en `skills/`
- Modifica convenciones en `CONVENTIONS.md`
- Agrega patrones específicos en `ARCHITECTURE.md`

---

**Versión:** 1.0.0  
**Última actualización:** 2026-03-14  
**Licencia:** Libre uso y adaptación
