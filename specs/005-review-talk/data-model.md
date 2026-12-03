# Data Model: Aprovar ou rejeitar palestra

Sem mudanças de schema nem migration. Usa a entidade `Talk` existente (campo `Status`: `TalkStatus`).

## Transições de status

```text
Pending --Approved--> Approved   (final)
Pending --Rejected--> Rejected   (final)
```

Qualquer outra transição (inclusive `Pending → Pending` e saída de `Approved`/`Rejected`) é recusada com 400.

## Regras de validação

| Regra | Resultado |
|---|---|
| Palestra não existe | 404 |
| Status enviado é `Pending` (ou ausente) | 400, chave `status` |
| Palestra não está `Pending` | 400, chave `status` |
| Demais casos | atualiza só `Status`, 204 |
