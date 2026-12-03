# Quickstart: validar POST /api/talks

Pré-requisito: `docker compose up --build db api` na pasta pai de `api/`. Contrato em [contracts/post-talks.md](contracts/post-talks.md).

## 1. Envio válido
```bash
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' \
  -d '{"title":"Minimal APIs","speakerName":"Ana Souza","eventId":1}'
```
Esperado: `201`, `Location: /api/talks/{id}`, corpo com `status` "Pending" e `eventName` ".NET Community Day". `GET /api/talks` lista a nova palestra.

## 2. Campos inválidos (cada um separadamente)
```bash
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d '{"title":"","speakerName":"Ana","eventId":1}'
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d '{"title":"X","speakerName":"   ","eventId":1}'
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d "{\"title\":\"$(printf 'a%.0s' {1..161})\",\"speakerName\":\"Ana\",\"eventId\":1}"
```
Esperado: `400` com erro em `title`, `speakerName` e `title` respectivamente, mensagens em português, chaves em camelCase. Confirmar que o `GET` não ganhou palestras.

## 3. Limites
Título com 160 e nome com 120 caracteres: `201`. Com 161 / 121: `400`.

## 4. Evento inválido
```bash
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d '{"title":"X","speakerName":"Ana","eventId":999}'
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d '{"title":"X","speakerName":"Ana"}'
docker compose exec db psql -U postgres -d minicfp -c "update events set is_active=false where id=2;"
curl -si -X POST http://localhost:5080/api/talks -H 'Content-Type: application/json' -d '{"title":"X","speakerName":"Ana","eventId":2}'
```
Esperado: `400` com erro em `eventId` nos três casos; nada gravado.

## 5. Vários campos inválidos
`{"title":"","speakerName":"","eventId":0}` → `400` com `title`, `speakerName` e `eventId`. (Com evento inexistente ≥ 1 junto de campos inválidos, só os campos de formato aparecem — ver plan.md, Pontos de atenção.)

## 6. Corpo malformado
`-d '{'` → `400` sem gravar nada.

## Restaurar
```bash
docker compose exec db psql -U postgres -d minicfp -c "delete from talks; update events set is_active=true;"
```
