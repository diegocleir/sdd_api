# Feature Specification: Listar eventos ativos

**Feature Branch**: `002-list-active-events`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Listar eventos ativos. Quem for enviar uma palestra precisa saber para quais eventos pode enviar. Devem aparecer apenas os eventos ativos, do mais proximo para o mais distante. A rota e o formato da resposta estão definidos em docs/contrato-api.md, na seção GET /api/events"

**Referência**: `docs/contrato-api.md` (seção `GET /api/events` e modelo Event).

## Clarifications

### Session 2026-12-03

- Q: Um evento ativo cuja data já passou deve continuar aparecendo na lista? → A: Sim. A lista inclui todo evento ativo, independentemente da data.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consultar eventos disponíveis para envio (Priority: P1)

Quem deseja enviar uma palestra consulta a lista de eventos e vê apenas os eventos ativos, ordenados do mais próximo para o mais distante, para escolher a qual evento enviar.

**Why this priority**: É a única funcionalidade desta feature e é pré-requisito para o envio de palestras (é preciso conhecer o evento antes de enviar).

**Independent Test**: Com eventos ativos e inativos cadastrados, consultar a lista e verificar que só os ativos aparecem, em ordem crescente de data, com id, nome e data de cada um.

**Acceptance Scenarios**:

1. **Given** três eventos ativos com datas diferentes, **When** a lista de eventos é consultada, **Then** os três são retornados, do de data mais próxima para o de data mais distante, cada um com id, nome e data.
2. **Given** eventos ativos e eventos desativados, **When** a lista é consultada, **Then** os eventos desativados não aparecem.
3. **Given** nenhum evento ativo, **When** a lista é consultada, **Then** a resposta é bem-sucedida com uma lista vazia.
4. **Given** dois eventos ativos na mesma data, **When** a lista é consultada, **Then** ambos aparecem, sempre na mesma ordem relativa (desempate pelo identificador, do menor para o maior).

---

### Edge Cases

- Nenhum evento ativo: retorna lista vazia, não é erro.
- Eventos com a mesma data: ordem estável e previsível (desempate por identificador).
- Evento ativo com data já passada: continua listado (ver Assumptions).
- Um evento é desativado entre duas consultas: a consulta seguinte já não o inclui.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST expor a consulta de eventos na rota `GET /api/events`, conforme `docs/contrato-api.md`.
- **FR-002**: A resposta MUST ter status 200 e corpo com uma lista JSON de eventos.
- **FR-003**: Cada evento da lista MUST conter exatamente `id` (inteiro), `name` (texto) e `eventDate` (data no formato `yyyy-MM-dd`), em camelCase, conforme o modelo Event do contrato.
- **FR-004**: A lista MUST conter todos os eventos ativos, independentemente de a data já ter passado; eventos desativados MUST NOT aparecer.
- **FR-005**: A lista MUST ser ordenada por data do evento, da mais próxima para a mais distante (ordem crescente), com desempate pelo identificador (crescente).
- **FR-006**: Quando não houver eventos ativos, o sistema MUST responder 200 com lista vazia.
- **FR-007**: A consulta MUST ser pública e somente leitura: não exige autenticação e não altera dados.

### Key Entities

- **Evento**: ocasião para a qual palestras podem ser enviadas. Atributos relevantes: identificador, nome, data (somente dia) e indicador de ativo (usado para filtrar, não exposto na resposta).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% das consultas, a lista contém todos os eventos ativos e nenhum evento desativado.
- **SC-002**: Em 100% das consultas, os eventos aparecem em ordem crescente de data, sem exceção.
- **SC-003**: Quem vai enviar uma palestra identifica o evento desejado (nome e data) em uma única consulta, sem precisar de nenhuma outra informação.
- **SC-004**: Com a base inicial (três eventos ativos), a lista é exibida de forma imediata para o usuário (sem espera perceptível).

## Assumptions

- "Ativo" significa o indicador de ativo do evento (definido na feature 001); a data do evento não é usada para decidir se está ativo (confirmado na sessão de clarificação). Ocultar eventos passados exigiria emendar o contrato antes.
- O exemplo JSON do contrato está incompleto (falta o nome do campo da data); o campo correto é `eventDate`, conforme a tabela do modelo Event no mesmo contrato.
- Não há paginação, filtros ou parâmetros de consulta: o contrato não os prevê e o volume de eventos é pequeno.
- Dependências: estrutura de dados e eventos iniciais da feature 001.
- Fora do escopo: criar, editar, ativar/desativar eventos e qualquer endpoint de palestras.
