---
name: security-checklist
description: Checklist de seguridad para revisar antes de cada PR
---

# Security Checklist

## Cuándo usar esta skill

- Antes de hacer merge de cualquier PR
- Cuando implementas autenticación/autorización
- Cuando manejas datos sensibles de usuarios
- Cuando expones APIs públicas

## Instrucciones

### 1. Autenticación

```
[ ] Passwords hasheados con algoritmo fuerte (bcrypt, argon2)
[ ] Salt único por password
[ ] Password mínimo 8 caracteres con complejidad
[ ] Rate limiting en endpoints de login
[ ] Tokens JWT con expiración corta (<1 hora)
[ ] Refresh tokens rotativos
[ ] Logout invalida tokens activos
[ ] MFA implementado para roles admin
```

**Ejemplo bcrypt:**

```typescript
import bcrypt from 'bcrypt';

const saltRounds = 12;

// Hash password
const hashedPassword = await bcrypt.hash(password, saltRounds);

// Verificar password
const isValid = await bcrypt.compare(password, hashedPassword);
```

**Ejemplo JWT:**

```typescript
import jwt from 'jsonwebtoken';

const JWT_SECRET = process.env.JWT_SECRET!;
const ACCESS_TOKEN_EXPIRY = '15m';
const REFRESH_TOKEN_EXPIRY = '7d';

// Generar tokens
const accessToken = jwt.sign({ userId: user.id }, JWT_SECRET, {
  expiresIn: ACCESS_TOKEN_EXPIRY,
});

const refreshToken = jwt.sign({ userId: user.id }, JWT_SECRET, {
  expiresIn: REFRESH_TOKEN_EXPIRY,
});

// Verificar token
try {
  const decoded = jwt.verify(token, JWT_SECRET);
  // ... usar decoded.userId
} catch (error) {
  // Token inválido o expirado
}
```

### 2. Autorización

```
[ ] RBAC implementado (roles claros)
[ ] Verificación de permisos en cada endpoint
[ ] No confiar en client-side para autorización
[ ] Principle of least privilege
[ ] Audit log de acciones privilegiadas
```

**Ejemplo middleware de autorización:**

```typescript
import { Request, Response, NextFunction } from 'express';
import jwt from 'jsonwebtoken';

interface AuthRequest extends Request {
  user?: { userId: string; role: string };
}

export function authenticate(
  req: AuthRequest,
  res: Response,
  next: NextFunction
) {
  const authHeader = req.headers.authorization;
  
  if (!authHeader?.startsWith('Bearer ')) {
    return res.status(401).json({ error: 'Missing or invalid authorization' });
  }

  const token = authHeader.split(' ')[1];
  
  try {
    const decoded = jwt.verify(token, process.env.JWT_SECRET!);
    req.user = decoded as { userId: string; role: string };
    next();
  } catch (error) {
    return res.status(401).json({ error: 'Invalid or expired token' });
  }
}

export function authorize(...allowedRoles: string[]) {
  return (req: AuthRequest, res: Response, next: NextFunction) => {
    if (!req.user) {
      return res.status(401).json({ error: 'Unauthorized' });
    }
    
    if (!allowedRoles.includes(req.user.role)) {
      return res.status(403).json({ error: 'Insufficient permissions' });
    }
    
    next();
  };
}

// Uso:
// router.get('/admin', authenticate, authorize('admin'), handler);
```

### 3. Validación de Inputs

```
[ ] Todos los inputs validados con schema
[ ] Sanitización de strings (XSS prevention)
[ ] Límites en tamaño de input
[ ] Validación de tipos de datos
[ ] Whitelist de valores permitidos
```

**Ejemplo Zod:**

```typescript
import { z } from 'zod';
import sanitizeHtml from 'sanitize-html';

const createUserSchema = z.object({
  email: z.string().email('Invalid email'),
  password: z.string()
    .min(8, 'Password must be at least 8 characters')
    .regex(/[A-Z]/, 'Must contain uppercase')
    .regex(/[0-9]/, 'Must contain number'),
  name: z.string()
    .min(1)
    .max(100)
    .transform(sanitizeHtml), // Prevenir XSS
  role: z.enum(['user', 'admin']).default('user'),
});

// Uso
const data = createUserSchema.parse(req.body);
```

### 4. SQL Injection Prevention

```
[ ] Usar ORM/Query builder con parameterized queries
[ ] Nunca concatenar strings en queries SQL
[ ] Validar tipos de IDs
[ ] Escapar inputs si SQL raw es necesario
```

**Ejemplo seguro con Prisma:**

```typescript
// ✅ SEGURO - Prisma usa parameterized queries
const user = await db.user.findUnique({
  where: { id: userId },
});

// ✅ SEGURO - Raw query con parámetros
const users = await db.$queryRaw`
  SELECT * FROM users 
  WHERE email = ${email}
  AND status = 'active'
`;

// ❌ PELIGROSO - Nunca hacer esto
const users = await db.$queryRawUnsafe(
  `SELECT * FROM users WHERE email = '${email}'`
);
```

### 5. XSS Prevention

```
[ ] Escapar output en frontend
[ ] Usar frameworks que auto-escapan (React, Vue)
[ ] Sanitizar HTML rico
[ ] Content Security Policy headers
[ ] HttpOnly cookies para tokens
```

**Headers de seguridad:**

```typescript
import helmet from 'helmet';

app.use(helmet({
  contentSecurityPolicy: {
    directives: {
      defaultSrc: ["'self'"],
      scriptSrc: ["'self'"],
      styleSrc: ["'self'", "'unsafe-inline'"],
      imgSrc: ["'self'", 'data:', 'https:'],
    },
  },
  hsts: {
    maxAge: 31536000,
    includeSubDomains: true,
    preload: true,
  },
}));
```

### 6. CSRF Protection

```
[ ] CSRF tokens en forms
[ ] SameSite cookies
[ ] Verificar Origin header en APIs
```

**Ejemplo CSRF con tokens:**

```typescript
import csrf from 'csurf';

const csrfProtection = csrf({ cookie: true });

// Generar token
app.get('/form', csrfProtection, (req, res) => {
  res.json({ csrfToken: req.csrfToken() });
});

// Verificar token
app.post('/submit', csrfProtection, (req, res) => {
  // Token verificado automáticamente
});
```

### 7. Rate Limiting

```
[ ] Rate limit en endpoints públicos
[ ] Rate limit más estricto en auth
[ ] Headers de rate limit expuestos
[ ] Bloqueo temporal tras múltiples fallos
```

**Ejemplo express-rate-limit:**

```typescript
import rateLimit from 'express-rate-limit';

// General API limiter
export const apiLimiter = rateLimit({
  windowMs: 15 * 60 * 1000, // 15 minutos
  max: 100, // 100 requests
  message: { error: 'Too many requests' },
  standardHeaders: true,
  legacyHeaders: false,
});

// Auth endpoint limiter (más estricto)
export const authLimiter = rateLimit({
  windowMs: 15 * 60 * 1000,
  max: 5, // 5 intentos
  message: { error: 'Too many login attempts' },
});
```

### 8. Logging y Audit

```
[ ] Logs de intentos de login (éxito y fallo)
[ ] Logs de acciones privilegiadas
[ ] No loggear passwords o tokens
[ ] Logs estructurados para análisis
[ ] Alertas de actividad sospechosa
```

**Ejemplo logger seguro:**

```typescript
import winston from 'winston';

const logger = winston.createLogger({
  format: winston.format.json(),
  transports: [
    new winston.transports.File({ filename: 'logs/error.log', level: 'error' }),
    new winston.transports.File({ filename: 'logs/combined.log' }),
  ],
});

// Log seguro (sin datos sensibles)
logger.info('User login', {
  userId: user.id,
  email: user.email,
  timestamp: new Date().toISOString(),
  ip: req.ip,
  // ❌ NUNCA: password, token, etc.
});
```

### 9. Secrets Management

```
[ ] Secrets en variables de entorno
[ ] Nunca commits de .env o secrets
[ ] Rotación de secrets periódica
[ ] Secrets diferentes por ambiente
[ ] .gitignore incluye .env
```

**.env.example:**

```bash
# Database
DATABASE_URL=postgresql://user:password@localhost:5432/dbname

# JWT
JWT_SECRET=your-secret-key-change-in-production
JWT_EXPIRY=1h

# API Keys
STRIPE_SECRET_KEY=sk_test_...
SENDGRID_API_KEY=SG....

# Rate Limiting
RATE_LIMIT_WINDOW_MS=900000
RATE_LIMIT_MAX_REQUESTS=100
```

**.gitignore:**

```
# Environment variables
.env
.env.local
.env.*.local

# Logs
logs/
*.log

# Secrets
*.pem
*.key
secrets/
```

### 10. Dependencies Security

```
[ ] npm audit antes de cada PR
[ ] Dependencias actualizadas
[ ] Sin dependencias abandonadas
[ ] Lock file commiteado
[ ] Scans automáticos en CI
```

**Comandos:**

```bash
# Ver vulnerabilidades
npm audit

# Auto-fix
npm audit fix

# Fix breaking changes (revisar primero)
npm audit fix --force

# En CI/CD
npm ci --ignore-scripts
npm audit --audit-level=moderate
```

## Checklist de PR

```
[ ] Passwords hasheados (bcrypt/argon2)
[ ] Tokens JWT con expiración
[ ] Rate limiting en endpoints sensibles
[ ] Inputs validados con schema
[ ] No SQL injection (parameterized queries)
[ ] XSS prevention (escaping, CSP)
[ ] CSRF protection
[ ] Authorization checks en cada endpoint
[ ] No secrets en código
[ ] Logs sin datos sensibles
[ ] npm audit limpio
[ ] Headers de seguridad configurados
```

## Referencias

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [CWE/SANS Top 25](https://cwe.mitre.org/top25/)
- [Helmet.js](https://helmetjs.github.io/)
- [Node.js Security Best Practices](https://nodejs.org/en/docs/guides/security/)
