# Data Model: Estrutura base da API do Mini-CFP

## Event (tabela `events`)

| Propriedade | Coluna | Tipo | Regras |
|---|---|---|---|
| Id | id | int | PK, identidade |
| Name | name | varchar(120) | obrigatório |
| EventDate | event_date | date | `DateOnly`, obrigatório |
| IsActive | is_active | boolean | obrigatório |
| Talks | — | navegação | 0..N palestras |

Seed (`HasData`, `IsActive = true`):

| Id | Name | EventDate |
|---|---|---|
| 1 | .NET Community Day | 2026-11-14 |
| 2 | Azure Meetup São Paulo | 2026-11-28 |
| 3 | Blazor Conf Brasil | 2026-12-12 |

## Talk (tabela `talks`)

| Propriedade | Coluna | Tipo | Regras |
|---|---|---|---|
| Id | id | int | PK, identidade |
| Title | title | varchar(160) | obrigatório |
| SpeakerName | speaker_name | varchar(120) | obrigatório |
| Status | status | varchar(20) | texto de `TalkStatus`, default `Pending` |
| EventId | event_id | int | FK → `events.id`, obrigatório |
| Event | — | navegação | exatamente 1 evento |

## TalkStatus

`Pending` (padrão), `Approved`, `Rejected`. Transições (somente de `Pending`) serão tratadas na feature dos endpoints.

## Relacionamento

`Event 1 — N Talk` (`talks.event_id` → `events.id`). Comportamento de exclusão: restrito (padrão a confirmar no momento da migration).
