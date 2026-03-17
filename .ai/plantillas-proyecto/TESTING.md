# Testing — Estrategia de Pruebas del Proyecto

> **Este archivo define la estrategia de testing que todos los agentes deben seguir**

---

## Pirámide de Testing

```
        /\
       /  \      ┌─────────────────┐
      / E2E\     │ 10% de tests    │
     /──────\    │ Crítico, lento  │
    /        \   └─────────────────┘
   /Integration\ ┌─────────────────┐
  /──────────────\│ 20% de tests   │
 /                \│ API, DB, svc  │
/------------------\─────────────────┘
   Unit Tests       │ 70% de tests  │
                    │ Rápido, barato│
                    └─────────────────┘
```

---

## Cobertura Mínima Requerida

| Tipo | Cobertura Mínima |
|------|------------------|
| Backend (servicios) | 80% líneas, 70% branches |
| Frontend (componentes con lógica) | 70% líneas |
| APIs (endpoints críticos) | 100% |
| Utilidades puras | 90% |

---

## Tests Unitarios

### Cuándo escribir

- Lógica de negocio en servicios
- Funciones utilitarias puras
- Validadores y schemas
- Transformaciones de datos

### Estructura

```typescript
describe('UserService', () => {
  // Setup
  let service: UserService;
  let mockRepo: Mocked<UserRepository>;

  beforeEach(() => {
    mockRepo = createMockRepository();
    service = new UserService(mockRepo);
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  // Tests
  describe('createUser', () => {
    it('should create user with valid data', async () => {
      // Arrange, Act, Assert
    });

    it('should throw error with invalid data', async () => {
      // Arrange, Act, Assert
    });
  });
});
```

### Convenciones de naming

```typescript
// ✅ BUENO
it('should create user successfully with valid data')
it('should throw ConflictError if email already exists')
it('should hash password before saving')

// ❌ MALO
it('should work')
it('test user creation')
it('handles email')
```

---

## Tests de Integración

### Cuándo escribir

- Endpoints de API completos
- Interacción con base de datos
- Servicios externos (email, pagos)
- Flujos que cruzan múltiples capas

### Setup con DB real

```typescript
import request from 'supertest';
import { app } from '../../app';
import { db } from '../../db';

describe('POST /api/users', () => {
  beforeEach(async () => {
    await db.migrate.up(); // DB limpia
  });

  afterEach(async () => {
    await db.migrate.down(); // Cleanup
  });

  it('should create user and return 201', async () => {
    const response = await request(app)
      .post('/api/users')
      .send({ email: 'test@example.com', password: 'secure123' })
      .expect(201);

    expect(response.body.data).toMatchObject({
      id: expect.stringMatching(/^usr_/),
      email: 'test@example.com',
    });
  });
});
```

---

## Tests E2E

### Cuándo escribir

- Flujos críticos de usuario (login, registro, compra)
- Integración frontend + backend completa
- Regression tests para bugs importantes

### Ejemplo (Playwright)

```typescript
import { test, expect } from '@playwright/test';

test.describe('Authentication Flow', () => {
  test('should register, login, and logout successfully', async ({ page }) => {
    // Registro
    await page.goto('/register');
    await page.fill('[data-testid="email"]', 'test@example.com');
    await page.fill('[data-testid="password"]', 'secure123');
    await page.click('[data-testid="submit"]');
    
    await page.waitForURL('/dashboard');
    await expect(page.locator('[data-testid="welcome"]'))
      .toHaveText('Welcome!');
    
    // Logout
    await page.click('[data-testid="logout"]');
    await page.waitForURL('/');
    
    // Login
    await page.click('[data-testid="login"]');
    await page.fill('[data-testid="email"]', 'test@example.com');
    await page.fill('[data-testid="password"]', 'secure123');
    await page.click('[data-testid="submit"]');
    
    await page.waitForURL('/dashboard');
  });
});
```

---

## Comandos de Testing

```bash
# Todos los tests
npm test

# Unit tests
npm run test:unit

# Integration tests
npm run test:integration

# E2E tests
npm run test:e2e

# Watch mode
npm test -- --watch

# Coverage
npm test -- --coverage

# Test específico
npm test -- -t "should create user"

# Tests fallidos primero
npm test -- --onlyFailures

# Tests relacionados con cambios
npm test -- --onlyChanged
```

---

## Fixtures y Factories

### Factory de Usuario

```typescript
// tests/factories/userFactory.ts
import { faker } from '@faker-js/faker';
import { db } from '../../src/db';

interface UserFactoryOptions {
  email?: string;
  password?: string;
  name?: string;
  role?: 'user' | 'admin';
}

export async function createUser(options: UserFactoryOptions = {}) {
  return db.user.create({
    data: {
      email: options.email ?? faker.internet.email(),
      password: options.password ?? 'hashed_password',
      name: options.name ?? faker.person.fullName(),
      role: options.role ?? 'user',
    },
  });
}

export async function createAdmin(options: UserFactoryOptions = {}) {
  return createUser({ ...options, role: 'admin' });
}
```

### Fixtures compartidas

```typescript
// tests/fixtures/authenticatedUser.ts
import { test as base } from '@playwright/test';

type AuthFixture = {
  authToken: string;
  userId: string;
};

export const test = base.extend<{ authenticatedUser: AuthFixture }>({
  authenticatedUser: async ({ page }, use) => {
    // Setup: crear usuario y loguear
    const response = await page.request.post('/api/auth/login', {
      data: { email: 'test@example.com', password: 'secure123' },
    });
    const { token, userId } = await response.json();
    
    await use({ authToken: token, userId });
    
    // Cleanup: eliminar usuario
    await page.request.delete(`/api/users/${userId}`, {
      headers: { Authorization: `Bearer ${token}` },
    });
  },
});
```

---

## Mocking

### Mock de Repositorio

```typescript
// tests/mocks/userRepository.mock.ts
import { UserRepository } from '../../src/repositories/UserRepository';

export function createMockUserRepository(
  overrides?: Partial<UserRepository>
): jest.Mocked<UserRepository> {
  return {
    findById: jest.fn(),
    findByEmail: jest.fn(),
    save: jest.fn(),
    delete: jest.fn(),
    ...overrides,
  };
}

// Uso
const mockRepo = createMockUserRepository({
  findById: jest.fn().mockResolvedValue({ id: 'usr_123', email: 'test@example.com' }),
});
```

### Mock de API Externa

```typescript
// tests/mocks/emailService.mock.ts
export const mockEmailService = {
  sendWelcomeEmail: jest.fn().mockResolvedValue(undefined),
  sendPasswordReset: jest.fn().mockResolvedValue(undefined),
  sendVerification: jest.fn().mockResolvedValue(undefined),
};

// Reset entre tests
beforeEach(() => {
  jest.clearAllMocks();
});
```

---

## Tests Flaky

### Cómo identificar

```
[~] Test falla intermitentemente
[~] Pasa localmente, falla en CI
[~] Depende de timing o estado compartido
```

### Cómo fixear

```typescript
// ❌ MALO: Depende de timing
it('should load data', async () => {
  await page.click('button');
  await sleep(1000); // ❌ Timing arbitrario
  expect(await page.textContent('.result')).toBe('Success');
});

// ✅ BUENO: Espera explícita
it('should load data', async () => {
  await page.click('button');
  await page.waitForSelector('.result'); // ✅ Espera hasta estar visible
  expect(await page.textContent('.result')).toBe('Success');
});
```

### Si no se puede fixear inmediatamente

```markdown
## Test Flaky — [Nombre del test]

**Archivo:** `tests/xxx.test.ts`
**Frecuencia:** ~10% de las veces
**Causa probable:** [timing/race condition/estado compartido]
**Workaround:** Re-run test
**Issue:** [link al issue si existe]
```

---

## Checklist de Calidad de Tests

```
[ ] El test es legible y describe comportamiento
[ ] El test es aislado (no depende de otros tests)
[ ] El test es determinístico (mismo resultado siempre)
[ ] El test es rápido (<100ms para unitarios)
[ ] Los mocks se limpian después de cada test
[ ] Hay assertions específicos (no solo "should work")
[ ] El nombre del test describe qué y cuándo
[ ] Se prueban casos edge y errores
```

---

## Referencias

- [Jest Documentation](https://jestjs.io/)
- [Testing Library](https://testing-library.com/)
- [Playwright Documentation](https://playwright.dev/)
- [Pragmatic Testing](https://kentcdodds.com/blog/pragmatic-testing)

---

**Última actualización:** [YYYY-MM-DD]
