<!--
Sync Impact Report
- Version change: (none) → 1.0.0
- Modified principles: none (initial ratification)
- Added sections: Core Principles I–VII, Restrições Técnicas, Fluxo de Desenvolvimento, Governance
- Removed sections: none
- Deferred TODOs: none
- Notes: input said service "ali" and key "ConnectionString:Default"; interpreted as service "api"
  (per ../docker-compose.yml) and key "ConnectionStrings:Default" (the key that the env var
  ConnectionStrings__Default populates in ASP.NET Core).
-->
# MiniCfp.Api Constitution

API da plataforma Mini-CFP (Call for Papers). Projeto didático.

## Core Principles

### I. Simplicidade acima de tudo
O projeto é didático. A solução MUST ser a mais simples que atenda ao contrato.
- MUST NOT haver camadas de repositório, MediatR, AutoMapper ou qualquer padrão/biblioteca
  que não seja estritamente necessário.
- Acesso a dados MUST ser feito diretamente (ex.: `DbContext` nos endpoints/serviços).
- Toda abstração ou dependência adicionada MUST ter justificativa escrita na spec ou no plano.

Racional: o código precisa ser legível por quem está aprendendo.

### II. Contrato primeiro
O arquivo `docs/contrato-api.md` é a fonte da verdade.
- Rotas, formatos JSON, códigos de status e regras de validação MUST ser exatamente os do contrato.
- Divergência entre código e contrato MUST ser resolvida alterando o código, a menos que o
  contrato seja emendado antes.
- Nenhuma rota, campo ou comportamento fora do contrato pode ser criado.

### III. Erros sempre como ProblemDetails (RFC 9457)
Toda resposta de erro (validação, não encontrado, conflito, falha inesperada) MUST usar
`ProblemDetails` (`application/problem+json`), conforme a RFC 9457, com os status do contrato.
Erros de validação MUST seguir o formato definido no contrato.

### IV. Roda em container
- A API MUST ser empacotada por um `Dockerfile` na raiz deste projeto.
- A execução MUST ocorrer pelo `../docker-compose.yml`, no serviço `api`.
- Este projeto MUST NOT alterar o `docker-compose.yml`; a API se adapta a ele.

### V. Configuração por ambiente
- A connection string MUST ser lida da configuração `ConnectionStrings:Default`, preenchida no
  contêiner pela variável de ambiente `ConnectionStrings__Default`.
- O banco é o serviço `db` do Compose.
- MUST NOT haver connection strings ou credenciais fixas no código.

### VI. Banco criado e atualizado na inicialização
O schema MUST ser criado e atualizado automaticamente quando a aplicação inicia (ex.: migrations
aplicadas no startup), sem passos manuais. A aplicação MUST tolerar o banco ainda subindo
(retentativa de conexão ou equivalente).

### VII. Sem autenticação
A API MUST NOT implementar autenticação nem autorização. Todas as rotas do contrato são públicas.

## Restrições Técnicas

- Stack: .NET / ASP.NET Core com Entity Framework Core e PostgreSQL (serviço `db`).
- A porta interna da API no contêiner é 8080 (conforme o Compose).
- Mudanças fora do diretório da API (ex.: `../docker-compose.yml`, `../web`) estão fora de escopo.

## Fluxo de Desenvolvimento

- Toda feature parte de uma spec que referencia as seções relevantes de `docs/contrato-api.md`.
- Planos e tarefas MUST ser verificados contra os princípios I–VII (Constitution Check).
- A entrega MUST ser validada com `docker compose up` (serviços `db` e `api`) sem passos manuais.

## Governance

Esta constituição prevalece sobre outras práticas do projeto. Emendas MUST ser feitas por commit
que atualize este arquivo, com justificativa e, se houver impacto, ajuste de specs/planos.
Versionamento semântico: MAJOR para remoção/redefinição incompatível de princípios, MINOR para
novo princípio ou expansão material, PATCH para clarificações. Toda revisão de spec, plano e
código MUST verificar conformidade; complexidade extra MUST ser justificada (Princípio I).

**Version**: 1.0.0 | **Ratified**: 2026-12-03 | **Last Amended**: 2026-12-03
