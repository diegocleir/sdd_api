---

description: "Task list for Listar eventos ativos"
---

# Tasks: Listar eventos ativos

**Input**: Design documents from `/specs/002-list-active-events/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/get-events.md, quickstart.md

**Tests**: Sem testes automatizados (decisão explícita no plano). Validação manual via [quickstart.md](quickstart.md).

**Organization**: Há uma única user story (US1, P1). Os caminhos são relativos à raiz do repositório (`api/`).

## Format: `[ID] [P?] [Story] Description`

## Phase 1: Setup

Nenhuma tarefa: o projeto, o `AppDbContext`, a entidade `Event` e o schema já existem (feature 001).

## Phase 2: Foundational

Nenhuma tarefa bloqueante além do que já existe.

## Phase 3: User Story 1 - Consultar eventos disponíveis para envio (Priority: P1) 🎯 MVP

**Goal**: `GET /api/events` retorna os eventos ativos, por data crescente, como `{ id, name, eventDate }`.

**Independent Test**: Executar os cenários 1 a 4 de [quickstart.md](quickstart.md).

### Implementation for User Story 1

- [X] T001 [P] [US1] Criar o record `EventResponse(int Id, string Name, DateOnly EventDate)` em `MiniCfp.Api/Contracts/EventResponse.cs`, namespace `MiniCfp.Api.Contracts`; propriedades conforme `data-model.md` (DTO `EventResponse`), sem `IsActive` nem `Talks`
- [X] T002 [US1] Criar `MiniCfp.Api/Endpoints/EventEndPoints.cs` com a classe estática `EventEndPoints` e o método de extensão `MapEventEndpoints(this IEndpointRouteBuilder app)`, usando `app.MapGroup("/api/events")` e `MapGet("/")` que recebe `AppDbContext` por injeção. Consulta: `db.Events.AsNoTracking().Where(e => e.IsActive).OrderBy(e => e.EventDate).ThenBy(e => e.Id).Select(e => new EventResponse(e.Id, e.Name, e.EventDate)).ToListAsync()`, retornando `Results.Ok(...)`. Campos usados conforme `data-model.md` (`Event.IsActive`, `Event.EventDate`, `Event.Id`, `Event.Name`). Depende de T001
- [X] T003 [US1] Em `MiniCfp.Api/Program.cs`, adicionar `using MiniCfp.Api.Endpoints;` e chamar `app.MapEventEndpoints();` depois de `app.UseCors("Web");` e antes de `app.Run();`. Depende de T002
- [X] T004 [US1] Compilar com `dotnet build MiniCfp.Api/MiniCfp.Api.csproj` e corrigir erros. Depende de T003

**Checkpoint**: a API compila e expõe `GET /api/events`.

## Phase 4: Polish & Validação

- [X] T005 Subir com `docker compose up --build db api` (na pasta pai de `api/`) e executar os cenários 1 a 4 de [quickstart.md](quickstart.md), conferindo o formato contra [contracts/get-events.md](contracts/get-events.md); restaurar os dados ao final. Depende de T004
- [ ] T006 [P] Corrigir o exemplo de `GET /api/events` em `docs/contrato-api.md`, adicionando a chave `"eventDate"` ao valor `"2026-11-14"` (emenda do contrato, a confirmar com o usuário)

## Dependencies & Execution Order

- T001 → T002 → T003 → T004 → T005 (sequencial: cada passo usa o anterior).
- T006 é independente e pode ser feita a qualquer momento.

## Parallel Example

T001 e T006 podem rodar em paralelo (arquivos diferentes, sem dependência).

## Implementation Strategy

MVP = User Story 1 inteira (T001–T005). Entrega única, sem incrementos adicionais.
