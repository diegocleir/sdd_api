# Contrato: POST /api/talks

Fonte da verdade: `docs/contrato-api.md` (seção `POST /api/talks` e modelo Talk).

**Requisição** (JSON, sem autenticação):
```json
{ "title": "Minimal APIs no .NET 10 na prática", "speakerName": "Ana Souza", "eventId": 1 }
```

| Campo | Regra | Mensagem (pt-BR, a definir na implementação) |
|---|---|---|
| title | obrigatório, ≤ 160 | informar o título / máximo de 160 caracteres |
| speakerName | obrigatório, ≤ 120 | informar o nome / máximo de 120 caracteres |
| eventId | ≥ 1, evento existente e ativo | informar um evento / evento não encontrado ou inativo |

**201 Created** — header `Location: /api/talks/{id}`, corpo:
```json
{ "id": 1, "title": "Minimal APIs no .NET 10 na prática", "speakerName": "Ana Souza",
  "status": "Pending", "eventId": 1, "eventName": ".NET Community Day" }
```

**400 Bad Request** — `application/problem+json` de validação:
```json
{ "title": "One or more validation errors occurred.", "status": 400,
  "errors": { "title": ["..."], "speakerName": ["..."], "eventId": ["..."] } }
```
Só as chaves com problema aparecem. Nada é gravado.
