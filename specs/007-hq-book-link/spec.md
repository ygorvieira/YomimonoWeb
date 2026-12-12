# Feature Specification: HQs editáveis e associadas a livros

**Feature Branch**: `feature/yg-hq-book-link`

**Created**: 2026-12-10

**Status**: Implemented

**Altera**: [006 — Catálogo de HQ](../006-hq-catalog/spec.md) (FR-006, FR-009 e decisões 2 e 4)

## User Stories

### User Story 1 — Editar HQ de encadernado
Como usuário, quero editar pelo catálogo os dados de uma HQ que faz parte de um encadernado (nome, número, autores, gêneros, status etc.), sem ficar preso aos dados do livro.

### User Story 2 — Associar HQ a um livro
Como usuário, ao cadastrar ou editar uma HQ, quero escolher (opcionalmente) um livro meu ao qual ela pertence, trocar de livro ou desvincular a HQ do livro.

### User Story 3 — Excluir HQ de encadernado
Como usuário, quero excluir pelo catálogo uma HQ de encadernado, removendo-a também do livro.

## Requirements

### Functional Requirements

- **FR-001**: Toda HQ (avulsa ou de encadernado) tem os mesmos campos próprios: nome, número, autores/organizadores, gêneros, editora, ano, descrição, páginas, capa, status de leitura, curtida e digital
- **FR-002**: Em HQ de encadernado, campo próprio vazio **herda do livro**: autores/organizadores (como conjunto), gêneros, editora, ano, capa, status de leitura, curtida e digital. Descrição e páginas **não** são herdadas (descrevem o livro inteiro)
- **FR-003**: PUT, PATCH /status e DELETE em /api/comics/{id} passam a valer para HQs de encadernado; o que for salvo vira dado próprio da HQ
- **FR-004**: POST /api/comics e PUT /api/comics/{id} aceitam `bookId` (opcional) para associar a HQ a um livro do usuário; livro inexistente, excluído ou de outro usuário → 400 "Livro não encontrado."
- **FR-005**: HQ associada a livro pode ser cadastrada só com nome e número; os demais campos vazios herdam do livro. HQ sem livro mantém as validações da spec 006 (FR-002)
- **FR-006**: Ao associar uma HQ a um livro, o livro passa a ser encadernado (`IsTradePaperback = true`)
- **FR-007**: PUT /api/comics/{id} aceita `removeFromBook: true` para desvincular a HQ do livro; antes de desvincular, os dados herdados são copiados para a HQ, que vira avulsa e completa. `bookId` e `removeFromBook` juntos → 400
- **FR-008**: DELETE de HQ de encadernado é lógico (`DeletedAt`) e a HQ deixa de aparecer no livro
- **FR-009**: Atualizar um livro **preserva** as edições existentes (mesmo ID e dados próprios): `BookEditionDto` passa a ter `Id`; edições enviadas com `Id` (ou, sem `Id`, com mesmo nome e número) são atualizadas, novas são criadas e as ausentes são excluídas logicamente
- **FR-010**: Frontend: HQs de encadernado têm editar/excluir no catálogo (mantendo o link para o livro); o formulário de HQ tem o campo "Livro (opcional)" com busca por título e a opção de desvincular. Com livro selecionado, os campos além de nome e número deixam de ser obrigatórios

### Non-Functional Requirements

- **NFR-001**: Migration NÃO apaga dados. `IsLiked`/`IsDigital` de `BookEditions` passam a aceitar nulo; nas edições de encadernado existentes ficam nulos (herdam do livro, como hoje)
- **NFR-002**: Todos os handlers retornam `Result<T>` (Constitution V); TDD (Constitution II); integração cobre edição, associação, desvínculo, exclusão e preservação de edições no update do livro (Constitution III)

## Data Model Changes

### BookEdition
```
~ bool? IsLiked, bool? IsDigital   ← nulo = herda do livro
```

### DTOs
```
BookEditionDto  + Guid? Id
CreateComicDto  ~ int? PublicationYear, string? Publisher   + Guid? BookId
UpdateComicDto  + Guid? BookId, bool RemoveFromBook
```

## Ambiguities & Decisions

1. **Herança x cópia** → Herança dinâmica enquanto o campo da HQ estiver vazio. O formulário de edição vem preenchido com os valores efetivos; ao salvar, eles passam a ser da HQ.
2. **Status "sem status" em HQ de encadernado** → Status vazio herda o do livro; não há como forçar "sem status" se o livro tiver um.
3. **Excluir edição pelo formulário do livro** → Exclusão lógica, igual à exclusão pelo catálogo.
