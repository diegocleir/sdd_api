# Research: Estrutura base da API do Mini-CFP

Não havia itens NEEDS CLARIFICATION; abaixo, decisões e pontos de atenção.

## R1. Semeadura dos eventos iniciais
- **Decision**: `HasData` com Ids fixos 1–3 (gera `InsertData` na migration).
- **Rationale**: Atende FR-006/FR-007 e a clarificação (não reativar): a inserção ocorre uma única vez, quando a migration é aplicada; reinícios não reinserem nem alteram `is_active`.
- **Alternatives**: Seed por código no startup (`if !Any`) — mais flexível, porém mais código e exigiria checar por nome.
- **Atenção**: se um dos eventos for apagado depois, ele não é recriado (a migration já foi aplicada). Aceitável; difere ligeiramente de "criar os ausentes" (US3 cenário 3), que só vale para banco ainda sem a migration. Registrado como limitação conhecida.

## R2. Status como texto
- **Decision**: `HasConversion<string>()`, `varchar(20)`, default `Pending`.
- **Rationale**: Contrato trafega enums como texto; legível no banco.

## R3. Versão das ferramentas EF
- **Decision**: Pacotes EF Core na linha 10.x (alinhados ao .NET 10).
- **Atenção**: o `dotnet-ef` global local é 11.0.0; para evitar incompatibilidade, preferir instalar a ferramenta 10.x (ou tool manifest local) ao gerar a migration.

## R4. Tolerância ao banco subindo (FR-008)
- **Decision**: Compose já usa `depends_on: service_healthy` no `db`; adicionalmente `EnableRetryOnFailure` no Npgsql, que também cobre a conexão feita por `Migrate()`.
- **Rationale**: Uma linha de configuração cobre o Princípio VI sem laço de retry próprio.
- **Alternatives**: Laço manual com Polly/`Task.Delay` — mais código, sem ganho.

## R5. CORS
- **Decision**: Policy nomeada com `WithOrigins("http://localhost:5200").AllowAnyHeader().AllowAnyMethod()`; `UseCors` antes do mapeamento de rotas.
- **Rationale**: FR-009.

## R6. ProblemDetails
- **Decision**: `AddProblemDetails()` conforme pedido. Sem rotas nesta feature, o tratamento de exceções (`UseExceptionHandler`/`UseStatusCodePages`) será adicionado junto com os primeiros endpoints.
- **Rationale**: Mantém a feature mínima; Princípio III será exercitado nas próximas features.

## R7. Porta e contêiner
- **Decision**: Imagem `aspnet:10.0` já escuta em 8080 (`ASPNETCORE_HTTP_PORTS=8080`); sem configuração extra. Compose publica `5080:8080`.

## R8. Correções de digitação no input do plano
Interpretados como: `ASP.NET Core`, `MiniCfp.Api`, `Password=postgres` (igual ao Compose), `AppDbContext`, `builder.Services.AddProblemDetails()`, imagem `mcr.microsoft.com/dotnet/aspnet:10.0`, "Semear".
