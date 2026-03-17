# Decisions — Registro de Decisiones Arquitectónicas (ADRs)

> **⚠️ SOLO EL ORQUESTADOR (O) PUEDE MODIFICAR ESTE ARCHIVO**  
> Este archivo documenta decisiones importantes que afectan la arquitectura del proyecto.

---

## Cómo usar este archivo

Cada decisión debe seguir este formato:

```markdown
## ADR-[N]: [Título de la decisión]

**Fecha:** [YYYY-MM-DD]
**Decidido por:** [Humano / Orquestador / Agente X]
**Estado:** PROPUESTO | ACEPTADO | RECHAZADO | DEPRECADO

### Contexto
[Qué problema o situación motivó esta decisión]

### Decisión
[Qué se decidió hacer]

### Alternativas consideradas
- [Alternativa 1] — Por qué no: [razón]
- [Alternativa 2] — Por qué no: [razón]

### Consecuencias
#### Positivas
- [Beneficio 1]
- [Beneficio 2]

#### Negativas
- [Costo 1]
- [Costo 2]

### Impacto en agentes
- **Agente A:** [qué cambia para backend]
- **Agente B:** [qué cambia para frontend]
- **Agente C:** [qué cambia para tests/infra]

### Referencias
- [Link a issues, docs, etc.]
```

---

## Decisiones Activas

### ADR-001: Stack tecnológico para NautaAutoLogin

**Fecha:** 2025-12-25
**Decidido por:** Humano (dueño del proyecto)
**Estado:** ACEPTADO

### Contexto
Se necesitaba elegir un stack tecnológico para una aplicación de escritorio Windows que automatiza el login al portal Nauta de Cuba.

### Decisión
- **Framework:** .NET MAUI 8.0
- **Lenguaje:** C# 12
- **Pattern:** MVVM
- **Almacenamiento:** JSON files (local)
- **Build:** Self-contained executable (win-x64)

### Alternativas consideradas
- **Electron + React** — Por qué no: mayor tamaño de distribución, mayor consumo de memoria
- **WPF clásico** — Por qué no: MAUI es más moderno y multiplataforma futuro
- **WinForms** — Por qué no: tecnología obsoleta, UI limitada

### Consecuencias

#### Positivas
- Un solo ejecutable para distribución
- UI moderna con XAML
- Soporte de Microsoft a largo plazo
- Patrón MVVM nativo

#### Negativas
- Solo Windows (actualmente)
- .NET 8.0 SDK requerido para desarrollo

### Impacto en agentes
- **CUSTOM:** Debe seguir convenciones C# y MVVM

### Referencias
- Documentación .NET MAUI: https://docs.microsoft.com/es-es/dotnet/maui/

---

### ADR-002: Almacenamiento de credenciales

**Fecha:** 2025-12-25
**Decidido por:** Humano
**Estado:** ACEPTADO

### Contexto
Necesidad de guardar credenciales de usuarios de forma persistente.

### Decisión
- Archivos JSON en %LOCALAPPDATA%\NautaAutoLogin\
- Codificación Base64 temporal para contraseñas

### Alternativas consideradas
- **Base de datos SQLite** — Por qué no: overkill para esta app simple
- **Registro de Windows** — Por qué no: más complejo, menos portable

### Consecuencias

#### Positives
- Simple de implementar
- Fácil de migrar

#### Negativas
- Base64 no es encriptación segura (identificado como mejora: TSK-001)

### Impacto en agentes
- **CUSTOM:** Implementar encriptación mejorada en TSK-001

---

### ADR-003: Sistema de logging

**Fecha:** 2025-12-25
**Decidido por:** Humano
**Estado:** ACEPTADO

### Contexto
Necesidad de diagnosticar problemas en producción.

### Decisión
- Usar Microsoft.Extensions.Logging
- Logs a archivo en carpeta local

### Alternativas consideradas
- **Serilog** — Por qué no: más complejo de configurar
- **NLog** — Por qué no: menos integrado con .NET

### Consecuencias

#### Positivas
- Integrado con .NET
- Flexible

### Impacto en agentes
- **CUSTOM:** Implementar en TSK-002

---

## Decisiones Deprecadas

| ADR | Título | Fecha | Reemplazado por |
|-----|--------|------|-----------------|
| — | — | — | — |

---

## Índice de Decisiones

| ADR | Título | Estado | Fecha |
|-----|--------|--------|-------|
| ADR-001 | Stack tecnológico para NautaAutoLogin | ACEPTADO | 2025-12-25 |
| ADR-002 | Almacenamiento de credenciales | ACEPTADO | 2025-12-25 |
| ADR-003 | Sistema de logging | ACEPTADO | 2025-12-25 |

---

## Plantilla para Nueva Decisión

```markdown
## ADR-[N]: [Título]

**Fecha:** [YYYY-MM-DD]
**Decidido por:** [quién]
**Estado:** PROPUESTO

### Contexto
[Descripción]

### Decisión
[Qué se decide]

### Alternativas consideradas
- [Alternativa] — Por qué no: [razón]

### Consecuencias
#### Positivas
- [Beneficio]

#### Negativas
- [Costo]

### Impacto en agentes
- **Agente A:** [impacto]
- **Agente B:** [impacto]
- **Agente C:** [impacto]
```

---

## Cuándo crear un ADR

Crear un ADR cuando:

- ✅ Cambia la arquitectura del sistema
- ✅ Se selecciona una tecnología nueva
- ✅ Se define un patrón que todos deben seguir
- ✅ Hay un trade-off importante
- ✅ La decisión afecta a múltiples agentes
- ✅ Es útil para el futuro entender por qué se decidió

NO crear un ADR cuando:

- ❌ Es una decisión trivial o de implementación
- ❌ Solo afecta a un agente en su dominio exclusivo
- ❌ Es reversible sin costo significativo

---

**FIN DE DECISIONS**

Guardar en: `[RUTA_PROYECTO]/.ai/coordinacion/DECISIONS.md`
