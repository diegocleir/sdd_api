# Feature Specification: Estrutura base da API do Mini-CFP

**Feature Branch**: `001-api-base-structure`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Estrutura base da API do Mini-CFP. A plataforma guarda eventos e palestras. Um evento tem nome, data e um indicador de ativo. Uma palestra tem título, nome do palestrante, status e pertence a um único evento. Um evento pode ter várias palestras. O status da palestra é pendente, aprovada ou rejeitada, e começa sempre como pendente. Ao iniciar, a aplicação deve preparar o banco de dados sozinha e garantir três eventos ativos. A API deve aceitar chamadas do front-end web em http://localhost:5200. A API deve poder ser executada com docker compose up junto com o banco de dados. Fora do escopo: endpoints."

**Referência**: `docs/contrato-api.md` (modelos Event e Talk, enums de status, limites de tamanho).

## Clarifications

### Session 2026-12-03

- Q: Se um evento inicial já existir mas estiver desativado, a inicialização deve reativá-lo? → A: Não. Só cria o evento se ele não existir (pelo nome); um evento desativado continua desativado.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Subir a plataforma com um único comando (Priority: P1)

Quem desenvolve ou avalia o projeto executa `docker compose up` a partir da pasta raiz do app e obtém a API e o banco de dados em funcionamento, sem nenhum passo manual de preparação.

**Why this priority**: Sem a plataforma rodando, nenhuma feature seguinte pode ser desenvolvida ou validada. É a base de tudo.

**Independent Test**: Em uma máquina sem dados prévios, executar `docker compose up` e verificar que os serviços do banco e da API ficam saudáveis e em execução sem intervenção.

**Acceptance Scenarios**:

1. **Given** uma máquina sem banco de dados previamente criado, **When** o comando `docker compose up` é executado na pasta raiz do app, **Then** o banco de dados e a API iniciam e permanecem em execução sem erros.
2. **Given** o banco de dados ainda está inicializando quando a API começa, **When** a API tenta se conectar, **Then** ela aguarda/tenta novamente até o banco estar disponível, em vez de encerrar com falha.

---

### User Story 2 - Estrutura de dados criada e atualizada automaticamente (Priority: P1)

Ao iniciar, a aplicação cria (ou atualiza) sozinha a estrutura do banco de dados para armazenar eventos e palestras, com as regras de relacionamento e de status definidas.

**Why this priority**: As próximas features (endpoints) dependem de a estrutura de dados existir e estar correta.

**Independent Test**: Iniciar a aplicação contra um banco vazio e verificar que existem as estruturas de eventos e palestras; reiniciar e verificar que nada é duplicado nem quebrado.

**Acceptance Scenarios**:

1. **Given** um banco de dados vazio, **When** a aplicação inicia, **Then** a estrutura para eventos (nome, data, indicador de ativo) e palestras (título, nome do palestrante, status, evento) é criada.
2. **Given** um banco já preparado por uma execução anterior, **When** a aplicação reinicia, **Then** a estrutura é mantida/atualizada sem perda de dados e sem erro.
3. **Given** uma palestra é registrada sem informar status, **When** ela é gravada, **Then** seu status é "pendente".
4. **Given** uma palestra, **When** se tenta associá-la a um evento inexistente ou a mais de um evento, **Then** o banco rejeita a operação (cada palestra pertence a exatamente um evento).

---

### User Story 3 - Eventos iniciais disponíveis (Priority: P2)

Ao iniciar, a aplicação garante que três eventos ativos existam: ".NET Community Day" (14/11/2026), "Azure Meetup São Paulo" (28/11/2026) e "Blazor Conf Brasil" (12/12/2026), para que a plataforma já tenha conteúdo utilizável.

**Why this priority**: Dá dados mínimos para o front-end e para as features seguintes, mas depende da estrutura (Story 2).

**Independent Test**: Iniciar a aplicação em banco vazio e verificar que os três eventos existem, ativos, com as datas corretas; reiniciar várias vezes e verificar que continuam sendo exatamente três.

**Acceptance Scenarios**:

1. **Given** um banco vazio, **When** a aplicação inicia, **Then** existem exatamente três eventos ativos com os nomes e datas especificados.
2. **Given** os três eventos já existem, **When** a aplicação reinicia, **Then** nenhum evento é duplicado.
3. **Given** um dos três eventos está ausente, **When** a aplicação inicia, **Then** apenas o ausente é criado.
4. **Given** um dos três eventos existe mas está desativado, **When** a aplicação reinicia, **Then** ele continua desativado e nenhum evento novo é criado em seu lugar.

---

### User Story 4 - Front-end web consegue chamar a API (Priority: P2)

O front-end web, servido em http://localhost:5200, pode fazer chamadas à API a partir do navegador sem ser bloqueado por restrições de origem.

**Why this priority**: Necessário para a integração com o front-end, porém só tem valor prático quando houver endpoints.

**Independent Test**: Enviar uma requisição com origem http://localhost:5200 e verificar que a resposta autoriza essa origem; enviar com outra origem e verificar que não é autorizada.

**Acceptance Scenarios**:

1. **Given** a API em execução, **When** o navegador envia uma requisição (incluindo a pré-verificação) com origem http://localhost:5200, **Then** a resposta autoriza essa origem.
2. **Given** a API em execução, **When** uma requisição chega de uma origem diferente, **Then** a resposta não autoriza essa origem.

---

### Edge Cases

- Banco de dados ainda não aceita conexões quando a API inicia: a API deve tentar novamente por um período razoável antes de falhar.
- Reinícios repetidos da aplicação: eventos iniciais e estrutura não podem ser duplicados.
- Um dos eventos iniciais foi desativado antes do reinício: a inicialização não o recria nem o reativa; ele permanece desativado.
- Banco permanece indisponível além do período de tentativas: a aplicação falha de forma clara, com mensagem de erro identificável nos logs.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST armazenar **eventos** com nome (até 120 caracteres), data (somente dia, sem horário) e indicador de ativo.
- **FR-002**: O sistema MUST armazenar **palestras** com título (obrigatório, até 160 caracteres), nome do palestrante (obrigatório, até 120 caracteres), status e o evento ao qual pertencem.
- **FR-003**: Cada palestra MUST pertencer a exatamente um evento, e um evento MUST poder ter várias palestras.
- **FR-004**: O status da palestra MUST ser um de: pendente (Pending), aprovada (Approved) ou rejeitada (Rejected), e MUST ser pendente quando não informado na criação.
- **FR-005**: Ao iniciar, o sistema MUST criar a estrutura do banco de dados se ela não existir e atualizá-la se estiver desatualizada, sem passos manuais.
- **FR-006**: Ao iniciar, o sistema MUST criar, como ativos, os três eventos iniciais que ainda não existirem (identificados pelo nome): ".NET Community Day" em 14/11/2026, "Azure Meetup São Paulo" em 28/11/2026 e "Blazor Conf Brasil" em 12/12/2026.
- **FR-007**: A criação dos eventos iniciais MUST ser idempotente: reinicializações não podem criar duplicatas, apagar dados existentes nem reativar um evento inicial que tenha sido desativado.
- **FR-008**: O sistema MUST tolerar que o banco de dados ainda esteja inicializando, tentando novamente a conexão antes de falhar.
- **FR-009**: O sistema MUST aceitar chamadas originadas do front-end web em http://localhost:5200 e MUST NOT autorizar outras origens.
- **FR-010**: O sistema MUST poder ser executado, junto com o banco de dados, pelo comando `docker compose up` a partir da pasta raiz do app, sem passos manuais adicionais.
- **FR-011**: Esta feature MUST NOT expor endpoints de negócio (listar/criar eventos ou palestras, alterar status); eles pertencem a features futuras.

### Key Entities *(include if feature involves data)*

- **Evento (Event)**: Ocorrência para a qual palestras são submetidas. Atributos: identificador, nome, data, indicador de ativo. Relaciona-se a zero ou mais palestras.
- **Palestra (Talk)**: Proposta de palestra. Atributos: identificador, título, nome do palestrante, status (Pending/Approved/Rejected, padrão Pending). Pertence a exatamente um evento.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Partindo de uma máquina sem dados, um único comando `docker compose up` deixa API e banco em funcionamento em até 2 minutos, com 0 passos manuais.
- **SC-002**: Após a primeira inicialização, exatamente 3 eventos ativos existem com os nomes e datas especificados; após 5 reinicializações consecutivas, continuam sendo exatamente 3.
- **SC-003**: 100% das palestras gravadas sem status informado ficam com status pendente.
- **SC-004**: Em 100% das tentativas, o front-end em http://localhost:5200 é autorizado a chamar a API, e origens diferentes não são autorizadas.
- **SC-005**: Se o banco demorar até 30 segundos para ficar disponível, a API ainda inicia com sucesso sem intervenção.

## Assumptions

- O banco de dados é fornecido pelo serviço `db` do `docker-compose.yml` existente em `../docker-compose.yml`; o arquivo não será alterado por esta feature (Constituição IV).
- "Pasta raiz do app" refere-se à pasta que contém o `docker-compose.yml` (pai do diretório da API).
- Os nomes e limites de campos seguem `docs/contrato-api.md`; o nome do primeiro evento segue a grafia do contrato (".NET Community Day").
- A identificação de um evento inicial já existente é feita pelo nome; se ele já existe (mesmo que inativo), não é recriado nem reativado (ver Clarifications).
- Não há autenticação nem autorização (Constituição VII).
- Persistência dos dados entre reinícios é feita pelo volume do banco já definido no Compose.
- Fora do escopo: todos os endpoints (listagem, criação, mudança de status), validações de entrada de API e tratamento de erros HTTP; virão em features seguintes.
