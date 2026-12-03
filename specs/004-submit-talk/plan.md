# Implementation Plan: Enviar palestra

**Branch**: `004-submit-talk` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/004-submit-talk/spec.md`

## Summary

Expor `POST /api/talks`. O corpo é um record `CreateTalkRequest` validado com Data Annotations pela validação nativa de Minimal APIs do .NET 10 (`AddValidation()`). Dentro do endpoint, verifica-se se o evento existe e está ativo; se não, devolve-se `TypedResults.ValidationProblem` com erro na chave `eventId`. Em caso de sucesso, grava-se a palestra com status `Pending` direto pelo `AppDbContext` e responde-se `201 Created` com `TalkResponse` e `Location: /api/talks/{id}`.

## Technical Context

**Language/Version**: C# / .NET 10

**Primary Dependencies**: ASP.NET Core Minimal APIs (validação nativa `AddValidation`), EF Core + Npgsql já existentes; nenhuma dependência nova (sem FluentValidation)

**Storage**: PostgreSQL (serviço `db`); tabelas `talks` e `events` existentes, limites 160/120 já no modelo; sem migration

**Testing**: Sem testes automatizados (decisão do plano); validação manual pelo [quickstart.md](quickstart.md)

**Target Platform**: Contêiner Linux via `../docker-compose.yml` (serviço `api`)

**Project Type**: web-service

**Performance Goals**: Resposta imediata; uma consulta de evento e uma inserção por envio

**Constraints**: `docs/contrato-api.md` é a fonte da verdade; erros como ProblemDetails; mensagens de validação em português

**Scale/Scope**: Um endpoint, um record de entrada, uma linha de registro de serviço

## Constitution Check

*GATE: avaliado antes da pesquisa e reavaliado após o design.*

| Princípio | Avaliação |
|---|---|
| I. Simplicidade | OK. Validação nativa do framework, `DbContext` direto no endpoint, sem repositório/serviço/FluentValidation/AutoMapper; nenhuma dependência nova. |
| II. Contrato primeiro | OK. Rota, corpo, 201 + `Location`, 400 com chaves `title`, `speakerName`, `eventId`, status inicial `Pending`. |
| III. ProblemDetails | OK. Validação e regra do evento saem como `ValidationProblem` (400); falhas inesperadas usam o `AddProblemDetails` existente. |
| IV. Contêiner | OK. Sem mudança em Dockerfile/Compose. |
| V. Configuração | OK. Sem nova configuração. |
| VI. Banco no startup | OK. Sem alteração de schema. |
| VII. Sem autenticação | OK. Rota pública. |

Resultado: sem violações; Complexity Tracking não necessário. Reavaliado após o design: mantém-se.

## Project Structure

### Documentation (this feature)

```text
specs/004-submit-talk/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── post-talks.md
└── tasks.md             # /speckit-tasks (não criado aqui)
```

### Source Code (repository root)

```text
MiniCfp.Api/
├── Contracts/
│   ├── TalkResponse.cs         # existente
│   └── CreateTalkRequest.cs    # NOVO: record com Data Annotations
├── Endpoints/
│   └── TalkEndpoints.cs        # ALTERADO: MapPost("/")
└── Program.cs                  # ALTERADO: builder.Services.AddValidation()
```

**Structure Decision**: Projeto único existente (`MiniCfp.Api`), seguindo `Contracts/` e `Endpoints/` das features 002 e 003.

## Decisões técnicas (informadas pelo usuário)

- `Contracts/CreateTalkRequest.cs`: `record CreateTalkRequest` com `[Required, MaxLength(160)] Title`, `[Required, MaxLength(120)] SpeakerName`, `[Range(1, int.MaxValue)] EventId`; `ErrorMessage` em português em todos os atributos.
- `Program.cs`: `builder.Services.AddValidation()` (validação nativa do .NET 10); sem FluentValidation.
- `TalkEndpoints.cs`, `MapPost("/")`: buscar o evento por `EventId`; se não existir ou `!IsActive`, retornar `TypedResults.ValidationProblem` com erro na chave `eventId`.
- Gravar `Talk` com `Status = TalkStatus.Pending` e retornar `TypedResults.Created($"/api/talks/{talk.Id}", TalkResponse)`; `TalkResponse` inclui `EventName` (vem do evento já carregado).
- Sem testes automatizados.

## Pontos de atenção

- **Ordem das validações**: a validação nativa roda antes do handler e, se falhar, responde 400 sem executar o endpoint. Logo, a checagem de evento existente/ativo só ocorre quando título, nome e formato do `eventId` já estão válidos. Consequência: um envio com, por exemplo, título vazio **e** evento inexistente reporta só `title` na primeira resposta (o erro de `eventId` aparece após a correção). Isso é um desvio parcial de FR-007/SC-003 da spec, decorrente da decisão técnica pedida; ver [research.md](research.md) (R3).
- `eventId` ausente vira `0` e cai no `Range(1, ...)`: erro em `eventId`, como previsto na spec.
- Chaves do erro em camelCase (`title`, `speakerName`, `eventId`) dependem da política de nomes JSON; verificar no quickstart (R2).
