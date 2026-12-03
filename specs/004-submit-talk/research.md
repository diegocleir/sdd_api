# Research: Enviar palestra

## R1 — Validação do corpo
- **Decision**: `builder.Services.AddValidation()` + Data Annotations em `CreateTalkRequest`.
- **Rationale**: validação nativa do .NET 10 para Minimal APIs, sem pacote novo (Princípio I). `[Required]` já rejeita string vazia e só com espaços; `MaxLength` limita o tamanho; `Range(1, int.MaxValue)` cobre `eventId` ausente (0) ou negativo.
- **Alternatives**: FluentValidation (rejeitada pelo usuário e pela constituição: dependência extra); validação manual no handler (mais código).
- **Nota**: atributos em record posicional são aplicados aos parâmetros do construtor; o suporte a records do .NET 10 os considera. Se a validação não disparar na prática, o plano de contingência é usar `[property: ...]` nos mesmos atributos (verificado no quickstart).

## R2 — Formato do erro e chaves
- **Decision**: 400 com `ValidationProblem` (`application/problem+json`), chaves `title`, `speakerName`, `eventId`.
- **Rationale**: o contrato exige essas chaves em camelCase; a validação nativa usa a política de nomes JSON para as chaves. Confirmar no quickstart; se vierem em PascalCase, ajustar a política ou o nome da propriedade.
- **Alternatives**: montar o dicionário de erros manualmente (desnecessário se a política cobrir).

## R3 — Regra do evento e ordem das validações
- **Decision**: checar evento (existe e ativo) dentro do endpoint, retornando `TypedResults.ValidationProblem(new Dictionary<string,string[]>{ ["eventId"] = [...] })`.
- **Rationale**: depende do banco, então não cabe em Data Annotations.
- **Consequência conhecida**: como a validação nativa curto-circuita antes do handler, erros de formato e erro de evento não são combinados numa mesma resposta. Mitigação, se a organização exigir o combinado: validar tudo no handler (perde-se `AddValidation`) ou filtro de endpoint; não adotado por simplicidade e por decisão do usuário.

## R4 — Gravação e resposta
- **Decision**: criar `Talk` com `Status = Pending`, `db.Talks.Add` + `SaveChangesAsync`; `TypedResults.Created($"/api/talks/{id}", new TalkResponse(..., evento.Name))`.
- **Rationale**: Location conforme contrato; o nome do evento já foi carregado na checagem. A rota `GET /api/talks/{id}` não existe no contrato, então o `Location` é apenas informativo.
- **Alternatives**: `CreatedAtRoute` (exigiria rota nomeada inexistente).

## R5 — Testes
- **Decision**: sem testes automatizados; validação manual via quickstart.

## Resultado da implementação
- R1: atributos em parâmetros do record posicional funcionam (sem `[property:]`).
- R2: a validação nativa devolve as chaves em PascalCase (`Title`), e `[JsonPropertyName]` não altera isso. Solução: `CustomizeProblemDetails` em `AddProblemDetails` (Program.cs) converte as chaves de `HttpValidationProblemDetails` para camelCase.
