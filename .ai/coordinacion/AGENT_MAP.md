# Agent Map — Registro de Ownership y Estado

> **⚠️ SOLO EL ORQUESTADOR (O) PUEDE MODIFICAR ESTE ARCHIVO**  
> Todos los agentes lo leen para saber sus dominios y el estado del equipo.

---

## Metadatos del proyecto

```yaml
proyecto: NautaAutoLogin
ruta_raiz: D:\PROYECTOS\otros NO TOCAR\nauta-auto-login\nauta-maui
fecha_inicio: 2026-03-15
stack: .NET 8.0 MAUI, C# 12, MVVM, JSON Storage
rama_principal: main
```

---

## Agentes activos

| Agente | CLI usado | Dominio | Rama git | Estado | Última actividad |
|--------|-----------|---------|----------|--------|-----------------|
| O (Orquestador) | opencode | Coordinación | — | ACTIVO | 2026-03-15 10:05 |
| A (Backend) | opencode | Backend/Services | agent/A-backend | ACTIVO | 2026-03-15 10:05 |
| B (Frontend) | opencode | Frontend/UI | agent/B-frontend | ACTIVO | 2026-03-15 10:05 |
| C (Tests/Infra) | opencode | Tests/Infra | agent/C-infra | ACTIVO | 2026-03-15 10:05 |

**Estados posibles:** `ACTIVO` · `EN ESPERA` · `BLOQUEADO` · `INACTIVO`

---

## Ownership de dominios

### Agente A — Backend / Services

**Escritura exclusiva (sin coordinación):**
```
Services/**
Models/**
```
**Dominio MAUI:**
- NautaAuthService.cs
- NetworkMonitorService.cs
- ConfigurationService.cs
- User.cs, Network.cs, Configuration.cs, ConnectionHistory.cs

### Agente B — Frontend / UI

**Escritura exclusiva (sin coordinación):**
**Dominio MAUI:**
```
Views/**
ViewModels/**
Converters/**
Controls/**
```
**Archivos:**
- AccessPage.xaml, NetworkPage.xaml, HistoryPage.xaml, SettingsPage.xaml
- MainViewModel.cs, BaseViewModel.cs

### Agente C — Tests / Infraestructura

**Escritura exclusiva (sin coordinación):**
```
Tests/**
scripts/**
*.bat
```
**Dominio MAUI:**
- Tests unitarios para Services
- Scripts de build/deploy (compilar.bat, publicar.bat, etc.)

### Agente CUSTOM — [Especialidad]

**Escritura exclusiva (sin coordinación):**
```
# [PERSONALIZAR según el agente custom]
```

### Agente O — Orquestador / Coordinación

**Escritura exclusiva:**
```
coordinacion/SESSION_SYNC.md
coordinacion/AGENT_MAP.md
coordinacion/SHARED_QUEUE.md
coordinacion/DECISIONS.md
coordinacion/ERRORS.md
plantillas-proyecto/TASKS.md
```

---

## Zona compartida (requiere turno en SHARED_QUEUE.md)

| Path | Razón compartida | Protocolo |
|------|-----------------|-----------|
| `src/types/**` | Tipos usados por A y B | Solicitar turno · merge manual si hay conflicto |
| `src/utils/**` | Utilities cross-dominio | Solicitar turno |
| `src/constants/**` | Constantes globales | Solicitar turno |
| `package.json` | Dependencias de todos | Solo O autoriza cambios |
| `.env.example` | Variables de todos | Agregar solo, nunca borrar |
| `tsconfig.json` | Configuración compartida | Solo O con aprobación humana |
| `.eslintrc.*` | Reglas de linting | Solo O con aprobación humana |

---

## Archivos que NADIE modifica sin consenso del humano

```
AGENT_MAP.md (este archivo — solo O con aprobación humana)
plantillas-proyecto/ARCHITECTURE.md
README.md principal del proyecto
Archivos de configuración de producción
Secretos o credenciales de cualquier tipo
```

---

## Registro de cambios de este archivo

| Fecha | Cambio | Quién (Agente) |
|-------|--------|----------------|
| 2026-03-15 | Completar configuración inicial del proyecto | O |
| 2026-03-15 | Lanzamiento de agentes A, B, C | O |

---

## Instrucciones para el Orquestador

### Al agregar un nuevo agente:

1. Agregar fila en la tabla "Agentes activos"
2. Definir dominio en "Ownership de dominios"
3. Actualizar "Zona compartida" si aplica
4. Commit con mensaje: `[AGENT_MAP] Agregar agente [NOMBRE]`

### Al cambiar el estado de un agente:

1. Actualizar columna "Estado" en la tabla
2. Actualizar "Última actividad"
3. Si está BLOQUEADO → agregar nota en SESSION_SYNC.md con la razón
4. Commit con mensaje: `[AGENT_MAP] Actualizar estado de [AGENTE]`

### Al modificar dominios:

1. Actualizar sección "Ownership de dominios"
2. Verificar que no haya superposición con otros agentes
3. Notificar a los agentes afectados
4. Actualizar CONTRACTS.md si hay nuevas interfaces compartidas

---

**FIN DEL AGENT MAP**

Guardar en: `[RUTA_PROYECTO]/.ai/coordinacion/AGENT_MAP.md`
