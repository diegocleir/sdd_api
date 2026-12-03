# Data Model: Listar palestras

Sem mudanças de schema nem migration. Usa as entidades da feature 001 (ver [../001-api-base-structure/data-model.md](../001-api-base-structure/data-model.md)).

## Leitura

| Origem | Uso |
|---|---|
| `Talk.Id` | identificador; ordenação decrescente |
| `Talk.Title`, `Talk.SpeakerName`, `Talk.Status`, `Talk.EventId` | copiados para a resposta |
| `Event.Name` (via `Talk.Event`) | `eventName` na resposta |

`Event.IsActive` não é usado.

## DTO de resposta: TalkResponse

| Campo | Tipo | JSON |
|---|---|---|
| Id | int | `id` |
| Title | string | `title` |
| SpeakerName | string | `speakerName` |
| Status | TalkStatus | `status` (texto) |
| EventId | int | `eventId` |
| EventName | string | `eventName` |
