# Feature Specification: Miniatura de capa nas listas de Livros e HQs

**Feature Branch**: `feature/yg-cover-thumbnails`

**Created**: 2026-12-13

**Status**: Implemented

## User Stories

### User Story 1 — Ver a capa na lista
Como usuário, quero ver uma miniatura da capa à esquerda do título nas listas de Livros e de HQs, para reconhecer cada item mais rápido.

### User Story 2 — Item sem capa
Como usuário, quero que livros e HQs sem capa (ou com capa que não carrega) mostrem uma imagem padrão, para a lista ficar alinhada.

## Requirements

### Functional Requirements

- **FR-001**: A lista de Livros mostra, na coluna "Título", uma miniatura da capa (`coverUrl`) à esquerda do título
- **FR-002**: A lista de HQs mostra, na coluna "Nome", uma miniatura da capa à esquerda do nome. HQ de encadernado usa a capa que a API já devolve (a do livro quando a HQ não tem capa própria)
- **FR-003**: Item sem `coverUrl` (nulo ou em branco) mostra a imagem padrão `cover-placeholder.svg`
- **FR-004**: Se a imagem da capa falhar ao carregar (link quebrado, site fora do ar), a miniatura troca para a imagem padrão
- **FR-005**: A miniatura tem texto alternativo "Capa de <título/nome>" e carrega sob demanda (`loading="lazy"`), para a lista de 50 itens não baixar todas as imagens de uma vez

### Non-Functional Requirements

- **NFR-001**: Só frontend: a API já devolve `coverUrl` em `BookDto` e `ComicDto`; nenhuma mudança de backend ou de banco
- **NFR-002**: Miniatura com tamanho fixo (40×60 px, proporção de capa, `object-fit: cover`), para as linhas da tabela ficarem com a mesma altura
- **NFR-003**: TDD (Constitution II): testes do componente de miniatura e das duas listas escritos antes da implementação

## Design

Componente standalone compartilhado `CoverThumbComponent` (`app-cover-thumb`), com entradas `url` e `alt`, usado nas duas listas. A imagem padrão fica em `frontend/public/cover-placeholder.svg`.

## Ambiguities & Decisions

1. **"Tela inicial de Livros e HQs"** → As listas `/books` e `/comics`. A tela de detalhe do livro já mostra a capa grande e não muda.
2. **Clique na miniatura** → Sem ação própria nesta feature; os botões Detalhes/Editar continuam sendo o caminho.
