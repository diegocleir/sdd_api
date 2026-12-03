---

description: "Task list for Enviar palestra"
---

# Tasks: Enviar palestra

**Input**: Design documents from `/specs/004-submit-talk/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/post-talks.md, quickstart.md

**Tests**: Sem testes automatizados (decisão explícita no plano). Validação manual via [quickstart.md](quickstart.md).

**Organization**: Duas user stories (US1 envio válido, US2 erros por campo), ambas no mesmo endpoint. Caminhos relativos à raiz do repositório (`api/`). Sem migration: `Talk` e `Event` já existem.

## Format: `[ID] [P?] [Story] Description`

## Phase 1: Setup

Nenhuma tarefa: projeto, `AppDbContext`, entidades e `TalkEndpoints.cs` (com o `GET`) já existem.

## Phase 2: Foundational

- [X] T001 Em `MiniCfp.Api/Program.cs`, registrar a validação nativa do .NET 10 com `builder.Services.AddValidation()` (junto dos demais `builder.Services...`, antes de `builder.Build()`). Sem FluentValidation.

**Checkpoint**: validação nativa habilitada.

## Phase 3: User Story 1 - Enviar uma palestra válida (Priority: P1) 🎯 MVP

**Goal**: `POST /api/talks` com título, nome e evento ativo cria a palestra como `Pending` e responde `201` com `TalkResponse` e `Location`.

**Independent Test**: Cenários 1 e 3 (limites aceitos) de [quickstart.md](quickstart.md).

- [X] T002 [P] [US1] Criar `MiniCfp.Api/Contracts/CreateTalkRequest.cs`, namespace `MiniCfp.Api.Contracts`: `public record CreateTalkRequest(string Title, string SpeakerName, int EventId);` (sem atributos ainda; ver T005). Seguir o estilo de `MiniCfp.Api/Contracts/TalkResponse.cs`. Campos conforme [data-model.md](data-model.md) `CreateTalkRequest`.
- [X] T003 [US1] Em `MiniCfp.Api/Endpoints/TalkEndpoints.cs`, adicionar ao grupo existente `group.MapPost("/", async (CreateTalkRequest request, AppDbContext db) => ...)`. Buscar o evento com `db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == request.EventId && e.IsActive)`; criar `new Talk { Title = request.Title, SpeakerName = request.SpeakerName, EventId = request.EventId, Status = TalkStatus.Pending }` (status conforme [data-model.md](data-model.md) `Talk.Status`), `db.Talks.Add` + `SaveChangesAsync`, e retornar `TypedResults.Created($"/api/talks/{talk.Id}", new TalkResponse(talk.Id, talk.Title, talk.SpeakerName, talk.Status, talk.EventId, evento.Name))`. Adicionar os `using` necessários (`MiniCfp.Api.Models`). Depende de T002. (O caso de evento inexistente/inativo é tratado em T006.)
- [X] T004 [US1] Compilar com `dotnet build MiniCfp.Api` e corrigir erros/avisos. Depende de T003.

**Checkpoint**: envio válido funciona e a palestra aparece em `GET /api/talks`.

## Phase 4: User Story 2 - Receber explicação clara de cada problema (Priority: P1)

**Goal**: Qualquer regra violada resulta em `400` com `ValidationProblem` nas chaves `title`, `speakerName` e `eventId`, em português, sem gravar nada.

**Independent Test**: Cenários 2, 3 (161/121), 4, 5 e 6 de [quickstart.md](quickstart.md).

- [X] T005 [US2] Em `MiniCfp.Api/Contracts/CreateTalkRequest.cs`, adicionar Data Annotations com `ErrorMessage` em português: `[Required, MaxLength(160)]` em `Title` ([data-model.md](data-model.md) `Talk.Title`), `[Required, MaxLength(120)]` em `SpeakerName` ([data-model.md](data-model.md) `Talk.SpeakerName`) e `[Range(1, int.MaxValue)]` em `EventId` ([data-model.md](data-model.md) `Talk.EventId`). Se a validação não disparar em record posicional, usar `[property: ...]` (ver [research.md](research.md) R1). Depende de T001 e T002.
- [X] T006 [US2] Em `MiniCfp.Api/Endpoints/TalkEndpoints.cs`, no `MapPost`, antes de gravar: se o evento (consulta de T003) for `null` (inexistente ou inativo), retornar `TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["eventId"] = ["<mensagem em português>"] })` sem gravar nada. Ajustar o tipo de retorno do lambda para `Results<Created<TalkResponse>, ValidationProblem>` se necessário. Depende de T003.
- [X] T007 [US2] Compilar com `dotnet build MiniCfp.Api` e corrigir erros/avisos. Depende de T005 e T006.

**Checkpoint**: US1 e US2 completas.

## Phase 5: Polish

- [X] T008 Subir com `docker compose up --build db api` (na pasta pai de `api/`) e executar todos os cenários de [quickstart.md](quickstart.md). Confirmar em especial: chaves de erro em camelCase (R2), atributos disparando no record (R1), `Location` correto, status `Pending`, nada gravado nos erros. Restaurar os dados ao final conforme o quickstart.
- [X] T009 Conferir as respostas contra [contracts/post-talks.md](contracts/post-talks.md) e `docs/contrato-api.md` (seção `POST /api/talks`): rota, 201 + `Location`, 400 com ProblemDetails e chaves `title`, `speakerName`, `eventId`.

## Dependencies & Execution Order

- T001 (foundational) → bloqueia T005.
- US1: T002 [P] → T003 → T004.
- US2: T005 (após T001, T002) e T006 (após T003) → T007.
- Polish: T008 → T009, após T007.
- Paralelismo: T001 e T002 tocam arquivos diferentes e podem andar juntos; T005 e T006 também (arquivos diferentes), depois de suas dependências.
- Limitação conhecida (plan.md, Pontos de atenção): erros de formato e erro de evento não vêm combinados na mesma resposta.

## Implementation Strategy

MVP = US1 (T001–T004): envio válido funcionando. Em seguida US2 (T005–T007) adiciona as validações e mensagens. Fechar com a validação manual (T008–T009).
