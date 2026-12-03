# Quickstart: validar PATCH /api/talks/{id}/status

Pré-requisito: `docker compose up --build db api` na pasta pai de `api/`, com ao menos 3 palestras Pending (criar via `POST /api/talks`; ver feature 004). Contrato em [contracts/patch-talk-status.md](contracts/patch-talk-status.md).

## 1. Aprovar e rejeitar
```bash
curl -si -X PATCH http://localhost:5080/api/talks/1/status -H 'Content-Type: application/json' -d '{"status":"Approved"}'
curl -si -X PATCH http://localhost:5080/api/talks/2/status -H 'Content-Type: application/json' -d '{"status":"Rejected"}'
curl -s http://localhost:5080/api/talks
```
Esperado: `204` sem corpo nas duas; a lista mostra `Approved` (id 1) e `Rejected` (id 2).

## 2. Reavaliar palestra já decidida
```bash
curl -si -X PATCH http://localhost:5080/api/talks/1/status -H 'Content-Type: application/json' -d '{"status":"Rejected"}'
curl -si -X PATCH http://localhost:5080/api/talks/2/status -H 'Content-Type: application/json' -d '{"status":"Approved"}'
```
Esperado: `400` com erro na chave `status`; status continuam como antes.

## 3. Status inválido (palestra 3 Pending)
```bash
curl -si -X PATCH http://localhost:5080/api/talks/3/status -H 'Content-Type: application/json' -d '{"status":"Pending"}'
curl -si -X PATCH http://localhost:5080/api/talks/3/status -H 'Content-Type: application/json' -d '{"status":"Foo"}'
curl -si -X PATCH http://localhost:5080/api/talks/3/status -H 'Content-Type: application/json' -d '{}'
curl -si -X PATCH http://localhost:5080/api/talks/3/status -H 'Content-Type: application/json' -d '{'
```
Esperado: `400` nos quatro casos; palestra 3 segue `Pending`.

## 4. Palestra inexistente
```bash
curl -si -X PATCH http://localhost:5080/api/talks/999/status -H 'Content-Type: application/json' -d '{"status":"Approved"}'
curl -si -X PATCH http://localhost:5080/api/talks/999/status -H 'Content-Type: application/json' -d '{"status":"Pending"}'
```
Esperado: `404` no primeiro. No segundo, valor `Pending` é aceito pelo conversor, então também `404` (404 prevalece).

## Restaurar
```bash
docker compose exec db psql -U postgres -d minicfp -c "delete from talks;"
```
