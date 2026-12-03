# Implementation Plan: Listar eventos ativos

**Branch**: `002-list-active-events` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/002-list-active-events/spec.md`

## Summary

Expor `GET /api/events` (contrato em `docs/contrato-api.md`) retornando somente eventos ativos, ordenados por data crescente (desempate por `Id`), no formato `{ id, name, eventDate }`. Abordagem: um grupo de endpoints (`MapGroup("/api/events")`) que consulta o `AppDbContext` diretamente, sem tracking, e projeta direto para um record `EventResponse`.

## Technical Context

**Language/Version**: C# / .NET 10

**Primary Dependencies**: ASP.NET Core Minimal API; EF Core + Npgsql (já existentes da feature 001). Nenhuma dependência nova.

**Storage**: PostgreSQL (tabela `events`, existente). Sem migration nova.

**Testing**: Sem testes automatizados (decisão explícita). Validação manual via [quickstart.md](quickstart.md)

**Target Platform**: Contêiner Linux, porta interna 8080 (publicada em 5080)

**Project Type**: web-service (API)

**Performance Goals**: N/A (poucos eventos)

**Constraints**: Seguir exatamente o contrato; sem autenticação; somente leitura

**Scale/Scope**: 1 rota, 1 record, 1 arquivo de endpoints

## Constitution Check

| Princípio | Status | Nota |
|---|---|---|
| I. Simplicidade | ✅ | `DbContext` direto no endpoint; projeção manual no `Select`; sem repositório/AutoMapper/MediatR |
| II. Contrato primeiro | ✅ | Rota, campos (`id`, `name`, `eventDate`) e status 200 conforme contrato; nada fora dele |
| III. ProblemDetails | ✅ | Sem caminhos de erro de negócio; falhas inesperadas já cobertas por `AddProblemDetails()` |
| IV. Contêiner | ✅ | Nada muda no Dockerfile/Compose |
| V. Config por ambiente | ✅ | Sem nova configuração |
| VI. Banco na inicialização | ✅ | Sem mudança de schema |
| VII. Sem autenticação | ✅ | Rota pública |

Pós-design: sem violações. Complexity Tracking vazio.

## Project Structure

### Documentation (this feature)

```text
specs/002-list-active-events/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── get-events.md
└── tasks.md             # /speckit-tasks (não criado aqui)
```

### Source Code

```text
MiniCfp.Api/
├── Program.cs                 # + app.MapEventEndpoints();
├── Contracts/
│   └── EventResponse.cs       # NOVO: record EventResponse(int Id, string Name, DateOnly EventDate)
└── Endpoints/
    └── EventEndPoints.cs      # NOVO: extensão MapEventEndpoints com MapGroup("/api/events")
```

**Structure Decision**: duas pastas novas (`Contracts`, `Endpoints`) dentro do projeto existente, conforme decisão técnica do usuário. A chamada `app.MapEventEndpoints()` vai em `Program.cs` após `app.UseCors("Web")` e antes de `app.Run()`.

## Complexity Tracking

Sem violações a justificar.
