---
name: error-handling-patterns
description: Patrones para manejo consistente de errores en toda la aplicación
---

# Error Handling Patterns

## Cuándo usar esta skill

- Cuando implementas manejo de errores en servicios
- Cuando creas una jerarquía de errores
- Cuando necesitas logging consistente
- Cuando diseñas APIs con respuestas de error claras

## Instrucciones

### 1. Jerarquía de Errores

```typescript
// errors/AppError.ts
export abstract class AppError extends Error {
  public readonly code: string;
  public readonly statusCode: number;
  public readonly details?: Record<string, unknown>;

  constructor(
    message: string,
    code: string,
    statusCode: number,
    details?: Record<string, unknown>
  ) {
    super(message);
    this.code = code;
    this.statusCode = statusCode;
    this.details = details;
    
    // Capturar stack trace
    Error.captureStackTrace(this, this.constructor);
  }
}

// errors/ValidationError.ts
export class ValidationError extends AppError {
  constructor(message: string, details?: Record<string, unknown>) {
    super(message, 'VALIDATION_ERROR', 400, details);
  }
}

// errors/NotFoundError.ts
export class NotFoundError extends AppError {
  constructor(resource: string, id: string) {
    super(`${resource} not found: ${id}`, 'NOT_FOUND', 404);
  }
}

// errors/UnauthorizedError.ts
export class UnauthorizedError extends AppError {
  constructor(message = 'Unauthorized') {
    super(message, 'UNAUTHORIZED', 401);
  }
}

// errors/ForbiddenError.ts
export class ForbiddenError extends AppError {
  constructor(message = 'Access denied') {
    super(message, 'FORBIDDEN', 403);
  }
}

// errors/ConflictError.ts
export class ConflictError extends AppError {
  constructor(message: string, details?: Record<string, unknown>) {
    super(message, 'CONFLICT', 409, details);
  }
}
```

### 2. Either Pattern para Errores Tipados

```typescript
// utils/either.ts
export type Either<L, R> = Left<L, R> | Right<L, R>;

export class Left<L, R> {
  readonly value: L;
  constructor(value: L) {
    this.value = value;
  }
  
  isLeft(): this is Left<L, R> { return true; }
  isRight(): this is Right<L, R> { return false; }
}

export class Right<L, R> {
  readonly value: R;
  constructor(value: R) {
    this.value = value;
  }
  
  isLeft(): this is Left<L, R> { return false; }
  isRight(): this is Right<L, R> { return true; }
}

export const left = <L, R>(value: L): Either<L, R> => new Left(value);
export const right = <L, R>(value: R): Either<L, R> => new Right(value);

// Uso en servicios
type UserError = 
  | { type: 'EMAIL_EXISTS'; email: string }
  | { type: 'INVALID_PASSWORD'; reason: string }
  | { type: 'DATABASE_ERROR'; cause: unknown };

async function createUser(
  email: string,
  password: string
): Promise<Either<UserError, User>> {
  const existingUser = await UserRepository.findByEmail(email);
  
  if (existingUser) {
    return left({ type: 'EMAIL_EXISTS', email });
  }
  
  if (password.length < 8) {
    return left({ type: 'INVALID_PASSWORD', reason: 'Too short' });
  }
  
  try {
    const user = await UserRepository.create({ email, password });
    return right(user);
  } catch (error) {
    return left({ type: 'DATABASE_ERROR', cause: error });
  }
}

// Consumir resultado
const result = await createUser('test@example.com', '123');

if (result.isLeft()) {
  switch (result.value.type) {
    case 'EMAIL_EXISTS':
      console.log(`Email ${result.value.email} ya registrado`);
      break;
    case 'INVALID_PASSWORD':
      console.log(`Password inválido: ${result.value.reason}`);
      break;
  }
  return;
}

// Aquí tenemos el User válido
const user = result.value;
```

### 3. Error Handler Middleware

```typescript
// middleware/errorHandler.ts
import { Request, Response, NextFunction } from 'express';
import { AppError } from '../errors/AppError';
import { logger } from '../utils/logger';

export function errorHandler(
  err: Error,
  req: Request,
  res: Response,
  next: NextFunction
) {
  // Error conocido de la aplicación
  if (err instanceof AppError) {
    logger.warn('App error', {
      code: err.code,
      message: err.message,
      path: req.path,
      method: req.method,
    });
    
    return res.status(err.statusCode).json({
      error: {
        code: err.code,
        message: err.message,
        details: err.details,
      },
    });
  }
  
  // Error de validación de Zod
  if (err instanceof ZodError) {
    logger.warn('Validation error', {
      errors: err.errors,
      path: req.path,
    });
    
    return res.status(400).json({
      error: {
        code: 'VALIDATION_ERROR',
        message: 'Invalid input',
        details: err.errors.map(e => ({
          field: e.path.join('.'),
          message: e.message,
        })),
      },
    });
  }
  
  // Error de JWT
  if (err.name === 'JsonWebTokenError') {
    logger.warn('JWT error', { path: req.path });
    
    return res.status(401).json({
      error: {
        code: 'INVALID_TOKEN',
        message: 'Invalid or expired token',
      },
    });
  }
  
  // Error desconocido (500)
  logger.error('Unhandled error', {
    error: err.message,
    stack: err.stack,
    path: req.path,
    method: req.method,
    body: req.body,
  });
  
  return res.status(500).json({
    error: {
      code: 'INTERNAL_ERROR',
      message: 'An unexpected error occurred',
    },
  });
}
```

### 4. Try-Catch con Async Wrapper

```typescript
// utils/asyncHandler.ts
import { Request, Response, NextFunction } from 'express';

export function asyncHandler(
  fn: (req: Request, res: Response, next: NextFunction) => Promise<void>
) {
  return (req: Request, res: Response, next: NextFunction) => {
    Promise.resolve(fn(req, res, next)).catch(next);
  };
}

// Uso en controllers
import { asyncHandler } from '../utils/asyncHandler';
import { NotFoundError } from '../errors/NotFoundError';

export const getUser = asyncHandler(async (req, res) => {
  const { id } = req.params;
  
  const user = await UserRepository.findById(id);
  
  if (!user) {
    throw new NotFoundError('User', id);
  }
  
  return res.json({ data: user });
});
```

### 5. Logging de Errores

```typescript
// utils/logger.ts
import winston from 'winston';

const logger = winston.createLogger({
  level: process.env.LOG_LEVEL || 'info',
  format: winston.format.combine(
    winston.format.timestamp({ format: 'YYYY-MM-DD HH:mm:ss' }),
    winston.format.errors({ stack: true }),
    winston.format.json()
  ),
  defaultMeta: { service: 'api' },
  transports: [
    new winston.transports.File({ 
      filename: 'logs/error.log', 
      level: 'error',
      maxsize: 5242880, // 5MB
      maxFiles: 5,
    }),
    new winston.transports.File({ 
      filename: 'logs/combined.log',
      maxsize: 5242880,
      maxFiles: 5,
    }),
  ],
});

// En desarrollo, loggear a consola también
if (process.env.NODE_ENV !== 'production') {
  logger.add(new winston.transports.Console({
    format: winston.format.combine(
      winston.format.colorize(),
      winston.format.simple()
    ),
  }));
}

export { logger };

// Uso
logger.info('User created', { userId: user.id });
logger.warn('Rate limit approaching', { ip: req.ip });
logger.error('Database connection failed', { error: err.message });
```

### 6. Retry Pattern

```typescript
// utils/retry.ts
import { logger } from './logger';

interface RetryOptions {
  maxAttempts?: number;
  delay?: number;
  backoff?: number;
  shouldRetry?: (error: Error) => boolean;
}

export async function retry<T>(
  fn: () => Promise<T>,
  options: RetryOptions = {}
): Promise<T> {
  const {
    maxAttempts = 3,
    delay = 1000,
    backoff = 2,
    shouldRetry = () => true,
  } = options;
  
  let lastError: Error;
  let currentDelay = delay;
  
  for (let attempt = 1; attempt <= maxAttempts; attempt++) {
    try {
      return await fn();
    } catch (error) {
      lastError = error as Error;
      
      if (!shouldRetry(lastError) || attempt === maxAttempts) {
        throw lastError;
      }
      
      logger.warn('Retry attempt', {
        attempt,
        maxAttempts,
        error: lastError.message,
        nextDelay: currentDelay,
      });
      
      await sleep(currentDelay);
      currentDelay *= backoff;
    }
  }
  
  throw lastError!;
}

function sleep(ms: number): Promise<void> {
  return new Promise(resolve => setTimeout(resolve, ms));
}

// Uso
const result = await retry(
  () => fetchExternalAPI(url),
  {
    maxAttempts: 3,
    delay: 1000,
    shouldRetry: (error) => {
      // Solo reintentar errores de red o 5xx
      return error.code === 'ECONNRESET' || error.statusCode >= 500;
    },
  }
);
```

### 7. Circuit Breaker Pattern

```typescript
// utils/circuitBreaker.ts
enum CircuitState {
  CLOSED = 'CLOSED',
  OPEN = 'OPEN',
  HALF_OPEN = 'HALF_OPEN',
}

interface CircuitBreakerOptions {
  failureThreshold?: number;
  resetTimeout?: number;
  monitoringPeriod?: number;
}

export class CircuitBreaker {
  private state: CircuitState = CircuitState.CLOSED;
  private failureCount = 0;
  private nextAttempt = Date.now();
  
  constructor(
    private readonly name: string,
    private options: CircuitBreakerOptions = {}
  ) {}
  
  async execute<T>(fn: () => Promise<T>): Promise<T> {
    if (this.state === CircuitState.OPEN) {
      if (Date.now() < this.nextAttempt) {
        throw new Error(`Circuit breaker OPEN for ${this.name}`);
      }
      this.state = CircuitState.HALF_OPEN;
    }
    
    try {
      const result = await fn();
      this.onSuccess();
      return result;
    } catch (error) {
      this.onFailure();
      throw error;
    }
  }
  
  private onSuccess() {
    this.failureCount = 0;
    this.state = CircuitState.CLOSED;
  }
  
  private onFailure() {
    this.failureCount++;
    
    if (this.failureCount >= (this.options.failureThreshold || 5)) {
      this.state = CircuitState.OPEN;
      this.nextAttempt = Date.now() + (this.options.resetTimeout || 60000);
      
      logger.error('Circuit breaker opened', {
        name: this.name,
        failureCount: this.failureCount,
      });
    }
  }
  
  getState(): CircuitState {
    return this.state;
  }
}

// Uso
const dbCircuitBreaker = new CircuitBreaker('database', {
  failureThreshold: 3,
  resetTimeout: 30000, // 30 segundos
});

async function queryDatabase(sql: string) {
  return dbCircuitBreaker.execute(() => db.query(sql));
}
```

## Referencias

- [Functional Error Handling](https://github.com/garbles/pain-free-error-handling)
- [Circuit Breaker Pattern](https://martinfowler.com/bliki/CircuitBreaker.html)
- [Winston Logger](https://github.com/winstonjs/winston)
