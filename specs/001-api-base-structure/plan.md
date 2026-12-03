# Implementation Plan: Estrutura base da API do Mini-CFP

**Branch**: `001-api-base-structure` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-api-base-structure/spec.md`

## Summary

Criar o projeto base da API (sem endpoints de negócio): modelo de dados de eventos e palestras, schema criado/atualizado por migrations aplicadas no startup, três eventos iniciais semeados por migration, CORS para `http://localhost:5200`, e empacotamento em contêiner executável via `../docker-compose.yml` (serviço `api`) sem alterá-lo. Abordagem: Minimal API em .NET 10 com EF Core + Npgsql, acesso direto ao `DbContext` (Princípio I).

## Technical Context

**Language/Version**: C# / .NET 10 (SDK 10.0.400 disponível localmente)

**Primary Dependencies**: ASP.NET Core Minimal API; `Npgsql.EntityFrameworkCore.PostgreSQL`; `Microsoft.EntityFrameworkCore.Design` (pacotes EF na linha 10.x)

**Storage**: PostgreSQL 17 (serviço `db` do Compose)

**Testing**: Sem testes automatizados (decisão explícita). Validação manual via [quickstart.md](quickstart.md)

**Target Platform**: Contêiner Linux (`mcr.microsoft.com/dotnet/aspnet:10.0`), porta interna 8080

**Project Type**: web-service (API)

**Performance Goals**: N/A (feature de fundação); apenas SC-001 (subida em até 2 min) e SC-005 (tolerar banco até 30 s)

**Constraints**: Não alterar `../docker-compose.yml`; connection string só via `ConnectionStrings:Default`; sem autenticação; sem endpoints de negócio

**Scale/Scope**: 2 entidades, 1 migration, 3 registros semeados

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Princípio | Status | Nota |
|---|---|---|
| I. Simplicidade | ✅ | Sem repositórios/MediatR/AutoMapper; `DbContext` direto |
| II. Contrato primeiro | ✅ | Nomes, enums e limites seguem `docs/contrato-api.md`; nenhuma rota criada |
| III. ProblemDetails | ✅ | `AddProblemDetails()` registrado; sem rotas de erro ainda (ver research R6) |
| IV. Roda em container | ✅ | `api/Dockerfile`; Compose inalterado |
| V. Config por ambiente | ✅ | `ConnectionStrings:Default`; appsettings só para uso local |
| VI. Banco na inicialização | ✅ | `Migrate()` no startup + retentativa (research R4) |
| VII. Sem autenticação | ✅ | Nenhuma |

Pós-design: sem violações. Complexity Tracking vazio.

## Project Structure

### Documentation (this feature)

```text
specs/001-api-base-structure/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── tasks.md             # /speckit-tasks (não criado aqui)
```

`contracts/` não é gerado: a feature não expõe endpoints (FR-011); os contratos HTTP ficam em `docs/contrato-api.md` e serão usados nas próximas features.

### Source Code (repository root = `api/`)

```text
api/
├── Dockerfile
├── .dockerignore
├── MiniCfp.Api/
│   ├── MiniCfp.Api.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Models/
│   │   ├── Event.cs
│   │   ├── Talk.cs
│   │   └── TalkStatus.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   └── Migrations/        # InitialCreate (gerada via dotnet ef)
└── docs/ specs/ .specify/ .claude/
```

**Structure Decision**: Projeto único `MiniCfp.Api` em subpasta de `api/`, criado com `dotnet new web`. O `Dockerfile` fica em `api/` com contexto de build em `api/`, publicando `MiniCfp.Api/MiniCfp.Api.csproj`.

## Decisões de design

- **Modelos**: `Event`, `Talk`, enum `TalkStatus` conforme [data-model.md](data-model.md).
- **AppDbContext**: configuração fluente; tabelas `events`/`talks`, colunas snake_case; `name` varchar(120), `title` varchar(160), `speaker_name` varchar(120); `status` varchar(20) via `HasConversion<string>()` com default `Pending`; FK `talks.event_id → events.id`.
- **Seed**: `HasData` com Ids 1–3 (".NET Community Day" 2026-11-14, "Azure Meetup São Paulo" 2026-11-28, "Blazor Conf Brasil" 2026-12-12), `IsActive = true`.
- **Startup (`Program.cs`)**: registrar `AddDbContext` (Npgsql, `EnableRetryOnFailure`), `AddCors` (policy liberando `http://localhost:5200`, qualquer header/método), `AddProblemDetails()`, `JsonStringEnumConverter` nas opções JSON HTTP; `UseCors`; `Migrate()` dentro de scope antes de `app.Run()`.
- **Configuração**: `appsettings.json` com `ConnectionStrings:Default` apontando para `localhost` (somente fora do contêiner); no contêiner, sobrescrita por `ConnectionStrings__Default`.
- **Docker**: Dockerfile multi-stage (`sdk:10.0` restore+publish Release → `aspnet:10.0`, porta 8080, `ENTRYPOINT ["dotnet","MiniCfp.Api.dll"]`); `.dockerignore` com `bin`, `obj`, `.specify`, `.claude`, `specs`, `docs`.

## Complexity Tracking

Sem violações.
