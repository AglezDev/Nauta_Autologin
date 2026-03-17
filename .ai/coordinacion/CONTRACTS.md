# Contracts — Interfaces entre Dominios

> **✏️ TODOS LOS AGENTES PUEDEN AGREGAR** (nunca borrar sin consenso)  
> Este archivo define las interfaces que los agentes publican y consumen.

---

## Cómo usar este archivo

### Al publicar una interfaz (Agente A, B o C):

```markdown
## [FECHA] — [Nombre]

**Publicado por:** [Agente]
**Estado:** READY | WIP | DEPRECATED
**Tipo:** [REST endpoint | GraphQL | Evento | Función | Componente | Hook]

### Descripción
[Qué hace y por qué existe]

### Interfaz
[Método, ruta, body, response — o firma de función — o props]

### Ejemplo de uso
[Ejemplo concreto con valores reales]

### Dependencias
[Qué APIs consume, si aplica]

### Notas
[Limitaciones, casos edge, consideraciones]
```

### Al consumir una interfaz:

Agregar en la sección "Interfaces Consumidas":
```markdown
- [Nombre] — Usado en: [archivo/path] — Por: [Agente]
```

---

## Índice de Contratos

| Fecha | Nombre | Tipo | Agente | Estado |
|-------|--------|------|--------|--------|
| — | — | — | — | — |

---

## Contratos Publicados por Agente A (Backend)

<!-- Los contratos de backend van aquí -->

---

## Contratos Publicados por Agente B (Frontend)

<!-- Los contratos de frontend van aquí -->

---

## Contratos Publicados por Agente C (Tests/Infra)

<!-- Los contratos de infra van aquí -->

---

## Interfaces Consumidas

### Por Agente A (Backend)
- [Nombre] — Usado en: [path] — De: [Agente B/C]

### Por Agente B (Frontend)
- [Nombre] — Usado en: [path] — De: [Agente A/C]

### Por Agente C (Tests/Infra)
- [Nombre] — Usado en: [path] — De: [Agente A/B]

---

## Eventos del Sistema

| Evento | Trigger | Payload | Subscriptores |
|--------|---------|---------|---------------|
| [nombre] | [qué lo dispara] | [estructura] | [quién escucha] |

---

## Tipos Compartidos

```typescript
// Colocar aquí tipos que múltiples agentes necesitan
// Ejemplo:

interface User {
  id: string;
  email: string;
  role: 'admin' | 'user';
  createdAt: string;
}

interface ApiResponse<T> {
  data: T;
  error?: string;
}
```

---

## Historial de Cambios

| Fecha | Cambio | Agente |
|-------|--------|--------|
| [YYYY-MM-DD] | [descripción] | [A/B/C] |

---

## Reglas de Contratos

1. **PUBLICAR inmediatamente** al crear una interfaz nueva
2. **NUNCA modificar** sin notificar a los consumidores
3. **DEPRECAR** antes de eliminar (con tiempo para migrar)
4. **VERSIONAR** cambios breaking (v1, v2, etc.)
5. **EJEMPLOS concretos** siempre (no descripciones vagas)
6. **NOTAS de limitaciones** siempre (casos edge, performance)

---

**FIN DE CONTRACTS**

Guardar en: `[RUTA_PROYECTO]/.ai/coordinacion/CONTRACTS.md`
