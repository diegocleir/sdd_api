# Implementation Plan: Listar palestras

**Branch**: `003-list-talks` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/003-list-talks/spec.md`

## Summary

Expor `GET /api/talks`, que devolve todas as palestras (qualquer evento e status) com o nome do evento, da mais recente para a mais antiga (Id decrescente). Abordagem: um novo grupo de endpoints `/api/talks` com uma consulta direta ao `AppDbContext` (somente leitura, projeção para um record de resposta), seguindo o padrão já usado em `EventEndPoints.cs`.

## Technical Context

**Language/Version**: C# / .NET 10 (conforme feature 001)

**Primary Dependencies**: ASP.NET Core Minimal APIs, EF Core + Npgsql (já existentes; nada novo)

**Storage**: PostgreSQL (serviço `db`), tabelas `talks` e `events` existentes; sem migration

**Testing**: Sem testes automatizados (decisão do plano); validação manual pelo [quickstart.md](quickstart.md)

**Target Platform**: Contêiner Linux via `../docker-compose.yml` (serviço `api`)

**Project Type**: web-service

**Performance Goals**: Resposta imediata para dezenas de palestras

**Constraints**: Contrato `docs/contrato-api.md` é a fonte da verdade; sem paginação/filtros

**Scale/Scope**: Dezenas de palestras; um endpoint, um record, um arquivo de endpoints

## Constitution Check

*GATE: avaliado antes da pesquisa e reavaliado após o design.*

| Princípio | Avaliação |
|---|---|
| I. Simplicidade | OK. `DbContext` direto no endpoint, sem repositório/serviço/AutoMapper; nenhuma dependência nova. |
| II. Contrato primeiro | OK. Rota, campos, enum como texto e status 200 conforme `GET /api/talks` e modelo Talk. Nada fora do contrato. |
| III. ProblemDetails | OK/N.A. O endpoint não tem erro de negócio; falhas inesperadas usam o `AddProblemDetails` já configurado. |
| IV. Contêiner | OK. Sem mudança em Dockerfile/Compose. |
| V. Configuração | OK. Sem nova configuração. |
| VI. Banco no startup | OK. Sem alteração de schema. |
| VII. Sem autenticação | OK. Rota pública. |

Resultado: sem violações; Complexity Tracking não necessário. Reavaliado após o design: mantém-se.

## Project Structure

### Documentation (this feature)

```text
specs/003-list-talks/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── get-talks.md
└── tasks.md             # /speckit-tasks (não criado aqui)
```

### Source Code (repository root)

```text
MiniCfp.Api/
├── Contracts/
│   ├── EventResponse.cs        # existente
│   └── TalkResponse.cs         # NOVO: record TalkResponse
├── Endpoints/
│   ├── EventEndPoints.cs       # existente
│   └── TalkEndpoints.cs        # NOVO: MapTalkEndpoints, MapGroup("/api/talks")
└── Program.cs                  # ALTERADO: app.MapTalkEndpoints()
```

**Structure Decision**: Projeto único já existente (`MiniCfp.Api`), replicando a organização de `Contracts/` e `Endpoints/` da feature 002.

## Decisões técnicas (informadas pelo usuário)

- `Contracts/TalkResponse.cs`: `record TalkResponse(int Id, string Title, string SpeakerName, TalkStatus Status, int EventId, string EventName)`. (O pedido citava `Contrasts/`; usa-se a pasta existente `Contracts/`.)
- `Endpoints/TalkEndpoints.cs`: método de extensão `MapTalkEndpoints` com `MapGroup("/api/talks")` e `MapGet("/")`.
- Consulta: `AsNoTracking`, `OrderByDescending(t => t.Id)`, projeção `new TalkResponse(..., t.Event.Name)` (o EF gera o join; sem `Include`).
- `Program.cs`: chamar `app.MapTalkEndpoints()` após `app.MapEventEndpoints()`.
- O enum sai como texto pelo `JsonStringEnumConverter` já registrado.
- Sem testes automatizados.
