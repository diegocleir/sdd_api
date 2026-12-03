# Research: Listar eventos ativos

## R1. Forma do endpoint
- **Decisão**: método de extensão `MapEventEndpoints(this IEndpointRouteBuilder)` em `Endpoints/EventEndPoints.cs`, com `MapGroup("/api/events")` e `MapGet("/", ...)` recebendo `AppDbContext` por injeção.
- **Racional**: Minimal API idiomática; agrupa futuras rotas de eventos; mantém `Program.cs` enxuto.
- **Alternativas**: lambda direto no `Program.cs` (cresce com as features); controllers (mais cerimônia, contra o Princípio I).

## R2. Consulta
- **Decisão**: `db.Events.AsNoTracking().Where(e => e.IsActive).OrderBy(e => e.EventDate).ThenBy(e => e.Id).Select(e => new EventResponse(e.Id, e.Name, e.EventDate)).ToListAsync()`.
- **Racional**: somente leitura (sem tracking); filtro e ordenação no banco; projeção traz só as 3 colunas; `ThenBy(Id)` garante ordem estável (FR-005).
- **Alternativas**: AutoMapper (proibido pelo Princípio I); materializar a entidade e mapear em memória (desperdício).

## R3. Contrato de resposta
- **Decisão**: `public record EventResponse(int Id, string Name, DateOnly EventDate)` em `Contracts/`.
- **Racional**: o serializador padrão usa camelCase (`id`, `name`, `eventDate`) e escreve `DateOnly` como `yyyy-MM-dd`, exatamente o contrato. Não expõe `IsActive` nem `Talks`.
- **Nota**: o texto da decisão técnica trazia erros de digitação (`DateOnly, EventDate`, `AsNoTrancking`, `EventEndPoints`); interpretados como `DateOnly EventDate` e `AsNoTracking`. O arquivo mantém o nome pedido, `EventEndPoints.cs`.

## R4. Lista vazia e erros
- **Decisão**: sem tratamento especial; `ToListAsync` devolve `[]` com 200 (FR-006). Falhas inesperadas caem no `ProblemDetails` global.

## R5. Testes
- **Decisão**: sem testes automatizados (pedido do usuário); validação manual no quickstart.
