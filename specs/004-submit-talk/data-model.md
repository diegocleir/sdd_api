# Data Model: Enviar palestra

Sem mudança de schema nem migration. Usa as entidades existentes.

## Talk (tabela `talks`)
| Campo | Regra no envio |
|---|---|
| Id | Gerado pelo banco |
| Title | Obrigatório, ≤ 160 (coluna já limitada) |
| SpeakerName | Obrigatório, ≤ 120 (coluna já limitada) |
| Status | Sempre `Pending` ao criar (ignora qualquer valor do cliente; não faz parte do corpo) |
| EventId | Deve apontar para evento existente e ativo |

## Event (tabela `events`)
Somente leitura nesta feature: consulta por `Id` e `IsActive`.

## CreateTalkRequest (entrada)
`Title` (string), `SpeakerName` (string), `EventId` (int) — ver [contracts/post-talks.md](contracts/post-talks.md).
