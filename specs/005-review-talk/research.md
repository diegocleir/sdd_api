# Research: Aprovar ou rejeitar palestra

## R1 — Modelagem do corpo
- **Decision**: `record UpdateTalkStatusRequest(TalkStatus Status)`, reutilizando o enum `TalkStatus` existente.
- **Rationale**: Mínimo possível; o `JsonStringEnumConverter` já configurado em `Program.cs` lê `"Approved"`/`"Rejected"`.
- **Alternatives**: `string` com parsing manual (mais código); Data Annotations (`[EnumDataType]` não impede `Pending`).

## R2 — Onde validar o status e o estado
- **Decision**: Dentro do endpoint, após carregar a palestra: `Status == Pending || talk.Status != Pending` → `ValidationProblem` na chave `status`.
- **Rationale**: Ambas as regras em um só lugar, sem camada extra; mesmo padrão do `POST` (`eventId`).
- **Alternatives**: Dois erros distintos com mensagens separadas (adotado: duas mensagens em português para o mesmo campo, escolhendo a aplicável); filtro de validação (complexidade desnecessária).

## R3 — Valores inesperados no JSON
- **Decision**: Aceitar o comportamento padrão do framework (400 para texto desconhecido; capitalização livre e inteiros aceitos pelo conversor).
- **Rationale**: Contrato só define `Approved`/`Rejected`; endurecer exigiria conversor customizado, contra o Princípio I.
- **Alternatives**: `JsonStringEnumConverter(allowIntegerValues: false)` apenas para este tipo — possível se for desejado depois.

## R4 — Atualização
- **Decision**: Entidade rastreada (`FirstOrDefaultAsync` sem `AsNoTracking`), alterar `Status`, `SaveChangesAsync`.
- **Rationale**: Simples; só a coluna de status é alterada (FR-008).
