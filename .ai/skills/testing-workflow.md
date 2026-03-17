---
name: testing-workflow
description: Workflow completo para escribir tests unitarios, de integración y E2E
---

# Testing Workflow

## Cuándo usar esta skill

- Cuando necesitas escribir tests para código nuevo
- Cuando estás configurando testing en un proyecto
- Cuando necesitas depurar tests fallidos
- Cuando quieres mejorar cobertura de tests

## Instrucciones

### 1. Pirámide de Testing

```
        /\
       /  \      E2E Tests (10%)
      /----\     - Flujos críticos
     /      \    - Lento, costoso
    /--------\   
   /          \  Integration Tests (20%)
  /------------\ - APIs, DB, servicios
 /              \- Rápido, confiable
/----------------\
 Unit Tests (70%)
 - Funciones puras
 - Muy rápido, barato
```

### 2. Estructura de Test (AAA Pattern)

```typescript
describe('UserService', () => {
  it('should create user successfully', async () => {
    // ARRANGE - Preparar datos y mocks
    const mockUserRepository = {
      save: jest.fn().mockResolvedValue({ id: 'usr_123' }),
    };
    const userService = new UserService(mockUserRepository);
    
    const userData = {
      email: 'test@example.com',
      password: 'secure123',
    };

    // ACT - Ejecutar la función
    const result = await userService.createUser(userData);

    // ASSERT - Verificar resultados
    expect(result).toEqual({ id: 'usr_123' });
    expect(mockUserRepository.save).toHaveBeenCalledWith(userData);
  });
});
```

### 3. Tests Unitarios

**Características:**
- Aislados (sin DB, sin red)
- Rápidos (<10ms por test)
- Determinísticos (mismo input = mismo output)
- Usan mocks/stubs

**Ejemplo completo:**

```typescript
import { UserService } from '../UserService';
import { UserRepository } from '../UserRepository';
import { EmailService } from '../EmailService';

describe('UserService', () => {
  let mockUserRepository: jest.Mocked<UserRepository>;
  let mockEmailService: jest.Mocked<EmailService>;
  let userService: UserService;

  beforeEach(() => {
    // Setup de mocks
    mockUserRepository = {
      findByEmail: jest.fn(),
      save: jest.fn(),
      findById: jest.fn(),
      delete: jest.fn(),
    };
    
    mockEmailService = {
      sendWelcomeEmail: jest.fn(),
      sendPasswordReset: jest.fn(),
    };

    userService = new UserService(mockUserRepository, mockEmailService);
  });

  afterEach(() => {
    // Limpiar mocks después de cada test
    jest.clearAllMocks();
  });

  describe('createUser', () => {
    it('should create user and send welcome email', async () => {
      // Arrange
      mockUserRepository.findByEmail.mockResolvedValue(null);
      mockUserRepository.save.mockResolvedValue({
        id: 'usr_123',
        email: 'test@example.com',
        role: 'user',
      });

      // Act
      const result = await userService.createUser({
        email: 'test@example.com',
        password: 'secure123',
      });

      // Assert
      expect(result).toEqual({
        id: 'usr_123',
        email: 'test@example.com',
        role: 'user',
      });
      expect(mockUserRepository.save).toHaveBeenCalledTimes(1);
      expect(mockEmailService.sendWelcomeEmail).toHaveBeenCalledTimes(1);
    });

    it('should throw error if email already exists', async () => {
      // Arrange
      mockUserRepository.findByEmail.mockResolvedValue({
        id: 'usr_456',
        email: 'existing@example.com',
      });

      // Act & Assert
      await expect(
        userService.createUser({
          email: 'existing@example.com',
          password: 'secure123',
        })
      ).rejects.toThrow('Email already exists');
      
      expect(mockUserRepository.save).not.toHaveBeenCalled();
      expect(mockEmailService.sendWelcomeEmail).not.toHaveBeenCalled();
    });
  });

  describe('deleteUser', () => {
    it('should delete user successfully', async () => {
      // Arrange
      mockUserRepository.findById.mockResolvedValue({
        id: 'usr_123',
        email: 'test@example.com',
      });
      mockUserRepository.delete.mockResolvedValue(true);

      // Act
      const result = await userService.deleteUser('usr_123');

      // Assert
      expect(result).toBe(true);
      expect(mockUserRepository.delete).toHaveBeenCalledWith('usr_123');
    });

    it('should throw error if user not found', async () => {
      // Arrange
      mockUserRepository.findById.mockResolvedValue(null);

      // Act & Assert
      await expect(
        userService.deleteUser('usr_nonexistent')
      ).rejects.toThrow('User not found');
    });
  });
});
```

### 4. Tests de Integración

**Características:**
- Usan DB real (en contenedor)
- Testean APIs completas
- Rápidos (<100ms por test)
- Aislados entre sí

**Ejemplo con Supertest:**

```typescript
import request from 'supertest';
import { app } from '../../app';
import { db } from '../../db';
import { createUser } from '../factories/userFactory';

describe('POST /api/users', () => {
  // Setup de DB antes de cada test
  beforeEach(async () => {
    await db.migrate.up();
  });

  // Limpiar DB después de cada test
  afterEach(async () => {
    await db.migrate.down();
  });

  it('should create user and return 201', async () => {
    const response = await request(app)
      .post('/api/users')
      .send({
        email: 'test@example.com',
        password: 'secure123',
        name: 'Test User',
      })
      .expect(201);

    expect(response.body).toMatchObject({
      data: {
        id: expect.stringMatching(/^usr_/),
        email: 'test@example.com',
        name: 'Test User',
      },
    });
  });

  it('should return 400 if email is invalid', async () => {
    const response = await request(app)
      .post('/api/users')
      .send({
        email: 'invalid-email',
        password: 'secure123',
      })
      .expect(400);

    expect(response.body.error.code).toBe('VALIDATION_ERROR');
  });

  it('should return 409 if email already exists', async () => {
    await createUser({ email: 'existing@example.com' });

    const response = await request(app)
      .post('/api/users')
      .send({
        email: 'existing@example.com',
        password: 'secure123',
      })
      .expect(409);

    expect(response.body.error.code).toBe('EMAIL_EXISTS');
  });

  it('should hash password before saving', async () => {
    const response = await request(app)
      .post('/api/users')
      .send({
        email: 'test@example.com',
        password: 'secure123',
      });

    // Verificar en DB que el password está hasheado
    const user = await db.user.findUnique({
      where: { email: 'test@example.com' },
    });
    
    expect(user.password).not.toBe('secure123');
    expect(user.password).toMatch(/^\$2[aby]\$/); // bcrypt format
  });
});
```

### 5. Tests E2E (Playwright)

**Características:**
- Navegador real
- Flujos completos de usuario
- Lentos (>1s por test)
- Solo para críticos

**Ejemplo:**

```typescript
import { test, expect } from '@playwright/test';

test.describe('Authentication Flow', () => {
  test.beforeEach(async ({ page }) => {
    // Navegar a la app antes de cada test
    await page.goto('/');
  });

  test('should register and login successfully', async ({ page }) => {
    // Registro
    await page.click('[data-testid="register-link"]');
    await page.fill('[data-testid="email-input"]', 'test@example.com');
    await page.fill('[data-testid="password-input"]', 'secure123');
    await page.fill('[data-testid="name-input"]', 'Test User');
    await page.click('[data-testid="submit-button"]');

    // Verificar redirección a dashboard
    await page.waitForURL('/dashboard');
    await expect(page.locator('[data-testid="welcome-message"]'))
      .toHaveText('Welcome, Test User!');

    // Logout
    await page.click('[data-testid="logout-button"]');
    await page.waitForURL('/');

    // Login con las mismas credenciales
    await page.click('[data-testid="login-link"]');
    await page.fill('[data-testid="email-input"]', 'test@example.com');
    await page.fill('[data-testid="password-input"]', 'secure123');
    await page.click('[data-testid="submit-button"]');

    await page.waitForURL('/dashboard');
    await expect(page.locator('[data-testid="user-email"]'))
      .toHaveText('test@example.com');
  });

  test('should show error for invalid credentials', async ({ page }) => {
    await page.click('[data-testid="login-link"]');
    await page.fill('[data-testid="email-input"]', 'wrong@example.com');
    await page.fill('[data-testid="password-input"]', 'wrongpassword');
    await page.click('[data-testid="submit-button"]');

    await expect(page.locator('[data-testid="error-message"]'))
      .toHaveText('Invalid email or password');
  });
});
```

### 6. Factory Pattern para Test Data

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
  const user = await db.user.create({
    data: {
      email: options.email ?? faker.internet.email(),
      password: options.password ?? 'hashed_password_123',
      name: options.name ?? faker.person.fullName(),
      role: options.role ?? 'user',
    },
  });
  
  return user;
}

export async function createAdmin(options: UserFactoryOptions = {}) {
  return createUser({ ...options, role: 'admin' });
}
```

### 7. Debugging Tests

**Cuando un test falla:**

```typescript
// 1. Agregar logs temporales
console.log('DEBUG: user =', user);

// 2. Usar debugger
debugger; // Pausar ejecución

// 3. Verificar mocks
console.log('DEBUG: mock calls =', mockFn.mock.calls);

// 4. Correr test en modo verbose
npm test -- --verbose

// 5. Correr test específico
npm test -- -t "should create user"

// 6. Correr test en modo watch
npm test -- --watch
```

## Checklist de Calidad

```
[ ] Tests son independientes (no dependen de orden)
[ ] Tests son determinísticos (mismo resultado siempre)
[ ] Tests tienen assertions claras y específicas
[ ]Mocks se limpian después de cada test
[ ] Coverage >80% para lógica de negocio
[ ] Tests de integración usan DB aislada
[ ] Tests E2E solo para flujos críticos
[ ] Nombres de tests describen comportamiento esperado
```

## Comandos Útiles

```bash
# Correr todos los tests
npm test

# Correr en modo watch
npm test -- --watch

# Correr test específico
npm test -- -t "nombre del test"

# Correr con coverage
npm test -- --coverage

# Ver reporte de coverage
open coverage/index.html

# Correr tests fallidos primero
npm test -- --onlyFailures

# Correr tests relacionados con archivo cambiado
npm test -- --onlyChanged
```

## Referencias

- [Jest Documentation](https://jestjs.io/)
- [Testing Library](https://testing-library.com/)
- [Playwright Documentation](https://playwright.dev/)
- [Faker.js](https://fakerjs.dev/)
