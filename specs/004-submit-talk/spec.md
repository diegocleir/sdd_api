# Feature Specification: Enviar palestra

**Feature Branch**: `004-submit-talk`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Enviar palestra. Uma pessoa palestrante envia uma palestra informando título, nome do palestrante e o evento que ela deseja palestrar. Uma nova palestra sempre será registrada como pendente. Regras: título obrigatório, até 160 caracteres; nome do palestrante obrigatório, até 120 caracteres; o evento precisa existir e estar ativo. Se alguma regra falhar, nada é gravado e a resposta explica o problema de cada campo. A rota, o corpo e o formato da resposta estão definidos em docs/contrato-api.md na seção POST /api/talks."

**Referência**: `docs/contrato-api.md` (seção `POST /api/talks` e modelo Talk).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Enviar uma palestra válida (Priority: P1)

Uma pessoa palestrante envia uma palestra informando título, seu nome e o evento em que deseja palestrar. A palestra é registrada com status pendente e a pessoa recebe a palestra criada, com seu identificador e o nome do evento.

**Why this priority**: É o fluxo principal da feature e alimenta a lista de palestras e a avaliação pela organização.

**Independent Test**: Enviar título, nome e um evento ativo existente; verificar que a palestra foi criada como Pending, que a resposta traz o identificador e a indicação de onde consultá-la, e que ela aparece na lista de palestras.

**Acceptance Scenarios**:

1. **Given** um evento ativo, **When** a pessoa envia título e nome válidos para esse evento, **Then** a palestra é registrada com status Pending e a resposta de sucesso traz a palestra criada (id, título, nome do palestrante, status, id e nome do evento).
2. **Given** uma palestra recém-enviada, **When** a resposta é recebida, **Then** ela indica o endereço `/api/talks/{id}` da palestra criada.
3. **Given** uma palestra recém-enviada, **When** a lista de palestras é consultada, **Then** a nova palestra aparece com status Pending.
4. **Given** título com exatamente 160 caracteres e nome com exatamente 120 caracteres, **When** enviados, **Then** a palestra é aceita.

---

### User Story 2 - Receber explicação clara de cada problema (Priority: P1)

Quando o envio não atende às regras, nada é gravado e a resposta explica o problema de cada campo (título, nome do palestrante, evento), todos de uma vez.

**Why this priority**: Sem isso a pessoa não sabe o que corrigir, e dados inválidos poderiam ser gravados.

**Independent Test**: Enviar combinações de dados inválidos e verificar que nenhuma palestra é criada e que a resposta lista um problema por campo inválido.

**Acceptance Scenarios**:

1. **Given** título ausente ou vazio, **When** enviado, **Then** a resposta indica erro no campo `title` e nada é gravado.
2. **Given** título com mais de 160 caracteres, **When** enviado, **Then** a resposta indica erro no campo `title` e nada é gravado.
3. **Given** nome do palestrante ausente ou vazio, **When** enviado, **Then** a resposta indica erro no campo `speakerName` e nada é gravado.
4. **Given** nome do palestrante com mais de 120 caracteres, **When** enviado, **Then** a resposta indica erro no campo `speakerName` e nada é gravado.
5. **Given** um evento inexistente, **When** enviado, **Then** a resposta indica erro no campo `eventId` e nada é gravado.
6. **Given** um evento existente mas não ativo, **When** enviado, **Then** a resposta indica erro no campo `eventId` e nada é gravado.
7. **Given** vários campos inválidos ao mesmo tempo, **When** enviado, **Then** a resposta explica o problema de cada um deles, e nada é gravado.

---

### Edge Cases

- Título ou nome compostos apenas de espaços em branco: tratados como ausentes.
- `eventId` ausente: tratado como evento inexistente, com erro no campo `eventId`.
- Corpo da requisição ausente ou malformado: resposta de erro de validação, sem gravar nada.
- Envios repetidos com os mesmos dados: cada envio válido cria uma nova palestra (não há regra de duplicidade).
- Evento desativado depois de já ter palestras: as palestras existentes não são afetadas; apenas novos envios são recusados.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST expor o envio de palestras na rota `POST /api/talks`, com corpo JSON contendo `title`, `speakerName` e `eventId`, conforme `docs/contrato-api.md`.
- **FR-002**: `title` MUST ser obrigatório (não vazio nem somente espaços) e ter no máximo 160 caracteres.
- **FR-003**: `speakerName` MUST ser obrigatório (não vazio nem somente espaços) e ter no máximo 120 caracteres.
- **FR-004**: `eventId` MUST referenciar um evento que exista e esteja ativo.
- **FR-005**: Toda palestra criada MUST nascer com status `Pending`, independentemente do que for enviado.
- **FR-006**: Em caso de sucesso, o sistema MUST responder 201 Created com a palestra criada no corpo (`id`, `title`, `speakerName`, `status`, `eventId`, `eventName`, em camelCase) e com o header `Location` apontando para `/api/talks/{id}`.
- **FR-007**: Se qualquer regra falhar, o sistema MUST responder 400 Bad Request com um ProblemDetails de validação cujos erros usam as chaves `title`, `speakerName` e `eventId`, com uma explicação para cada campo inválido, todos reportados na mesma resposta.
- **FR-008**: Se qualquer regra falhar, o sistema MUST NOT gravar nenhuma palestra.
- **FR-009**: O envio MUST ser público: não exige autenticação.

### Key Entities

- **Palestra**: proposta enviada a um evento. Atributos: identificador, título, nome do palestrante, status (nasce Pending) e evento ao qual pertence.
- **Evento**: ocasião à qual a palestra é enviada; só aceita novas palestras se existir e estiver ativo.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos envios válidos resultam em uma palestra com status Pending, visível na lista de palestras.
- **SC-002**: 100% dos envios que violam qualquer regra resultam em nenhuma palestra gravada.
- **SC-003**: Em envios com vários campos inválidos, 100% dos campos inválidos são explicados em uma única resposta, sem necessidade de reenvios sucessivos para descobri-los.
- **SC-004**: Os limites (160 e 120 caracteres) são respeitados exatamente: valores no limite são aceitos e um caractere a mais é recusado.
- **SC-005**: A pessoa palestrante conclui o envio de uma palestra em uma única ação, recebendo na resposta tudo o que precisa para identificar a palestra criada.

## Assumptions

- A pessoa palestrante é identificada apenas pelo nome informado; não há autenticação nem conta (constituição, princípio VII).
- "Evento ativo" tem o mesmo significado da listagem de eventos ativos (feature 002); a regra de atividade já existe e é reutilizada.
- Textos somente com espaços em branco contam como ausentes; os limites contam caracteres do texto enviado.
- Não há regra de duplicidade: a mesma pessoa pode enviar várias palestras, inclusive com o mesmo título.
- Alterar o status (aprovar/rejeitar) está fora de escopo desta feature (é outra rota do contrato).
- Os textos exatos das mensagens de erro não são definidos pelo contrato; basta que sejam claros e associados à chave do campo.
