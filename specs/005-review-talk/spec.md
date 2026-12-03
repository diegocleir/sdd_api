# Feature Specification: Aprovar ou rejeitar palestra

**Feature Branch**: `005-review-talk`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Aprovar ou rejeitar palestra. A organização avalia uma palestra pendente, marcando-a como aprovada ou rejeitada. Depois de avaliada, a palestra não pode mais mudar de status. Regras: só aceita os status aprovado ou rejeitada; a palestra precisa existir; a palestra precisa estar pendente. A rota, o corpo, as respostas e os códigos de status estão definidos em docs/contrato-api.md na seção PATCH /api/talks/{id}/status."

**Referência**: `docs/contrato-api.md` (seção `PATCH /api/talks/{id}/status` e modelo Talk).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Avaliar uma palestra pendente (Priority: P1)

A organização escolhe uma palestra que está pendente e a marca como aprovada ou rejeitada. A decisão fica registrada e a palestra passa a exibir o novo status.

**Why this priority**: É o fluxo principal: sem a avaliação, as palestras enviadas nunca seriam decididas.

**Independent Test**: Com uma palestra Pending, enviar a decisão Approved (e, em outra palestra, Rejected); verificar que a resposta indica sucesso sem conteúdo e que a lista de palestras mostra o novo status.

**Acceptance Scenarios**:

1. **Given** uma palestra com status Pending, **When** a organização envia o status Approved, **Then** a palestra passa a Approved e a resposta é de sucesso sem conteúdo.
2. **Given** uma palestra com status Pending, **When** a organização envia o status Rejected, **Then** a palestra passa a Rejected e a resposta é de sucesso sem conteúdo.
3. **Given** uma palestra recém-avaliada, **When** a lista de palestras é consultada, **Then** a palestra aparece com o novo status.

---

### User Story 2 - Impedir decisões inválidas (Priority: P1)

A avaliação só é aceita quando o status enviado é Approved ou Rejected e a palestra ainda está pendente. Qualquer outra tentativa é recusada e nada é alterado. Uma palestra inexistente é informada como não encontrada.

**Why this priority**: Garante que a decisão da organização seja definitiva e que dados inválidos não sejam gravados.

**Independent Test**: Tentar status inválidos, reavaliar palestras já decididas e avaliar um id inexistente; verificar as respostas de erro e que nenhum status mudou.

**Acceptance Scenarios**:

1. **Given** uma palestra Pending, **When** é enviado um status diferente de Approved ou Rejected (incluindo Pending, valor desconhecido ou ausente), **Then** a resposta é de requisição inválida e a palestra continua Pending.
2. **Given** uma palestra já Approved, **When** é enviado Approved ou Rejected, **Then** a resposta é de requisição inválida e o status não muda.
3. **Given** uma palestra já Rejected, **When** é enviado Approved ou Rejected, **Then** a resposta é de requisição inválida e o status não muda.
4. **Given** um id de palestra que não existe, **When** é enviada uma avaliação, **Then** a resposta é de não encontrado.

---

### Edge Cases

- Corpo ausente ou malformado: tratado como status inválido (requisição inválida), sem alterar nada.
- Status com capitalização diferente de "Approved"/"Rejected": não faz parte do contrato; tratado como inválido.
- Palestra inexistente e status inválido ao mesmo tempo: a ausência da palestra prevalece (não encontrado).
- Avaliações repetidas com o mesmo status (ex.: Approved sobre palestra já Approved): recusadas, pois a palestra não está mais pendente.
- Outros dados da palestra (título, palestrante, evento) não são afetados pela avaliação.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST expor a avaliação de palestras na rota `PATCH /api/talks/{id}/status`, com corpo JSON contendo `status`, conforme `docs/contrato-api.md`.
- **FR-002**: O sistema MUST aceitar apenas os valores `Approved` e `Rejected` para `status`; qualquer outro valor ou ausência MUST ser recusado.
- **FR-003**: Somente palestras com status `Pending` MUST poder ser avaliadas; palestras `Approved` ou `Rejected` MUST permanecer inalteradas.
- **FR-004**: Em caso de sucesso, o sistema MUST atualizar o status da palestra e responder 204 No Content, sem corpo.
- **FR-005**: Se o status for inválido ou a palestra não estiver `Pending`, o sistema MUST responder 400 Bad Request e não alterar nada.
- **FR-006**: Se a palestra não existir, o sistema MUST responder 404 Not Found.
- **FR-007**: Respostas de erro MUST usar ProblemDetails (RFC 9457), conforme a constituição do projeto.
- **FR-008**: A avaliação MUST alterar somente o status da palestra; os demais campos permanecem como estavam.

### Key Entities

- **Talk (Palestra)**: Proposta enviada a um evento, com título, nome do palestrante, evento e status (Pending, Approved ou Rejected). Nasce Pending; a avaliação a leva uma única vez para Approved ou Rejected, e o status final não muda mais.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% das palestras Pending avaliadas com Approved ou Rejected passam a exibir o status escolhido na lista de palestras.
- **SC-002**: 100% das tentativas de reavaliar uma palestra Approved ou Rejected são recusadas, sem alterar o status.
- **SC-003**: 100% das tentativas com status diferente de Approved/Rejected são recusadas, sem alterar a palestra.
- **SC-004**: 100% das tentativas sobre palestras inexistentes recebem a indicação de não encontrado.

## Assumptions

- A organização usa a mesma API pública; não há autenticação nem autorização (princípio da constituição).
- Não há histórico, motivo da decisão nem notificação ao palestrante: fora do escopo.
- A decisão é definitiva; não existe rota para desfazê-la.
- Palestras de eventos desativados também podem ser avaliadas (o contrato só exige palestra existente e Pending).
- Quando houver palestra inexistente, o 404 tem precedência sobre o 400 de status inválido.
