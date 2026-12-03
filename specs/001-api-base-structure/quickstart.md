# Quickstart: validação da estrutura base

Pré-requisitos: Docker/Compose; `../docker-compose.yml` inalterado.

## 1. Subir tudo
Na pasta que contém o `docker-compose.yml` (pai de `api/`):
```bash
docker compose up --build db api
```
Esperado: `db` saudável; `api` inicia sem erros, aplica a migration `InitialCreate` e escuta em 8080 (publicada em `5080`). Tempo total ≤ 2 min (SC-001).

## 2. Estrutura e dados iniciais
```bash
docker compose exec db psql -U postgres -d minicfp -c "\d events" -c "\d talks" -c "select id,name,event_date,is_active from events order by id;"
```
Esperado: tabelas `events` e `talks` com colunas snake_case; 3 eventos ativos conforme [data-model.md](data-model.md).

## 3. Idempotência
```bash
docker compose restart api
docker compose exec db psql -U postgres -d minicfp -c "select count(*) from events;"
```
Esperado: continua 3 (SC-002). Repetir 5 vezes.

## 4. Status padrão
```bash
docker compose exec db psql -U postgres -d minicfp -c "insert into talks(title,speaker_name,event_id) values ('t','s',1) returning status;"
```
Esperado: `Pending` (SC-003). Limpar depois: `delete from talks;`.

## 5. CORS
```bash
curl -si -X OPTIONS http://localhost:5080/ -H "Origin: http://localhost:5200" -H "Access-Control-Request-Method: GET" | grep -i access-control
curl -si -X OPTIONS http://localhost:5080/ -H "Origin: http://evil.example" -H "Access-Control-Request-Method: GET" | grep -i access-control
```
Esperado: a primeira devolve `Access-Control-Allow-Origin: http://localhost:5200`; a segunda não devolve o header (SC-004).

## 6. Banco lento
```bash
docker compose stop api db && docker compose up -d api   # db sobe via depends_on
```
Esperado: API inicia após o `db` ficar saudável (SC-005).
