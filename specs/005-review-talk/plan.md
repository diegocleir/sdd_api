# Implementation Plan: Aprovar ou rejeitar palestra

**Branch**: `005-review-talk` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/005-review-talk/spec.md`

## Summary

Expor `PATCH /api/talks/{id}/status`. O corpo é o record `UpdateTalkStatusRequest(TalkStatus Status)`. O endpoint busca a palestra pelo `AppDbContext`; se não existir, responde 404. Se o status enviado for `Pending` ou a palestra não estiver `Pending`, responde 400 com `ValidationProblem` na chave `status`. Caso contrário atualiza o status e responde 204.

## Technical Context

**Language/Version**: C# / .NET 10

**Primary Dependencies**: ASP.NET Core Minimal APIs, EF Core + Npgsql já existentes; nenhuma dependência nova

**Storage**: PostgreSQL (serviço `db`); tabela `talks` existente, coluna de status já existe; sem migration

**Testing**: Sem testes automatizados (decisão do plano); validação manual pelo [quickstart.md](quickstart.md)

**Target Platform**: Contêiner Linux via `../docker-compose.yml` (serviço `api`)

**Project Type**: web-service

**Performance Goals**: Uma consulta e uma atualização por requisição

**Constraints**: `docs/contrato-api.md` é a fonte da verdade; erros como ProblemDetails; mensagens em português

**Scale/Scope**: Um endpoint, um record de entrada

## Constitution Check

| Princípio | Avaliação |
|---|---|
| I. Simplicidade | OK. `DbContext` direto no endpoint, sem camadas nem dependências novas. |
| II. Contrato primeiro | OK. Rota, corpo, 204/400/404 exatamente como no contrato. |
| III. ProblemDetails | OK. 400 via `ValidationProblem`; 404 via `TypedResults.NotFound()` (ver ponto de atenção). |
| IV. Contêiner | OK. Sem mudança em Dockerfile/Compose. |
| V. Configuração | OK. Sem nova configuração. |
| VI. Banco no startup | OK. Sem alteração de schema. |
| VII. Sem autenticação | OK. Rota pública. |

Resultado: sem violações; Complexity Tracking não necessário. Reavaliado após o design: mantém-se.

## Project Structure

### Documentation (this feature)

```text
specs/005-review-talk/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── patch-talk-status.md
└── tasks.md             # /speckit-tasks (não criado aqui)
```

### Source Code (repository root)

```text
MiniCfp.Api/
├── Contracts/
│   └── UpdateTalkStatusRequest.cs   # NOVO: record UpdateTalkStatusRequest(TalkStatus Status)
└── Endpoints/
    └── TalkEndpoints.cs             # ALTERADO: MapPatch("/{id:int}/status")
```

**Structure Decision**: Projeto único existente, seguindo `Contracts/` e `Endpoints/` das features anteriores.

## Decisões técnicas (informadas pelo usuário)

- `Contracts/UpdateTalkStatusRequest.cs`: `record UpdateTalkStatusRequest(TalkStatus Status)`.
- `TalkEndpoints.cs`: `group.MapPatch("/{id:int}/status", ...)` com retorno `Results<NoContent, NotFound, ValidationProblem>`.
- 404: `TypedResults.NotFound()` se a palestra não existir.
- 400: `TypedResults.ValidationProblem` com chave `"status"` se o status enviado for `Pending` ou se a palestra não estiver `Pending`.
- 204: `TypedResults.NoContent()` após salvar.
- Sem testes automatizados.

## Pontos de atenção

- **Ordem das checagens**: primeiro existência (404), depois status enviado e estado da palestra (400) — alinhado à suposição da spec de que o 404 prevalece.
- **Status ausente**: o enum assume `Pending` (0) por padrão, caindo na regra "status Pending é inválido" → 400, como previsto na spec.
- **Valor desconhecido** (ex.: `"Foo"`): a desserialização do enum falha antes do handler e o framework responde 400 (ProblemDetails) — atende a spec; verificar no quickstart. Chaves e formato desse erro podem diferir do `ValidationProblem` com chave `status`.
- **Capitalização/números**: `JsonStringEnumConverter` aceita capitalização diferente e inteiros (ex.: `1`) por padrão; a spec trata isso como não coberto pelo contrato. Aceito como está, por simplicidade (Princípio I); restringir exigiria converter customizado.
- **404 sem corpo**: `TypedResults.NotFound()` não traz ProblemDetails explícito; se o pipeline de `AddProblemDetails` não o preencher, é um desvio menor do Princípio III, escolhido pelo usuário. Verificar no quickstart.
