# Feature Specification: Listar palestras

**Feature Branch**: `003-list-talks`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Listar palestras. A organização precisa ver todas as palestras enviadas, de todos os eventos e de qualquer status, cada uma com o nome do evento a que pertence. As mais recentes aparecem primeiro. A rota e o formato da resposta estão definidos em docs/contrato-api.md na seção GET /api/talks."

**Referência**: `docs/contrato-api.md` (seção `GET /api/talks` e modelo Talk).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver todas as palestras enviadas (Priority: P1)

A organização consulta a lista de palestras e vê todas as palestras enviadas, de todos os eventos e em qualquer status (pendente, aprovada ou rejeitada), cada uma com o nome do evento ao qual pertence, das mais recentes para as mais antigas.

**Why this priority**: É a única funcionalidade desta feature e dá à organização a visão geral necessária para avaliar as palestras.

**Independent Test**: Com palestras de eventos e status variados cadastradas, consultar a lista e verificar que todas aparecem, com os campos do contrato e o nome do evento correto, da mais recente para a mais antiga.

**Acceptance Scenarios**:

1. **Given** palestras de eventos diferentes, **When** a lista é consultada, **Then** todas são retornadas, cada uma com id, título, nome do palestrante, status, id do evento e nome do evento.
2. **Given** palestras Pending, Approved e Rejected, **When** a lista é consultada, **Then** todas aparecem, sem filtro por status.
3. **Given** várias palestras enviadas em momentos diferentes, **When** a lista é consultada, **Then** a mais recentemente enviada aparece primeiro e a mais antiga por último.
4. **Given** nenhuma palestra enviada, **When** a lista é consultada, **Then** a resposta é bem-sucedida com uma lista vazia.
5. **Given** uma palestra de um evento que não está mais ativo, **When** a lista é consultada, **Then** a palestra continua aparecendo, com o nome do seu evento.

---

### Edge Cases

- Nenhuma palestra: retorna lista vazia, não é erro.
- Palestras de eventos desativados: continuam listadas.
- Várias palestras do mesmo evento: todas listadas, cada uma com o mesmo nome de evento.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST expor a consulta de palestras na rota `GET /api/talks`, conforme `docs/contrato-api.md`.
- **FR-002**: A resposta MUST ter status 200 e corpo com uma lista JSON de palestras.
- **FR-003**: Cada palestra da lista MUST conter exatamente `id` (inteiro), `title`, `speakerName`, `status` (`Pending`, `Approved` ou `Rejected`, como texto), `eventId` (inteiro) e `eventName`, em camelCase, conforme o modelo Talk do contrato.
- **FR-004**: A lista MUST conter todas as palestras enviadas, de todos os eventos e de qualquer status, sem filtros; palestras de eventos desativados MUST continuar aparecendo.
- **FR-005**: `eventName` MUST ser o nome do evento ao qual a palestra pertence.
- **FR-006**: A lista MUST ser ordenada da palestra enviada mais recentemente para a mais antiga (ver Assumptions).
- **FR-007**: Quando não houver palestras, o sistema MUST responder 200 com lista vazia.
- **FR-008**: A consulta MUST ser pública e somente leitura: não exige autenticação e não altera dados.

### Key Entities

- **Palestra**: proposta enviada a um evento. Atributos relevantes: identificador, título, nome do palestrante, status e evento ao qual pertence.
- **Evento**: ocasião à qual a palestra pertence; seu nome é exibido junto de cada palestra.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% das consultas, a lista contém todas as palestras existentes, de qualquer evento e status.
- **SC-002**: Em 100% das consultas, as palestras aparecem da mais recente para a mais antiga, sem exceção.
- **SC-003**: A organização identifica o evento de cada palestra em uma única consulta, sem precisar de outra informação.
- **SC-004**: Com o volume esperado (dezenas de palestras), a lista é exibida de forma imediata, sem espera perceptível.

## Assumptions

- O contrato não define data de envio da palestra; "mais recente" significa a palestra criada mais recentemente, o que corresponde ao maior identificador (gerado em sequência crescente). Ordenação: identificador decrescente. Criar um campo de data exigiria emendar o contrato.
- Não há paginação, filtros ou parâmetros de consulta: o contrato não os prevê e o volume é pequeno.
- Dependências: estrutura de dados da feature 001 (palestras e eventos). Não há endpoint de criação de palestras ainda; os dados de teste serão inseridos diretamente no banco.
- Fora do escopo: criar palestras, alterar status, editar ou excluir palestras, e filtrar ou paginar a lista.
