# Feature Specification: Subtítulo e Volume do Livro

**Feature Branch**: `feature/yg-book-subtitle-volume`

**Created**: 2026-12-13

**Status**: Implemented

## User Stories

### User Story 1 — Subtítulo
Como usuário, quero informar o subtítulo de um livro, para catalogá-lo com o nome completo (ex.: "O Senhor dos Anéis" / "A Sociedade do Anel").

### User Story 2 — Volume
Como usuário, quero informar o número do volume de um livro, para catalogar livros de mesmo título em volumes diferentes (ex.: "Berserk" vol. 1, vol. 2...).

## Requirements

### Functional Requirements

- **FR-001**: Book DEVE ter `Subtitle` (string?, opcional, máx. 200 caracteres)
- **FR-002**: Book DEVE ter `Volume` (int?, opcional, maior que zero)
- **FR-003**: `CreateBookDto`, `UpdateBookDto` e `BookDto` DEVEM ter `Subtitle` e `Volume`
- **FR-004**: No cadastro, subtítulo em branco é gravado como nulo; volume ≤ 0 é recusado com "O volume deve ser maior que zero."
- **FR-005**: Na edição, `null` mantém o valor atual (como os demais campos). Subtítulo vazio (`""`) remove o subtítulo; volume `0` remove o volume; volume negativo é recusado
- **FR-006**: Subtítulo com mais de 200 caracteres é recusado com "O subtítulo deve ter no máximo 200 caracteres."
- **FR-007**: GET /api/books ordena por título e, no mesmo título, por volume (sem volume primeiro)
- **FR-008**: A busca `searchTerm` de GET /api/books DEVE encontrar também pelo subtítulo
- **FR-009**: Formulário de livro DEVE ter os campos "Subtítulo" (texto) e "Volume" (numérico, mínimo 1), logo após "Título". Ao editar e limpar o volume, o formulário envia `0` para removê-lo
- **FR-010**: Lista de livros mostra "Vol. N" após o título quando houver volume, e o subtítulo abaixo do título, em texto menor
- **FR-011**: Detalhe do livro mostra o subtítulo abaixo do título e a linha "Volume: N" quando houver

### Non-Functional Requirements

- **NFR-001**: Migration adicionando as colunas `Subtitle` (varchar 200, nulo) e `Volume` (int, nulo) em `Books`, sem quebra de dados existentes
- **NFR-002**: Todos os handlers retornam `Result<T>` (Constitution V)
- **NFR-003**: TDD obrigatório (Constitution II): testes de handler, de integração da API e dos componentes escritos antes da implementação

## Data Model Changes

### Book (entidade)
```
+ string? Subtitle   ← máx. 200
+ int? Volume        ← > 0
```

### BookDto / CreateBookDto / UpdateBookDto
```
+ string? Subtitle
+ int? Volume
```

## Ambiguities & Decisions

1. **Unicidade título + volume** → Não é exigida. Hoje nada impede dois livros de mesmo título, e o usuário pode ter duas edições do mesmo volume.
2. **Como limpar o volume na edição** → `null` já significa "não alterar" em `UpdateBookDto`; por isso `0` significa "remover". O mesmo vale para o subtítulo com `""`.
3. **HQs** → Fora do escopo. HQs já têm número próprio (`Number`).
