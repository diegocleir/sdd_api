# Research: Listar palestras

Sem itens `NEEDS CLARIFICATION`. Decisões:

## Ordenação "mais recentes primeiro"
- **Decisão**: `Id` decrescente.
- **Justificativa**: o contrato não tem data de envio; o Id é gerado em sequência crescente, então maior Id = criada depois. É único, logo não precisa de desempate.
- **Alternativas**: campo `CreatedAt` (exigiria emendar o contrato e criar migration; rejeitado por simplicidade e pelo Princípio II).

## Nome do evento
- **Decisão**: projeção direta `t.Event.Name` no `Select`.
- **Justificativa**: o EF traduz para JOIN em uma única consulta, sem `Include` nem carregar entidades.
- **Alternativas**: `Include(t => t.Event)` + mapeamento em memória (mais código, sem ganho).

## Somente leitura
- **Decisão**: `AsNoTracking()`.
- **Justificativa**: não há alteração; evita overhead do rastreamento.

## Serialização do status
- **Decisão**: reutilizar o `JsonStringEnumConverter` global (já configurado no `Program.cs`).
- **Justificativa**: o contrato exige enum como texto.

## Eventos desativados
- **Decisão**: não filtrar por `IsActive`.
- **Justificativa**: spec FR-004; a organização vê todas as palestras.
