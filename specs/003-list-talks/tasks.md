---

description: "Task list for Listar palestras"
---

# Tasks: Listar palestras

**Input**: Design documents from `/specs/003-list-talks/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/get-talks.md, quickstart.md

**Tests**: Sem testes automatizados (decisão explícita no plano). Validação manual via [quickstart.md](quickstart.md).

**Organization**: Há uma única user story (US1, P1). Os caminhos são relativos à raiz do repositório (`api/`).

## Format: `[ID] [P?] [Story] Description`

## Phase 1: Setup

Nenhuma tarefa: o projeto, o `AppDbContext`, as entidades `Talk` e `Event` e o schema já existem (feature 001). Sem migration.

## Phase 2: Foundational

Nenhuma tarefa bloqueante além do que já existe.

## Phase 3: User Story 1 - Ver todas as palestras enviadas (Priority: P1) 🎯 MVP

**Goal**: `GET /api/talks` retorna todas as palestras, de qualquer evento e status, como `{ id, title, speakerName, status, eventId, eventName }`, por `id` decrescente.

**Independent Test**: Executar os cenários 1 a 3 de [quickstart.md](quickstart.md).

- [X] T001 [P] [US1] Criar o record `TalkResponse(int Id, string Title, string SpeakerName, TalkStatus Status, int EventId, string EventName)` em `MiniCfp.Api/Contracts/TalkResponse.cs`, namespace `MiniCfp.Api.Contracts` (usar `TalkStatus` de `MiniCfp.Api.Models`; campos conforme [data-model.md](specs/003-list-talks/data-model.md) `TalkResponse`), seguindo `MiniCfp.Api/Contracts/EventResponse.cs`.
- [X] T002 [US1] Criar `MiniCfp.Api/Endpoints/TalkEndpoints.cs` com a classe estática `TalkEndpoints` e o método de extensão `MapTalkEndpoints(this IEndpointRouteBuilder app)`, usando `app.MapGroup("/api/talks")` e `MapGet("/")` com `AppDbContext db`. Consulta: `db.Talks.AsNoTracking().OrderByDescending(t => t.Id).Select(t => new TalkResponse(t.Id, t.Title, t.SpeakerName, t.Status, t.EventId, t.Event.Name)).ToListAsync()`, retornando `Results.Ok(...)`. Sem filtro por status nem por `IsActive`, sem `Include`. Seguir o padrão de `MiniCfp.Api/Endpoints/EventEndPoints.cs`. Depende de T001.
- [X] T003 [US1] Em `MiniCfp.Api/Program.cs`, chamar `app.MapTalkEndpoints()` logo após `app.MapEventEndpoints()`. Depende de T002.
- [X] T004 [US1] Compilar com `dotnet build MiniCfp.Api` e corrigir erros/avisos. Depende de T003.

**Checkpoint**: US1 completa e testável de forma independente.

## Phase 4: Polish

- [X] T005 Subir com `docker compose up --build db api` (na pasta pai de `api/`) e executar os cenários 1 a 3 de [quickstart.md](quickstart.md), confirmando: lista vazia `[]`, ordem por `id` decrescente, `status` como texto, `eventName` correto e palestra de evento desativado ainda listada. Depois, restaurar os dados conforme o quickstart.
- [X] T006 Conferir a resposta contra [contracts/get-talks.md](specs/003-list-talks/contracts/get-talks.md) e `docs/contrato-api.md` (seção `GET /api/talks`): rota, campos em camelCase e status 200.

## Dependencies & Execution Order

- T001 → T002 → T003 → T004 → T005 → T006 (sequência única; T001 é o único [P], sem outra tarefa paralela, pois T002 e T003 dependem do anterior).

## Implementation Strategy

MVP = User Story 1 inteira (única história). Entrega em uma única passada: record, endpoint, registro, build e validação manual.
