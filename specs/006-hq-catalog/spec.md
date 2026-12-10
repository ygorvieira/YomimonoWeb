# Feature Specification: Catálogo de HQ

**Feature Branch**: `feature/yg-hq-catalog`

**Created**: 2026-12-10

**Status**: Implemented

## User Stories

### User Story 1 — Ver todas as minhas HQs
Como usuário, quero um catálogo "HQ" que liste todas as edições (BookEditions) que já cadastrei dentro dos meus encadernados, sem precisar abrir livro por livro.

### User Story 2 — Cadastrar HQ avulsa
Como usuário, quero cadastrar uma HQ que não faz parte de nenhum encadernado, com as mesmas informações de um livro (autores, organizadores, gêneros, editora, ano, páginas, capa, descrição, status de leitura, curtida, digital) mais o número da edição.

### User Story 3 — Origem da HQ
Como usuário, quero saber se uma HQ do catálogo é avulsa ou vem de um encadernado e, nesse caso, ir até o livro de origem.

## Requirements

### Functional Requirements

- **FR-001**: `BookEdition` passa a ter dois tipos: **edição de encadernado** (`BookId` preenchido) e **HQ avulsa** (`BookId` nulo, `UserId` preenchido)
- **FR-002**: HQ avulsa DEVE ter Nome (obrigatório, máx. 200), Número (> 0), pelo menos um autor ou organizador, pelo menos um gênero, Editora (obrigatória, máx. 150) e Ano de publicação (1000..ano atual), com as mesmas regras de validação de `Book`
- **FR-003**: HQ avulsa PODE ter Descrição, Páginas (> 0), Capa, Status de leitura (máx. 20), Curtida e Digital
- **FR-004**: GET /api/comics DEVE listar, paginado e ordenado por Nome e Número, as HQs avulsas do usuário autenticado **e** as edições dos livros (não excluídos) do usuário autenticado
- **FR-005**: GET /api/comics DEVE aceitar `searchTerm` (nome da HQ), `source` (`Standalone` | `Book`), `page` e `pageSize` (máx. 100)
- **FR-006**: Edições de encadernado herdam do livro de origem: autores, organizadores, gêneros, editora, ano, capa, status de leitura, curtida e digital
- **FR-007**: GET /api/comics/{id} DEVE retornar qualquer HQ do usuário (avulsa ou de encadernado)
- **FR-008**: POST /api/comics DEVE criar uma HQ avulsa com o `UserId` do usuário autenticado
- **FR-009**: PUT, PATCH /status e DELETE em /api/comics/{id} só se aplicam a HQs avulsas; para edição de encadernado retornam 400 com a mensagem "Edições de encadernados devem ser alteradas pelo livro."
- **FR-010**: HQ de outro usuário (ou de livro de outro usuário) DEVE retornar 404
- **FR-011**: DELETE é lógico (`DeletedAt`), como em `Book`
- **FR-012**: Frontend DEVE ter o menu "HQ" com listagem (busca, filtro por origem, paginação), indicando a origem de cada HQ; edições de encadernado linkam para o livro; HQs avulsas têm editar/excluir
- **FR-013**: Frontend DEVE ter formulário de HQ avulsa (criar/editar) com os mesmos campos do formulário de livro, mais Número

### Non-Functional Requirements

- **NFR-001**: Migration NÃO pode apagar nem alterar dados existentes; edições existentes continuam ligadas aos seus livros
- **NFR-002**: `BookEdition` passa a herdar de `BaseEntity` (Constitution V); edições existentes recebem `CreatedAt`/`UpdatedAt` = data da migration
- **NFR-003**: Todos os handlers retornam `Result<T>` (Constitution V)
- **NFR-004**: TDD obrigatório (Constitution II); integração cobre listagem combinada, isolamento entre usuários e bloqueio de alteração de edição de encadernado (Constitution III)

## Data Model Changes

### BookEdition (entidade)
```
  Guid Id, string Name, int Number            ← já existentes
~ Guid? BookId                                ← passa a ser opcional
+ BaseEntity (CreatedAt, UpdatedAt, DeletedAt)
+ Guid? UserId                                ← FK AspNetUsers (Restrict), índice; só HQ avulsa
+ int? PublicationYear, string? Publisher (150), string? Description (2000),
  int? PageCount, string? CoverUrl (500), string? ReadingStatus (20),
  bool IsLiked, bool IsDigital                ← só HQ avulsa
+ ICollection<BookEditionAuthor> Authors      ← (BookEditionId, AuthorId, Role)
+ ICollection<BookEditionGenre> Genres        ← (BookEditionId, GenreId)
```

### Novas tabelas
```
BookEditionAuthors (BookEditionId, AuthorId, Role)  PK composta, cascade na edição, restrict no autor
BookEditionGenres  (BookEditionId, GenreId)         PK composta, cascade na edição, restrict no gênero
```

## API

| Método | Rota | Descrição |
|---|---|---|
| GET | /api/comics?searchTerm&source&page&pageSize | Catálogo combinado |
| GET | /api/comics/{id} | Detalhe |
| POST | /api/comics | Cria HQ avulsa |
| PUT | /api/comics/{id} | Atualiza HQ avulsa |
| PATCH | /api/comics/{id}/status | Status/curtida de HQ avulsa |
| DELETE | /api/comics/{id} | Exclui HQ avulsa |

### ComicDto
```
Id, Name, Number, Source ("Standalone" | "Book"), BookId?, BookTitle?,
AuthorIds[], AuthorNames[], OrganizerIds[], OrganizerNames[],
PublicationYear?, Publisher?, GenreIds[], GenreNames[],
Description?, PageCount?, CoverUrl?, ReadingStatus?, IsLiked, IsDigital,
CreatedAt, UpdatedAt
```

## Ambiguities & Decisions

1. **Entidade nova ou `BookEdition`?** → `BookEdition` com `BookId` opcional: o catálogo vira uma única consulta na mesma tabela, sem UNION entre entidades.
2. **Editar edição de encadernado pelo catálogo?** → Não. Continua sendo editada no formulário do livro; o catálogo é só leitura para elas.
3. **Escopo** → Por usuário, como `Book` (spec 005).
4. **IDs de edições de encadernado não são estáveis**: o update do livro recria as edições. Por isso o frontend linka essas HQs para o livro, não para o ID da edição.
5. **Relatórios** → HQs avulsas não entram nos relatórios nesta entrega.
