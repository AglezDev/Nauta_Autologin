---
name: database-migrations
description: Workflow para crear, aplicar y revertir migraciones de base de datos
---

# Database Migrations Workflow

## Cuándo usar esta skill

- Cuando necesitas cambiar el schema de la base de datos
- Cuando agregas nuevas tablas o columnas
- Cuando necesitas rollback de cambios
- Cuando trabajas en equipo con DB compartida

## Instrucciones

### 1. Principios de Migraciones

```
[ ] Cada migración es inmutables (nunca editar después de aplicar)
[ ] Migraciones son secuenciales y ordenadas
[ ] Cada migración tiene up() y down()
[ ] Nombres descriptivos con timestamp
[ ] Una migración = un cambio lógico
[ ] Testear en local antes de aplicar a producción
```

### 2. Estructura de Migración

```
migrations/
├── 20260314103000_create_users_table.sql
├── 20260314104500_add_email_index.sql
├── 20260315120000_create_posts_table.sql
└── ...
```

**Formato de nombre:** `YYYYMMDDHHMMSS_descripcion_corta.sql`

### 3. Crear Migración

**Ejemplo con Prisma:**

```bash
# Editar schema.prisma
# Luego generar migración
npx prisma migrate dev --name create_users_table

# Para producción (sin seed)
npx prisma migrate deploy
```

**Ejemplo SQL raw:**

```sql
-- 20260314103000_create_users_table.sql

-- UP: Aplicar cambio
CREATE TABLE users (
  id VARCHAR(20) PRIMARY KEY,
  email VARCHAR(255) UNIQUE NOT NULL,
  password_hash VARCHAR(255) NOT NULL,
  name VARCHAR(100) NOT NULL,
  role VARCHAR(20) DEFAULT 'user',
  created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_users_email ON users(email);

-- DOWN: Revertir cambio
DROP INDEX IF EXISTS idx_users_email;
DROP TABLE IF EXISTS users;
```

### 4. Migraciones Comunes

**Agregar columna:**

```sql
-- UP
ALTER TABLE users 
ADD COLUMN phone VARCHAR(20),
ADD COLUMN avatar_url VARCHAR(500);

CREATE INDEX idx_users_phone ON users(phone);

-- DOWN
DROP INDEX IF EXISTS idx_users_phone;
ALTER TABLE users 
DROP COLUMN phone,
DROP COLUMN avatar_url;
```

**Modificar columna:**

```sql
-- UP
ALTER TABLE users 
ALTER COLUMN name SET NOT NULL,
ALTER COLUMN name TYPE VARCHAR(200);

-- DOWN
ALTER TABLE users 
ALTER COLUMN name TYPE VARCHAR(100),
ALTER COLUMN name DROP NOT NULL;
```

**Agregar foreign key:**

```sql
-- UP
ALTER TABLE posts
ADD COLUMN user_id VARCHAR(20) NOT NULL,
ADD CONSTRAINT fk_posts_user 
  FOREIGN KEY (user_id) 
  REFERENCES users(id) 
  ON DELETE CASCADE;

CREATE INDEX idx_posts_user_id ON posts(user_id);

-- DOWN
DROP INDEX IF EXISTS idx_posts_user_id;
ALTER TABLE posts
DROP CONSTRAINT fk_posts_user,
DROP COLUMN user_id;
```

**Crear tabla intermedia (many-to-many):**

```sql
-- UP
CREATE TABLE post_tags (
  post_id VARCHAR(20) NOT NULL,
  tag_id VARCHAR(20) NOT NULL,
  created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (post_id, tag_id),
  CONSTRAINT fk_post_tags_post 
    FOREIGN KEY (post_id) REFERENCES posts(id) ON DELETE CASCADE,
  CONSTRAINT fk_post_tags_tag 
    FOREIGN KEY (tag_id) REFERENCES tags(id) ON DELETE CASCADE
);

-- DOWN
DROP TABLE IF EXISTS post_tags;
```

### 5. Seed Data

**Ejemplo de seed:**

```sql
-- seeds/001_roles.sql

INSERT INTO roles (id, name, description) VALUES
  ('role_admin', 'admin', 'Administrador con acceso total'),
  ('role_user', 'user', 'Usuario estándar'),
  ('role_moderator', 'moderator', 'Moderador de contenido')
ON CONFLICT (id) DO NOTHING;

-- seeds/002_admin_user.sql

INSERT INTO users (id, email, password_hash, name, role)
SELECT 
  'usr_admin',
  'admin@example.com',
  '$2b$12$hashedpassword...',
  'Admin User',
  'admin'
WHERE NOT EXISTS (
  SELECT 1 FROM users WHERE id = 'usr_admin'
);
```

### 6. Comandos de Migración

**Prisma:**

```bash
# Desarrollo (aplica y genera cliente)
npx prisma migrate dev

# Producción (solo aplica)
npx prisma migrate deploy

# Ver status
npx prisma migrate status

# Resetear DB
npx prisma migrate reset

# Generar cliente sin migrar
npx prisma generate

# Abrir DB studio
npx prisma studio
```

**Knex:**

```bash
# Crear migración
npx knex migrate:make create_users_table

# Aplicar migraciones
npx knex migrate:latest

# Revertir última
npx knex migrate:rollback

# Ver status
npx knex migrate:status

# Seed
npx knex seed:run
```

**TypeORM:**

```bash
# Generar desde entidades
npm run typeorm migration:generate -- -n CreateUsersTable

# Aplicar
npm run typeorm migration:run

# Revertir
npm run typeorm migration:revert
```

### 7. Migraciones en Producción

**Script de deploy:**

```bash
#!/bin/bash
# scripts/deploy-db.sh

set -e

echo "Starting database migration..."

# Backup primero
pg_dump $DATABASE_URL > backup_$(date +%Y%m%d_%H%M%S).sql

# Aplicar migraciones
npx prisma migrate deploy

# Verificar
npx prisma migrate status

echo "Migration completed successfully"
```

**CI/CD pipeline:**

```yaml
# .github/workflows/db-migrate.yml
name: Database Migrations

on:
  push:
    branches: [main]
    paths:
      - 'prisma/migrations/**'

jobs:
  migrate:
    runs-on: ubuntu-latest
    environment: production
    
    steps:
      - uses: actions/checkout@v4
      
      - name: Setup Node
        uses: actions/setup-node@v4
        
      - name: Install dependencies
        run: npm ci
        
      - name: Run migrations
        run: npx prisma migrate deploy
        env:
          DATABASE_URL: ${{ secrets.DATABASE_URL }}
          
      - name: Verify migration
        run: npx prisma migrate status
```

### 8. Rollback de Emergencia

```bash
# Revertir última migración
npx prisma migrate resolve --rolled-back <migration_name>

# O SQL directo
psql $DATABASE_URL -f migrations/<migration_name>_down.sql

# Restaurar backup
psql $DATABASE_URL < backup_YYYYMMDD_HHMMSS.sql
```

### 9. Verificación Post-Migración

```sql
-- Verificar tabla creada
\d users

-- Verificar índices
SELECT indexname, indexdef 
FROM pg_indexes 
WHERE tablename = 'users';

-- Verificar foreign keys
SELECT 
  tc.table_name, 
  kcu.column_name, 
  ccu.table_name AS foreign_table
FROM information_schema.table_constraints AS tc 
JOIN information_schema.key_column_usage AS kcu
  ON tc.constraint_name = kcu.constraint_name
JOIN information_schema.constraint_column_usage AS ccu
  ON ccu.constraint_name = tc.constraint_name
WHERE tc.constraint_type = 'FOREIGN KEY';

-- Verificar datos
SELECT COUNT(*) FROM users;
SELECT * FROM users LIMIT 5;
```

### 10. Best Practices

```
[ ] Backup antes de migrar producción
[ ] Testear migración en staging primero
[ ] Migraciones idempotentes (pueden correr 2 veces)
[ ] Down migrations probadas
[ ] No mezclar datos con schema en misma migración
[ ] Migraciones pequeñas y frecuentes
[ ] Lock de tablas mínimo posible
[ ] Índices en columnas de búsqueda
[ ] Foreign keys con ON DELETE apropiado
[ ] Timezones siempre UTC
```

## Referencias

- [Prisma Migrate](https://www.prisma.io/docs/concepts/components/prisma-migrate)
- [Knex Migrations](https://knexjs.org/guide/migrations.html)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
