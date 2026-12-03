# Contrato: GET /api/events

Fonte da verdade: `docs/contrato-api.md` (seção `GET /api/events` e modelo Event).

- **Requisição**: sem corpo, sem parâmetros, sem autenticação.
- **Resposta 200**: lista JSON, somente eventos ativos, por `eventDate` crescente (desempate por `id`).
```json
[
  { "id": 1, "name": ".NET Community Day", "eventDate": "2026-11-14" }
]
```
- Sem eventos ativos: `[]` com 200.
- Observação: o exemplo do contrato original omite o nome da chave da data; vale corrigi-lo para `"eventDate"`.
