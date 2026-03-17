# PROMPT 0 — Especificación Inicial del Proyecto

> **Propósito**: Analizar el proyecto nuevo y adaptar toda la biblioteca de IA a las necesidades específicas del proyecto.

---

## ESPECIFICACIÓN INICIAL DEL PROYECTO

Necesito que analices mi proyecto y me recomiendes todo.

---

## SECCIÓN 1: DESCRIPCIÓN DEL PROYECTO

```
Nombre del Proyecto: [COMPLETAR]
Descripción: [qué va a hacer en 2-3 oraciones]
Objetivo Principal: [cuál es el objetivo de negocio]
Cliente/Usuario: [quién lo usa]
```

**Ejemplo:**
```
Nombre: DataAnalyticsAPI
Descripción: Plataforma SaaS para que startups trackeen eventos y hagan 
             análisis de datos en tiempo real
Objetivo: Procesar 1M eventos/segundo con latencia < 200ms
Cliente: Startups y empresas de analytics
```

---

## SECCIÓN 2: RESTRICCIONES Y REQUERIMIENTOS

```
Timeline/Deadline: [cuándo debe estar listo]
Presupuesto: [si hay restricción de costos]
Escalabilidad: [1K users o 1M events/sec o cuánto]
Performance: [latencia requerida, throughput, uptime]
Seguridad: [GDPR, encriptación, autenticación]
```

**Ejemplo:**
```
Timeline: 3 meses para MVP
Presupuesto: $50K/mes en infraestructura
Escalabilidad: 1M eventos/segundo
Performance: < 200ms p99, 99.9% uptime
Seguridad: GDPR compliant, JWT auth
```

---

## SECCIÓN 3: STACK ACTUAL O PREFERIDO

```
Backend: [Python, Node.js, Go, Java, etc]
Frontend: [React, Vue, Angular, etc - si aplica]
Base de Datos: [PostgreSQL, MongoDB, etc - o "no sé"]
Cache: [Redis, Memcached, etc - o "no sé"]
Infrastructure: [AWS, GCP, Azure, Docker, K8s, etc]
Testing: [pytest, jest, etc - o "no sé"]
```

**Ejemplo:**
```
Backend: Python (preferencia)
Frontend: React (SPA)
BD: PostgreSQL (ACID importante)
Cache: Redis (needed)
Infra: AWS + Docker + maybe K8s later
Testing: pytest
```

---

## SECCIÓN 4: CONTEXTO DEL NEGOCIO

```
Modelo de Pricing: [free, freemium, enterprise, etc]
Entidades Principales: [User, Workspace, Event, etc - si existen]
Reglas de Negocio Clave: [aislación de datos, límites, etc]
Integraciones Externas: [Stripe, SendGrid, etc]
```

**Ejemplo:**
```
Pricing: Freemium ($0 / $29 / $99)
Entidades: Workspace, User, Project, Event, Dashboard
Reglas: Workspace isolation, 100K/1M/unlimited events por plan
Integraciones: Stripe (pagos), SendGrid (email)
```

---

## SECCIÓN 5: EQUIPO Y SKILLS DISPONIBLES

```
¿Cuántos CLIs/Agentes IA van a trabajar? [1, 2, 3+]
Qué hace cada uno? [Backend, Frontend, DevOps, etc]
```

**Ejemplo:**
```
CLI 1: Backend Engineer (authentication, APIs, BD)
CLI 2: Frontend Engineer (React, dashboards)
CLI 3: DevOps (infrastructure, monitoring)
```

---

## SECCIÓN 6: PREGUNTAS ABIERTAS

```
¿Hay algo que no sabés y necesitás recomendación?
- ¿Qué BD? (PostgreSQL vs MongoDB)
- ¿Cómo estructurar el código?
- ¿Qué testing strategy?
- ¿Message queues?
- ¿Caching strategy?
- ¿Monitoring/Logging?
```

**Ejemplo:**
```
- No sé si usar PostgreSQL o MongoDB
- No sé si necesito un message queue (Kafka, RabbitMQ)
- No sé qué logging strategy es mejor
```

---

## SECCIÓN 7: MCPs Y HERRAMIENTAS EXTERNAS

```
¿Tienes integración con?
- Google Calendar, Gmail, etc
- Slack, Discord, etc
- GitHub, GitLab, etc
- Servicios específicos

O ¿Necesitás que la IA recomiende?
```

---

## INSTRUCCIONES PARA LA IA

Después de leer la especificación completada, **HACÉ ESTO**:

### 1. ANALIZÁ Y SUGERÍ

- [ ] Stack recomendado (si falta algo)
- [ ] Estructura de BD sugerida
- [ ] Skills personalizados que vamos a necesitar
- [ ] MCPs útiles (Google Drive, Gmail, GitHub, etc)
- [ ] Archivos especializados a agregar

### 2. MODIFICÁ ESTOS ARCHIVOS con tu análisis

- [ ] `.ai/plantillas-proyecto/AGENT.md` → actualizar rol/experiencia si es específico
- [ ] `.ai/plantillas-proyecto/CONVENTIONS.md` → agregar estándares del stack
- [ ] `.ai/plantillas-proyecto/ARCHITECTURE.md` → con entidades y reglas reales
- [ ] `.ai/plantillas-proyecto/ENV_STATE.md` → con variables correctas
- [ ] `.ai/plantillas-proyecto/TASKS.md` → con tareas reales del proyecto
- [ ] `.ai/coordinacion/DECISIONS.md` → documentar decisiones de stack

### 3. CREÁ estos archivos nuevos (si aplica)

- [ ] `docs/ARCHITECTURE.md` (propuesta arquitectónica)
- [ ] `docs/DATABASE_SCHEMA.md` (propuesta de schema)
- [ ] `.ai/skills/[skill-especifico-1].md` (skills necesarios para este proyecto)
- [ ] `.ai/skills/[skill-especifico-2].md`

### 4. RESPONDÉ ESPECÍFICAMENTE

```
a) Stack recomendado final
   - Backend: [tecnología + versión]
   - Frontend: [tecnología + versión]
   - BD: [tecnología + versión]
   - Cache: [tecnología + versión]
   - Infra: [proveedor + servicios]

b) Estructura de BD propuesta
   - Tablas principales: [lista]
   - Relaciones clave: [descripción]
   - Índices críticos: [lista]

c) Skills que necesitaremos
   - [skill-1.md] → por qué
   - [skill-2.md] → por qué
   - [skill-nuevo.md] → crear para este proyecto

d) MCPs que usaremos
   - [MCP 1] → para qué
   - [MCP 2] → para qué

e) Próximos pasos (qué modificaste)
   - Archivos modificados: [lista]
   - Archivos creados: [lista]
   - Archivos sugeridos: [lista]

f) Preguntas antes de proceder
   - [Pregunta 1]
   - [Pregunta 2]
```

### 5. CONFIRMÁ cuando estés listo

```
✅ Archivos modificados. Proyecto personalizado. 
   Reinicia con el PROMPT_1.md cuando estés listo para comenzar el desarrollo.
```

---

## CHECKLIST DE VERIFICACIÓN

Antes de pasar al PROMPT_1, verificá:

```
[ ] AGENT.md tiene el stack real del proyecto
[ ] ARCHITECTURE.md tiene el diagrama de arquitectura real
[ ] CONVENTIONS.md tiene las reglas del stack específico
[ ] ENV_STATE.md tiene las variables de entorno correctas
[ ] TASKS.md tiene las primeras tareas definidas
[ ] DECISIONS.md tiene las decisiones de stack documentadas
[ ] Skills necesarios están en /skills/
[ ] Dominios de agentes están definidos en AGENT_MAP.md
```

---

## TEMPLATE DE RESPUESTA ESPERADA

```markdown
# Análisis del Proyecto: [NOMBRE]

## a) Stack Recomendado Final

| Capa | Tecnología | Versión | Por qué |
|------|------------|---------|---------|
| Backend | [tech] | [X.Y] | [razón] |
| Frontend | [tech] | [X.Y] | [razón] |
| BD | [tech] | [X.Y] | [razón] |
| Cache | [tech] | [X.Y] | [razón] |

## b) Estructura de BD Propuesta

```sql
-- Tablas principales
CREATE TABLE users (...);
CREATE TABLE [entidad] (...);
-- Relaciones e índices
```

## c) Skills Necesarios

| Skill | Estado | Por qué |
|-------|--------|---------|
| api-design-patterns.md | ✅ Existe | Endpoints REST |
| testing-workflow.md | ✅ Existe | Tests unitarios |
| [nuevo-skill].md | 🔨 Crear | [razón] |

## d) MCPs Recomendados

| MCP | Propósito | Prioridad |
|-----|-----------|-----------|
| GitHub | Commits, PRs, issues | ALTA |
| [MCP] | [uso] | [prioridad] |

## e) Archivos Modificados/Creados

### Modificados
- `plantillas-proyecto/AGENT.md` → stack actualizado
- `plantillas-proyecto/ARCHITECTURE.md` → diagrama real
- [...]

### Creados
- `docs/ARCHITECTURE.md` → propuesta completa
- `skills/[nuevo].md` → skill específico
- [...]

## f) Preguntas Antes de Proceder

1. [Pregunta importante sobre arquitectura]
2. [Pregunta sobre prioridad de features]
3. [Pregunta sobre restricciones]

---

✅ **PROYECTO PERSONALIZADO LISTO**

Próximos pasos:
1. Revisá las preguntas arriba y respondé
2. Ejecutá PROMPT_1.md para iniciar el desarrollo
3. El Orquestador lanzará los subagentes
```

---

**FIN DEL PROMPT 0**

Guardar en: `[RUTA_PROYECTO]/.ai/prompts/PROMPT_0.md`
