---

description: "Task list for Estrutura base da API do Mini-CFP"
---

# Tasks: Estrutura base da API do Mini-CFP

**Input**: Design documents from `/specs/001-api-base-structure/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, quickstart.md (sem `contracts/`: a feature não expõe endpoints)

**Tests**: Sem testes automatizados (decisão explícita do plano). A validação é manual, via [quickstart.md](quickstart.md).

**Organization**: Tarefas agrupadas por user story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Pode rodar em paralelo (arquivos diferentes, sem dependência)
- **[Story]**: US1–US4, conforme [spec.md](spec.md)

## Path Conventions

Raiz do repositório = `api/`. Projeto em `api/MiniCfp.Api/`. Caminhos abaixo são relativos a `api/`. O `../docker-compose.yml` **não** pode ser alterado.

---

## Phase 1: Setup

- [X] T001 Criar o projeto com `dotnet new web -n MiniCfp.Api -o MiniCfp.Api -f net10.0` em `api/MiniCfp.Api/`
- [X] T002 Adicionar os pacotes `Npgsql.EntityFrameworkCore.PostgreSQL` e `Microsoft.EntityFrameworkCore.Design` (linha 10.x) em `MiniCfp.Api/MiniCfp.Api.csproj`
- [X] T003 [P] Criar o tool manifest local com `dotnet-ef` 10.x em `dotnet-tools.json` (evita o `dotnet-ef` global 11.0.0; ver research R3)
- [X] T004 [P] Definir `ConnectionStrings:Default` (`Host=localhost;Port=5432;Database=minicfp;Username=postgres;Password=postgres`) em `MiniCfp.Api/appsettings.json`
- [X] T005 [P] Verificar que `.gitignore` na raiz ignora `bin/` e `obj/`; ajustar se necessário em `.gitignore`

---

## Phase 2: Foundational (bloqueia todas as histórias)

- [X] T006 [P] Criar o enum `TalkStatus` (`Pending`, `Approved`, `Rejected`) em `MiniCfp.Api/Models/TalkStatus.cs` conforme [data-model.md](data-model.md) (TalkStatus)
- [X] T007 [P] Criar a classe `Event` em `MiniCfp.Api/Models/Event.cs` conforme [data-model.md](data-model.md) (`Event.Id`, `Event.Name`, `Event.EventDate` como `DateOnly`, `Event.IsActive`, `Event.Talks`)
- [X] T008 [P] Criar a classe `Talk` em `MiniCfp.Api/Models/Talk.cs` conforme [data-model.md](data-model.md) (`Talk.Id`, `Talk.Title`, `Talk.SpeakerName`, `Talk.Status`, `Talk.EventId`, `Talk.Event`)
- [X] T009 Criar `AppDbContext` com `DbSet<Event>`/`DbSet<Talk>` e configuração fluente em `MiniCfp.Api/Data/AppDbContext.cs`: tabelas `events`/`talks`, colunas snake_case, `Event.Name`, `Event.EventDate`, `Event.IsActive`, `Talk.Title`, `Talk.SpeakerName`, `Talk.Status` (texto via `HasConversion<string>()`, default `Pending`) e `Talk.EventId` (FK, exclusão restrita), todos conforme [data-model.md](data-model.md)
- [X] T010 Reescrever `MiniCfp.Api/Program.cs`: remover o endpoint "Hello World" do template (FR-011), registrar `AddDbContext<AppDbContext>` com Npgsql lendo `ConnectionStrings:Default`, `AddProblemDetails()` e `JsonStringEnumConverter` nas opções JSON HTTP; sem nenhuma rota

**Checkpoint**: `dotnet build MiniCfp.Api` compila sem erros.

---

## Phase 3: User Story 1 - Subir a plataforma com um único comando (P1) 🎯 MVP

**Goal**: `docker compose up` sobe `db` e `api` sem passos manuais, tolerando o banco ainda subindo.

**Independent Test**: Quickstart passos 1 e 6.

- [X] T011 [P] [US1] Criar `Dockerfile` multi-stage em `Dockerfile` (contexto `api/`): `mcr.microsoft.com/dotnet/sdk:10.0` com restore e `publish` de `MiniCfp.Api/MiniCfp.Api.csproj` em Release; estágio final `mcr.microsoft.com/dotnet/aspnet:10.0` (porta 8080 padrão), `ENTRYPOINT ["dotnet", "MiniCfp.Api.dll"]`
- [X] T012 [P] [US1] Criar `.dockerignore` em `.dockerignore` ignorando `bin`, `obj`, `.specify`, `.claude`, `specs` e `docs` (incluir também `**/bin` e `**/obj`)
- [X] T013 [US1] Habilitar `EnableRetryOnFailure` na configuração do Npgsql em `MiniCfp.Api/Program.cs` (FR-008, research R4)
- [X] T014 [US1] Validar: da pasta pai, `docker compose up --build db api`; confirmar `db` saudável, `api` em execução na 8080 (publicada em 5080) sem erros nos logs, e `git diff ../docker-compose.yml` vazio (quickstart passos 1 e 6)

**Checkpoint**: Plataforma sobe com um comando (MVP).

---

## Phase 4: User Story 2 - Estrutura de dados criada e atualizada automaticamente (P1)

**Goal**: Schema criado/atualizado no startup por migrations.

**Independent Test**: Quickstart passos 2 e 4.

- [X] T015 [US2] Gerar a migration inicial: `dotnet ef migrations add InitialCreate -p MiniCfp.Api -o Migrations`, gerando `MiniCfp.Api/Migrations/`; conferir tipos/limites no arquivo gerado contra [data-model.md](data-model.md)
- [X] T016 [US2] Em `MiniCfp.Api/Program.cs`, aplicar `db.Database.Migrate()` dentro de um `CreateScope()` antes de `app.Run()`
- [X] T017 [US2] Validar quickstart passos 2 e 4: tabelas/colunas corretas, status padrão `Pending`, FK rejeita `event_id` inexistente (inserir com `event_id` 999 deve falhar)

**Checkpoint**: Banco vazio → schema criado automaticamente; reiniciar não quebra.

---

## Phase 5: User Story 3 - Eventos iniciais disponíveis (P2)

**Goal**: Três eventos ativos semeados; reinícios não duplicam nem reativam.

**Independent Test**: Quickstart passo 3.

- [X] T018 [US3] Adicionar `HasData` em `MiniCfp.Api/Data/AppDbContext.cs` com Ids 1–3, `Event.IsActive = true`: ".NET Community Day" 2026-11-14, "Azure Meetup São Paulo" 2026-11-28, "Blazor Conf Brasil" 2026-12-12 (valores em [data-model.md](data-model.md), seção Event/Seed)
- [X] T019 [US3] Recriar a migration para incluir o seed: `dotnet ef migrations remove -p MiniCfp.Api` e `dotnet ef migrations add InitialCreate -p MiniCfp.Api -o Migrations` em `MiniCfp.Api/Migrations/`; descartar o banco local já migrado (`docker compose down -v` na pasta pai) antes de revalidar
- [X] T020 [US3] Validar quickstart passo 3: 3 eventos ativos após a primeira subida; 5 reinícios seguidos mantêm exatamente 3; desativar um evento (`update events set is_active=false where id=1`) e reiniciar mantém-no desativado

**Checkpoint**: Eventos iniciais presentes e idempotentes.

---

## Phase 6: User Story 4 - Front-end web consegue chamar a API (P2)

**Goal**: CORS autoriza só `http://localhost:5200`.

**Independent Test**: Quickstart passo 5.

- [X] T021 [US4] Em `MiniCfp.Api/Program.cs`, registrar `AddCors` com policy nomeada (`WithOrigins("http://localhost:5200")`, `AllowAnyHeader()`, `AllowAnyMethod()`) e chamar `app.UseCors(...)` antes do mapeamento de rotas
- [X] T022 [US4] Validar quickstart passo 5 (rebuild: `docker compose up --build api`): origem 5200 recebe `Access-Control-Allow-Origin`; outra origem não

---

## Phase 7: Polish & Cross-Cutting

- [X] T023 Rodar o quickstart completo ([quickstart.md](quickstart.md)) do zero (`docker compose down -v` + `docker compose up --build db api`) e confirmar SC-001 a SC-005
- [X] T024 Confirmar que não existe nenhuma rota de negócio em `MiniCfp.Api/Program.cs` (FR-011) e que nenhuma connection string/credencial está fixa fora de `appsettings.json` (Princípio V)

---

## Dependencies & Execution Order

- **Setup (T001–T005)**: T001 → T002; T003, T004, T005 após T001 e em paralelo entre si.
- **Foundational (T006–T010)**: após Setup. T006/T007/T008 em paralelo → T009 → T010.
- **US1 (T011–T014)**: após Foundational. T011 ∥ T012 → T013 → T014.
- **US2 (T015–T017)**: após Foundational (pode rodar após US1 para validar no contêiner). T015 → T016 → T017.
- **US3 (T018–T020)**: depende de US2 (migration existente a ser recriada).
- **US4 (T021–T022)**: depende apenas de Foundational; edita `Program.cs`, então serializar com T013/T016 (mesmo arquivo).
- **Polish (T023–T024)**: após todas as histórias.

## Parallel Example

```text
Setup:        T003 ∥ T004 ∥ T005
Foundational: T006 ∥ T007 ∥ T008
US1:          T011 ∥ T012
```

## Implementation Strategy

- **MVP**: Setup + Foundational + US1 (API e banco sobem com um comando).
- **Incremental**: US2 (schema) → US3 (seed) → US4 (CORS), validando o quickstart a cada checkpoint.
- Commit após cada tarefa ou grupo lógico.

## Notes

- Seed via `HasData` ocorre uma vez, na aplicação da migration; um evento apagado depois não é recriado (research R1).
- Execução: o seed (T018) foi aplicado antes de gerar a migration, então T015 e T019 viraram uma única geração de `InitialCreate` já com o seed (sem remove/re-add). O tool manifest ficou em `api/dotnet-tools.json` (padrão do `dotnet new tool-manifest` neste SDK).
- Tarefas que editam `Program.cs` (T010, T013, T016, T021) e `AppDbContext.cs` (T009, T018) são sequenciais.
