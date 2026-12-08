# Feature Specification: Livros por Usuário e Administração de Autores/Gêneros

**Feature Branch**: `feature/yg-user-books`

**Created**: 2026-12-08

**Status**: Implemented

## User Stories

### User Story 1 — Biblioteca individual
Como usuário, quero cadastrar meus próprios livros e ver apenas eles (listagem, detalhe, edição, exclusão e relatórios), sem enxergar os livros de outros usuários.

### User Story 2 — Autores e Gêneros globais
Como usuário, quero escolher autores e gêneros de um catálogo comum a todos, mantido apenas pelo administrador.

### User Story 3 — Preservação dos dados do administrador
Como administrador, não quero perder nenhum livro já cadastrado: todos os livros existentes passam a pertencer à minha conta.

## Requirements

### Functional Requirements

- **FR-001**: Book DEVE ter `UserId` (dono), FK para `AspNetUsers` com `ON DELETE RESTRICT`
- **FR-002**: POST /api/books DEVE gravar o livro com o `UserId` do usuário autenticado (claim `sub`)
- **FR-003**: GET /api/books, GET /api/books/{id}, PUT, PATCH status, DELETE e GET /api/reports DEVEM considerar apenas livros do usuário autenticado
- **FR-004**: Acesso a livro de outro usuário DEVE retornar 404 (não revela existência)
- **FR-005**: Existe a role `Admin`; o admin é identificado pela configuração `Admin:Email` (env `Admin__Email`)
- **FR-006**: No startup, se o usuário de `Admin:Email` existir, ele recebe a role `Admin` e todos os livros com `UserId` nulo são atribuídos a ele
- **FR-007**: Ao se cadastrar (register) ou ser criado via `seed-user` com o email de `Admin:Email`, o usuário recebe a role `Admin`
- **FR-008**: POST/PUT/DELETE de /api/authors e /api/genres DEVEM exigir role `Admin` (403 para os demais)
- **FR-009**: GET de /api/authors e /api/genres continua disponível para qualquer usuário autenticado
- **FR-010**: JWT DEVE conter claim de role; `AuthResponse` DEVE expor `IsAdmin`
- **FR-011**: Frontend DEVE ocultar criação/edição/exclusão de autores e gêneros para não-admin e proteger essas rotas com `adminGuard`

### Non-Functional Requirements

- **NFR-001**: Migration NÃO pode apagar nem alterar dados existentes; a coluna `UserId` é criada nula e preenchida no startup (FR-006)
- **NFR-002**: Livros sem dono (antes da configuração do admin) ficam invisíveis, mas preservados
- **NFR-003**: Todos os handlers retornam `Result<T>` (Constitution V)
- **NFR-004**: TDD obrigatório (Constitution II); integração cobre isolamento entre usuários e restrição de admin (Constitution III)

## Data Model Changes

### Book (entidade)
```
+ Guid? UserId   ← FK AspNetUsers (Restrict), índice
```

### Identity
```
+ Role "Admin"
```

## Deploy

1. Definir `Admin__Email` com o email da conta admin existente (docker-compose / appsettings)
2. Subir a aplicação: a migration cria a coluna e o startup atribui os livros existentes ao admin
