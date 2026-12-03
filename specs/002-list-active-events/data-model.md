# Data Model: Listar eventos ativos

Sem mudanças de schema nem migration. Usa a entidade `Event` existente (feature 001, tabela `events`).

## Campos usados na consulta

| Campo da entidade | Uso |
|---|---|
| `IsActive` | Filtro: somente `true` |
| `EventDate` | Ordenação crescente (chave primária de ordem) |
| `Id` | Desempate da ordenação; exposto como `id` |
| `Name` | Exposto como `name` |

## DTO de resposta: `EventResponse`

| Propriedade | Tipo | JSON |
|---|---|---|
| `Id` | `int` | `id` |
| `Name` | `string` | `name` |
| `EventDate` | `DateOnly` | `eventDate` (`yyyy-MM-dd`) |

`IsActive` e `Talks` não fazem parte da resposta.
