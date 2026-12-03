# Contrato: PATCH /api/talks/{id}/status

Fonte da verdade: `docs/contrato-api.md` (seção `PATCH /api/talks/{id}/status`).

**Requisição** (JSON, sem autenticação; `{id}` inteiro):
```json
{ "status": "Approved" }
```

| Campo | Regra |
|---|---|
| status | apenas `Approved` ou `Rejected` |

**Regras**: só palestras `Pending` podem ser alteradas.

| Resposta | Quando |
|---|---|
| 204 No Content | status atualizado |
| 400 Bad Request | status inválido, ou palestra não está `Pending` (ProblemDetails de validação, chave `status`) |
| 404 Not Found | palestra não existe |
