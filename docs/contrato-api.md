# Contrato da API Mini-CFP

Formato: JSON, propriedades em camelCase.
Enums trafegam como texto: "Pending", "Approved", "Rejected".
URL base, vista pelo navegador: http://localhost:5080

## Event

| Campo | Tipo | Regra |
|---|---|---|
| id | int | Identificador |
| name | string | Até 120 caracteres |
| eventDate | string (date, yyy-MM-dd) | Data do evento |

## Talk

| Campo | Tipo | Regra |
|---|---|---|
| id | int | Identificador |
| title | string | Obrigatório, ate 160 caracteres |
| speakerName | string | Obrigatório, até 120 caracteres |
| status | string | Pending, Approved ou Rejected |
| eventId | int | Evento da palestra |
| eventName | string | Nome do evento |

## Endpoints

### GET /api/events
Retorno os eventos ativos, ordenados por data.
Resposta: 200
```json
[
    { 
        "id": 1, 
        "name": ".NET Community Day", 
        "2026-11-14"
    } 
]
```

### GET /api/talks
Retorna todas as paletras com o nome do evento, das mais recentes para. as mais antigas.
Retorna: 200
```json
[
    { 
        "id": 1, 
        "title": "Minimal APIs no .NET 10 na pática", 
        "speakerName": "Ana Souza", 
        "status": "Pending", 
        "eventId": 1, 
        "eventName": ".NET Community Day" 
    }
]

### POST /api/talks
Corpo:
```json
{
    "title": "Minimal APIs no .NET 10 na prática", 
    "speakerName": "Ana Souza", 
    "eventId": 1 
}
```
Regras: title e speakerName obrigatórios, com os limites de tamanho acima.
eventId deve existir e o evento deve estar ativo.
A palestra sempre nasce com status Pending. 
Resposta: 
- 201 Created com o Talk criada no corpo e o header Location /api/talks/{id}
- 400 Bad Request com ProblemDetails de validação (chaves: title, speakerName, eventId)

### PATCH /api/talks/{id}/status
Corpo:
```json
{ 
    "status": "Approved" 
}
```
Regras: status aceita apenas Approved ou Rejected.
Só palestras com status Pending podem ser alteradas.
Respostas:
- 204 No Content
- 400 Bad Request se o status for inválido ou a palestra não estiver Pending
- 404 Not Found se a palestra não existir