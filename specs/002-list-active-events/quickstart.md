# Quickstart: validar GET /api/events

Pré-requisito: feature 001 funcionando (`docker compose up --build db api` na pasta pai de `api/`).

## 1. Lista padrão
```bash
curl -s http://localhost:5080/api/events
```
Esperado: 200 e 3 eventos, na ordem 14/11, 28/11 e 12/12/2026, cada um só com `id`, `name`, `eventDate` (`yyyy-MM-dd`). Ver [contracts/get-events.md](contracts/get-events.md).

## 2. Evento desativado não aparece
```bash
docker compose exec db psql -U postgres -d minicfp -c "update events set is_active=false where id=2;"
curl -s http://localhost:5080/api/events
```
Esperado: apenas os eventos 1 e 3.

## 3. Ordem por data
```bash
docker compose exec db psql -U postgres -d minicfp -c "update events set event_date='2027-01-10' where id=1;"
curl -s http://localhost:5080/api/events
```
Esperado: evento 3 antes do evento 1.

## 4. Lista vazia
```bash
docker compose exec db psql -U postgres -d minicfp -c "update events set is_active=false;"
curl -si http://localhost:5080/api/events
```
Esperado: `200` e corpo `[]`.

## Restaurar dados
```bash
docker compose exec db psql -U postgres -d minicfp -c "update events set is_active=true; update events set event_date='2026-11-14' where id=1;"
```
