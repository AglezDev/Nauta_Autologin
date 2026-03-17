---
name: git-advanced-workflows
description: Workflows avanzados de Git para trabajo en equipo y resolución de conflictos
---

# Git Advanced Workflows

## Cuándo usar esta skill

- Cuando necesitas resolver conflictos de merge
- Cuando trabajas con múltiples ramas en paralelo
- Cuando necesitas revertir cambios problemáticos
- Cuando quieres mantener un historial limpio

## Instrucciones

### 1. Estrategia de Ramas por Agente

```
main (producción)
  │
  ├── develop (integración)
  │     │
  │     ├── agent/A-backend
  │     ├── agent/B-frontend
  │     └── agent/C-infra
  │
  └── feature/* (características específicas)
```

**Comandos de setup:**

```bash
# Crear rama de agente
git checkout -b agent/A-backend

# Configurar upstream
git push -u origin agent/A-backend

# Ver ramas locales
git branch -a

# Ver ramas remotas
git branch -r
```

### 2. Commits Atómicos

**Reglas:**
- Un commit = un cambio lógico
- Commits pequeños y frecuentes
- Mensajes descriptivos en presente

**Formato de mensaje:**

```
<tipo>(<scope>): <descripción breve>

[cuerpo opcional - más detalles]

[footer opcional - issues relacionados]
```

**Tipos:**
- `feat`: Nueva funcionalidad
- `fix`: Corrección de bug
- `refactor`: Refactorización (no cambia comportamiento)
- `test`: Agregar/modificar tests
- `docs`: Cambios en documentación
- `chore`: Cambios de configuración/build
- `perf`: Mejora de performance
- `style`: Cambios de formato (no cambian lógica)

**Ejemplos:**

```bash
# Bueno
git commit -m "feat(api): add user authentication endpoint"
git commit -m "fix(users): resolve email validation edge case"
git commit -m "test(api): add integration tests for user endpoints"

# Malo
git commit -m "stuff"
git commit -m "fixed things"
git commit -m "WIP"
```

### 3. Resolución de Conflictos

**Cuando hay conflicto en merge:**

```bash
# 1. Ver qué archivos tienen conflicto
git status

# 2. Abrir archivo con conflicto
# Verás marcadores como:
# <<<<<<< HEAD
# tu código
# =======
# código de la otra rama
# >>>>>>> other-branch

# 3. Editar manualmente resolviendo el conflicto
# 4. Marcar como resuelto
git add archivo-con-conflicto.ts

# 5. Completar merge
git commit -m "merge: resolve conflict in archivo-con-conflicto.ts"

# O usar herramienta visual
git mergetool
```

**Prevención de conflictos:**

```bash
# Antes de empezar a trabajar
git fetch origin
git rebase origin/main

# Antes de hacer push
git pull --rebase origin main

# Si trabajas en paralelo, comunicar qué archivos tocas
```

### 4. Rebase Interactivo

**Para limpiar historial antes de merge:**

```bash
# Rebase interactivo últimos N commits
git rebase -i HEAD~3

# Opciones disponibles:
# p, pick   = usar commit
# r, reword = usar commit, editar mensaje
# e, edit   = usar commit, detener para amend
# s, squash = usar commit, mezclar con anterior
# f, fixup  = como squash, descartar mensaje
# d, drop   = eliminar commit
```

**Ejemplo de limpieza:**

```bash
# Antes:
abc123 WIP: add user endpoint
def456 fix typo
ghi789 WIP: more changes
jkl012 test: add tests

# Después de rebase -i (squash WIP commits):
abc123 feat(api): add user endpoint with tests
```

### 5. Stash para Cambios Temporales

```bash
# Guardar cambios sin commitear
git stash save "WIP: user endpoint"

# Ver stashes
git stash list

# Aplicar último stash
git stash pop

# Aplicar stash específico
git stash apply stash@{1}

# Crear rama desde stash
git stash branch feature-branch stash@{0}
```

### 6. Revertir Cambios

**Revertir commit específico:**

```bash
# Crear commit que deshace cambios de commit específico
git revert abc123

# Revertir múltiples commits
git revert abc123..def456

# Revertir sin crear commit (para editar antes)
git revert -n abc123
```

**Deshacer cambios locales:**

```bash
# Deshacer cambios en archivo (antes de add)
git checkout -- archivo.ts

# Deshacer staged (después de add)
git reset HEAD archivo.ts

# Resetear todo a último commit
git reset --hard HEAD
```

### 7. Cherry-pick

**Aplicar commit específico de otra rama:**

```bash
# Aplicar commit específico
git cherry-pick abc123

# Aplicar rango de commits
git cherry-pick abc123..def456

# Si hay conflicto, resolver y continuar
git cherry-pick --continue
```

### 8. Bisect para Encontrar Bugs

**Encontrar commit que introdujo bug:**

```bash
# Iniciar bisect
git bisect start

# Marcar commit actual como malo
git bisect bad

# Marcar commit antiguo como bueno
git bisect good abc123

# Git te lleva a commit intermedio
# Testear y marcar bueno o malo
git bisect good  # o git bisect bad

# Repetir hasta encontrar el commit problemático
# Git mostrará: abc123 is the first bad commit

# Terminar bisect
git bisect reset
```

### 9. Hooks de Git

**Pre-commit hook (`.git/hooks/pre-commit`):**

```bash
#!/bin/bash
# Ejecutar linter antes de commit
npm run lint

# Ejecutar tests rápidos
npm run test:quick

# Si algo falla, el commit se cancela
if [ $? -ne 0 ]; then
  echo "Pre-commit checks failed"
  exit 1
fi
```

**Pre-push hook (`.git/hooks/pre-push`):**

```bash
#!/bin/bash
# Ejecutar tests completos antes de push
npm test

# Verificar build
npm run build

if [ $? -ne 0 ]; then
  echo "Pre-push checks failed"
  exit 1
fi
```

### 10. Workflows para Multi-Agente

**Setup inicial:**

```bash
# Cada agente en su rama
git checkout -b agent/A-backend
git checkout -b agent/B-frontend
git checkout -b agent/C-infra

# Push de todas las ramas
git push -u origin agent/A-backend
git push -u origin agent/B-frontend
git push -u origin agent/C-infra
```

**Merge coordinado por Orquestador:**

```bash
# Orquestador mergea ramas completadas
git checkout develop
git pull origin develop

# Mergear ramas una por una
git merge agent/A-backend
git merge agent/B-frontend
git merge agent/C-infra

# Resolver conflictos si hay
# ...

# Push a develop
git push origin develop
```

**Sincronización frecuente:**

```bash
# Cada agente sincroniza con develop periódicamente
git fetch origin
git rebase origin/develop

# Si hay conflicto, resolver y continuar
git rebase --continue
```

## Comandos de Referencia Rápida

```bash
# === RAMAS ===
git branch                    # Listar ramas locales
git branch -r                 # Listar ramas remotas
git branch -a                 # Listar todas
git checkout -b <rama>        # Crear y cambiar a rama
git checkout <rama>           # Cambiar de rama
git branch -d <rama>          # Eliminar rama local
git push origin --delete <rama> # Eliminar rama remota

# === COMMITS ===
git commit -m "mensaje"       # Commit con mensaje
git commit --amend            # Modificar último commit
git log --oneline             # Ver historial compacto
git log --graph --oneline     # Ver historial con gráfico

# === SYNC ===
git fetch                     # Traer cambios remotos
git pull                      # Fetch + merge
git pull --rebase             # Fetch + rebase
git push                      # Push cambios
git push -u origin <rama>     # Push con upstream

# === INSPECCIÓN ===
git status                    # Estado actual
git diff                      # Cambios no staged
git diff --staged             # Cambios staged
git diff <rama1>..<rama2>     # Diff entre ramas
git show <commit>             # Ver cambios de commit

# === RESOLUCIÓN ===
git merge <rama>              # Mergear rama
git rebase <rama>             # Rebase sobre rama
git rebase -i HEAD~N          # Rebase interactivo
git mergetool                 # Herramienta visual de merge
git stash                     # Guardar cambios temporalmente
```

## Referencias

- [Pro Git Book](https://git-scm.com/book)
- [Conventional Commits](https://www.conventionalcommits.org/)
- [Git Flight Rules](https://github.com/k88hudson/git-flight-rules)
