---
name: api-design-patterns
description: Patrones y mejores prácticas para diseñar APIs REST y GraphQL
---

# API Design Patterns

## Cuándo usar esta skill

- Cuando estás creando nuevos endpoints
- Cuando necesitas estandarizar respuestas de API
- Cuando estás diseñando schemas de validación
- Cuando necesitas definir convenciones de errores

## Instrucciones

### 1. Estructura de Endpoints

**REST Convenciones:**
```
GET    /resource          → Lista de recursos
GET    /resource/:id      → Obtener recurso por ID
POST   /resource          → Crear nuevo recurso
PUT    /resource/:id      → Actualizar recurso completo
PATCH  /resource/:id      → Actualizar parcial
DELETE /resource/:id      → Eliminar recurso
```

**Nesting (máximo 2 niveles):**
```
✅ GET /users/:userId/posts
✅ GET /posts/:postId/comments
❌ GET /users/:userId/posts/:postId/comments/:commentId
```

### 2. Response Format

**Éxito (200/201):**
```typescript
// Single resource
{
  "data": {
    "id": "usr_123",
    "email": "user@example.com",
    "createdAt": "2026-03-14T10:30:00Z"
  }
}

// Collection
{
  "data": [...],
  "pagination": {
    "page": 1,
    "limit": 20,
    "total": 150,
    "totalPages": 8
  }
}
```

**Error (4xx/5xx):**
```typescript
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Invalid email format",
    "details": [
      { "field": "email", "message": "Must be a valid email" }
    ]
  }
}
```

### 3. Status Codes

| Código | Cuándo usar |
|--------|-------------|
| 200 OK | GET, PUT, PATCH exitosos |
| 201 Created | POST exitoso (recurso creado) |
| 204 No Content | DELETE exitoso (sin body) |
| 400 Bad Request | Validación fallida |
| 401 Unauthorized | No autenticado |
| 403 Forbidden | Sin permisos |
| 404 Not Found | Recurso no existe |
| 409 Conflict | Recurso ya existe |
| 422 Unprocessable | Error de validación semántica |
| 500 Internal Server Error | Error del servidor |

### 4. Validación de Inputs

**Usar schema validation (Zod ejemplo):**
```typescript
import { z } from 'zod';

const createUserSchema = z.object({
  email: z.string().email('Invalid email format'),
  password: z.string()
    .min(8, 'Password must be at least 8 characters')
    .regex(/[A-Z]/, 'Password must contain uppercase')
    .regex(/[0-9]/, 'Password must contain number'),
  role: z.enum(['user', 'admin']).default('user')
});

// En el endpoint
try {
  const data = createUserSchema.parse(req.body);
  // ... usar data
} catch (error) {
  if (error instanceof z.ZodError) {
    return res.status(400).json({
      error: {
        code: 'VALIDATION_ERROR',
        message: 'Invalid input',
        details: error.errors.map(e => ({
          field: e.path.join('.'),
          message: e.message
        }))
      }
    });
  }
  throw error;
}
```

### 5. Manejo de Errores Global

```typescript
// Middleware de errores
export function errorHandler(
  err: Error,
  req: Request,
  res: Response,
  next: NextFunction
) {
  // Error conocido (de negocio)
  if (err instanceof AppError) {
    return res.status(err.statusCode).json({
      error: {
        code: err.code,
        message: err.message,
        details: err.details
      }
    });
  }

  // Error de validación
  if (err instanceof ZodError) {
    return res.status(400).json({
      error: {
        code: 'VALIDATION_ERROR',
        message: 'Invalid input',
        details: err.errors
      }
    });
  }

  // Error desconocido (500)
  logger.error('Unhandled error', { err, url: req.url });
  return res.status(500).json({
    error: {
      code: 'INTERNAL_ERROR',
      message: 'An unexpected error occurred'
    }
  });
}
```

### 6. Rate Limiting

```typescript
import rateLimit from 'express-rate-limit';

export const apiLimiter = rateLimit({
  windowMs: 15 * 60 * 1000, // 15 minutos
  max: 100, // 100 requests por IP
  message: {
    error: {
      code: 'RATE_LIMIT_EXCEEDED',
      message: 'Too many requests, please try again later'
    }
  },
  standardHeaders: true,
  legacyHeaders: false,
});

// Para endpoints sensibles (auth)
export const authLimiter = rateLimit({
  windowMs: 15 * 60 * 1000,
  max: 5, // 5 intentos por 15 min
});
```

### 7. Documentación Automática

**OpenAPI/Swagger:**
```typescript
/**
 * @openapi
 * /api/users:
 *   get:
 *     summary: Get all users
 *     tags: [Users]
 *     parameters:
 *       - in: query
 *         name: page
 *         schema:
 *           type: integer
 *           default: 1
 *       - in: query
 *         name: limit
 *         schema:
 *           type: integer
 *           default: 20
 *     responses:
 *       200:
 *         description: List of users
 *         content:
 *           application/json:
 *             schema:
 *               type: object
 *               properties:
 *                 data:
 *                   type: array
 *                   items:
 *                     $ref: '#/components/schemas/User'
 *       401:
 *         description: Unauthorized
 */
```

## Ejemplos

### Endpoint completo (Express + TypeScript)

```typescript
import { Router, Request, Response } from 'express';
import { z } from 'zod';
import { UserRepository } from '../repositories/UserRepository';
import { apiLimiter } from '../middleware/rateLimiter';
import { authenticate } from '../middleware/auth';

const router = Router();

const createUserSchema = z.object({
  email: z.string().email(),
  password: z.string().min(8),
  name: z.string().min(1),
});

// GET /api/users
router.get('/', apiLimiter, authenticate, async (req: Request, res: Response) => {
  const page = parseInt(req.query.page as string) || 1;
  const limit = parseInt(req.query.limit as string) || 20;

  const users = await UserRepository.findAll({ page, limit });
  
  return res.status(200).json({
    data: users,
    pagination: {
      page,
      limit,
      total: await UserRepository.count(),
    },
  });
});

// POST /api/users
router.post('/', apiLimiter, async (req: Request, res: Response) => {
  try {
    const data = createUserSchema.parse(req.body);
    
    const existingUser = await UserRepository.findByEmail(data.email);
    if (existingUser) {
      return res.status(409).json({
        error: {
          code: 'EMAIL_EXISTS',
          message: 'A user with this email already exists',
        },
      });
    }

    const user = await UserRepository.create(data);
    
    return res.status(201).json({
      data: {
        id: user.id,
        email: user.email,
        name: user.name,
        createdAt: user.createdAt,
      },
    });
  } catch (error) {
    if (error instanceof z.ZodError) {
      return res.status(400).json({
        error: {
          code: 'VALIDATION_ERROR',
          message: 'Invalid input',
          details: error.errors.map(e => ({
            field: e.path.join('.'),
            message: e.message,
          })),
        },
      });
    }
    throw error;
  }
});

export default router;
```

## Referencias

- [REST API Best Practices](https://restfulapi.net/)
- [Zod Documentation](https://zod.dev/)
- [OpenAPI Specification](https://swagger.io/specification/)
