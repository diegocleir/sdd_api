---

description: "Task list for Aprovar ou rejeitar palestra"
---

# Tasks: Aprovar ou rejeitar palestra

**Input**: Design documents from `/specs/005-review-talk/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/patch-talk-status.md, quickstart.md

**Tests**: Sem testes automatizados (decisão explícita no plano). Validação manual via [quickstart.md](quickstart.md).

**Organization**: Duas user stories (US1 avaliar palestra pendente, US2 recusar decisões inválidas), ambas no mesmo endpoint. Caminhos relativos à raiz do repositório (`api/`). Sem migration: `Talk` já existe.

## Format: `[ID] [P?] [Story] Description`

## Phase 1: Setup

Nenhuma tarefa: projeto, `AppDbContext`, `TalkStatus`, `TalkEndpoints.cs` e o `JsonStringEnumConverter` já existem.

## Phase 2: Foundational

- [X] T001 Criar `MiniCfp.Api/Contracts/UpdateTalkStatusRequest.cs` com `public record UpdateTalkStatusRequest(TalkStatus Status);` no namespace `MiniCfp.Api.Contracts` (usar `MiniCfp.Api.Models` para `TalkStatus`), seguindo o estilo de `CreateTalkRequest.cs`.

**Checkpoint**: record de entrada disponível.

## Phase 3: User Story 1 - Avaliar uma palestra pendente (Priority: P1) 🎯 MVP

**Goal**: `PATCH /api/talks/{id}/status` com `Approved` ou `Rejected` sobre palestra `Pending` atualiza o status e responde `204`.

**Independent Test**: Quickstart seção 1.

- [X] T002 [US1] Em `MiniCfp.Api/Endpoints/TalkEndpoints.cs`, dentro de `MapTalkEndpoints`, adicionar `group.MapPatch("/{id:int}/status", async Task<Results<NoContent, NotFound, ValidationProblem>> (int id, UpdateTalkStatusRequest request, AppDbContext db) => ...)`. Buscar a palestra com `db.Talks.FirstOrDefaultAsync(t => t.Id == id)` (rastreada); atribuir `talk.Status = request.Status`, `await db.SaveChangesAsync()` e retornar `TypedResults.NoContent()`. Só o status é alterado ([data-model.md](data-model.md), `Talk.Status`).

**Checkpoint**: aprovar/rejeitar funciona; a lista de palestras mostra o novo status.

## Phase 4: User Story 2 - Impedir decisões inválidas (Priority: P1)

**Goal**: 404 para palestra inexistente; 400 para status `Pending` ou palestra que não está `Pending`; nada é alterado.

**Independent Test**: Quickstart seções 2, 3 e 4.

- [X] T003 [US2] No mesmo handler em `MiniCfp.Api/Endpoints/TalkEndpoints.cs`, antes de atribuir o status: se a palestra for `null`, retornar `TypedResults.NotFound()`; depois, se `request.Status == TalkStatus.Pending` ou `talk.Status != TalkStatus.Pending`, retornar `TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["status"] = [...] })` com mensagens em português (uma para status inválido, outra para palestra já avaliada). Transições conforme [data-model.md](data-model.md) (`Talk.Status`). Ordem: 404 antes de 400.

**Checkpoint**: todas as respostas 204/400/404 do contrato.

## Phase 5: Polish

- [X] T004 Subir `docker compose up --build db api` (pasta pai de `api/`) e executar [quickstart.md](quickstart.md) do início ao fim; anotar desvios (corpo `{"status":"Foo"}`, 404 sem corpo) e restaurar os dados ao final.

## Dependencies & Execution Order

- T001 → T002 → T003 → T004 (T002 e T003 editam o mesmo handler, sem paralelismo).
- US2 estende o handler da US1; MVP = T001–T002 (sem as recusas, não atende o contrato; entregar T003 em seguida).

## Parallel Opportunities

Nenhuma: poucas tarefas, mesmo arquivo.

## Implementation Strategy

Criar o record, implementar o caminho feliz, adicionar as recusas e validar pelo quickstart. Sem dependências novas (Princípio I).
