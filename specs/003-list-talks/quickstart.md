# Quickstart: validar GET /api/talks

Pré-requisito: `docker compose up --build db api` na pasta pai de `api/`. Ainda não há endpoint de criação, então os dados são inseridos direto no banco.

## 1. Lista vazia
```bash
curl -si http://localhost:5080/api/talks
```
Esperado: `200` e corpo `[]`.

## 2. Inserir palestras de eventos e status variados
```bash
docker compose exec db psql -U postgres -d minicfp -c "insert into talks (title, speaker_name, status, event_id) values ('A','Ana','Pending',1), ('B','Bia','Approved',2), ('C','Caio','Rejected',3);"
curl -s http://localhost:5080/api/talks
```
Esperado: 3 palestras, na ordem C, B, A (id decrescente), cada uma com `id`, `title`, `speakerName`, `status` (texto), `eventId` e `eventName` correto. Ver [contracts/get-talks.md](contracts/get-talks.md).

## 3. Evento desativado não esconde a palestra
```bash
docker compose exec db psql -U postgres -d minicfp -c "update events set is_active=false where id=2;"
curl -s http://localhost:5080/api/talks
```
Esperado: a palestra B continua listada com `eventName` "Azure Meetup São Paulo".

## Restaurar dados
```bash
docker compose exec db psql -U postgres -d minicfp -c "delete from talks; update events set is_active=true;"
```
