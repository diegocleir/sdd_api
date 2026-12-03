# Contrato: GET /api/talks

Fonte da verdade: `docs/contrato-api.md` (seção `GET /api/talks` e modelo Talk).

- **Requisição**: sem corpo, sem parâmetros, sem autenticação.
- **Resposta 200**: lista JSON com todas as palestras, de qualquer evento e status, por `id` decrescente.
```json
[
  {
    "id": 1,
    "title": "Minimal APIs no .NET 10 na prática",
    "speakerName": "Ana Souza",
    "status": "Pending",
    "eventId": 1,
    "eventName": ".NET Community Day"
  }
]
```
- Sem palestras: `[]` com 200.
- Observação: no contrato original, a cerca de código do exemplo não é fechada e há erros de digitação no texto; não afetam o formato.
