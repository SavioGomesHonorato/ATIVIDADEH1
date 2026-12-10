# Biblioteca API — Project Constitution

**Version**: 1.0.0  
**Ratified**: 2026-12-09  
**Scope**: API REST de gerenciamento de livros em .NET 10 utilizando Spec-Driven Development (SDD)

## 1. Propósito

Esta constituição estabelece os princípios técnicos, arquiteturais e de qualidade inegociáveis que governam todas as especificações, planos, tarefas e implementações do projeto **Biblioteca**. Toda decisão técnica deve estar em conformidade com os artigos abaixo.

## 2. Princípios Fundamentais

### Princípio I — Simplicidade e Foco no Escopo (YAGNI)
- Implementar **estritamente** o escopo definido na especificação: uma única entidade de negócio (`Livro`) com operações CRUD completas.
- **Não** adicionar banco de dados, Entity Framework Core, autenticação/autorização, interface gráfica, sistemas de empréstimo, cadastro de usuários ou camadas/abstrações desnecessárias (como MediatR, AutoMapper ou Unit of Work).
- Priorizar código limpo, legível, idiomático em C#/.NET 10 e de fácil manutenção.

### Princípio II — Separação de Responsabilidades e DDD Simplificado
- A solução deve ser organizada exatamente em quatro projetos com responsabilidades bem definidas:
  1. `Biblioteca.Domain`: Entidade `Livro`, regras de negócio, exceções de domínio e interface `ILivroRepository`.
  2. `Biblioteca.Application`: Serviços de aplicação, casos de uso e DTOs de entrada/saída.
  3. `Biblioteca.Infrastructure`: Implementação concreta `LivroRepository` com armazenamento em memória (`List<Livro>`).
  4. `Biblioteca.API`: Controllers, configuração HTTP, OpenAPI, tratamento global de erros e composição de injeção de dependência.
- **Regra de dependência**:
  - `Biblioteca.Domain` não depende de nenhum outro projeto nem de pacotes de infraestrutura/framework web.
  - `Biblioteca.Application` depende exclusivamente de `Biblioteca.Domain`.
  - `Biblioteca.Infrastructure` depende exclusivamente de `Biblioteca.Domain`.
  - `Biblioteca.API` referencia `Biblioteca.Application` (para uso nos Controllers) e `Biblioteca.Infrastructure` (exclusivamente como Composition Root para registro no container de DI).

### Princípio III — Repository Pattern e Persistência em Memória Thread-Safe
- O acesso aos dados deve ocorrer exclusivamente por meio da abstração `ILivroRepository` definida no domínio.
- A implementação `LivroRepository` na infraestrutura deve utilizar `List<Livro>` em memória, preservando o estado entre requisições HTTP enquanto a aplicação estiver em execução.
- O repositório deve ser registrado como `Singleton` no container de injeção de dependência e proteger leituras e escritas concorrentes contra condições de corrida (thread-safety).

### Princípio IV — Injeção de Dependência e Uso de DTOs
- Todas as dependências entre camadas devem ser resolvidas via injeção de dependência nativa do ASP.NET Core (`IServiceCollection`).
- Controllers nunca devem expor a entidade de domínio `Livro` diretamente nos contratos HTTP; todas as entradas e saídas devem trafegar por DTOs dedicados na camada `Biblioteca.Application`.
- Controllers devem delegar a lógica de casos de uso para a camada de aplicação, mantendo-se finos (thin controllers).

### Princípio V — Validação Rigorosa de Regras de Negócio
- As invariantes da entidade `Livro` (título e autor obrigatórios e não compostos apenas por espaços, ano de publicação `> 0` e `<= ano atual`, imutabilidade do `Id`) devem ser garantidas no domínio.
- Regras que dependem do conjunto de livros (como unicidade de `Titulo` + `Autor` case-insensitive na criação e atualização) devem ser validadas antes de persistir alterações.

### Princípio VI — Padronização HTTP e Contratos REST
- Endpoints devem seguir fielmente o contrato REST especificado em `/api/livros`:
  - `GET /api/livros` → `200 OK` (retornando lista vazia `[]` quando não houver registros).
  - `GET /api/livros/{id}` → `200 OK` ou `404 Not Found`.
  - `POST /api/livros` → `201 Created` (com cabeçalho `Location` e recurso criado), `400 Bad Request` ou `409 Conflict`.
  - `PUT /api/livros/{id}` → `204 No Content`, `400 Bad Request`, `404 Not Found` ou `409 Conflict`.
  - `DELETE /api/livros/{id}` → `204 No Content` ou `404 Not Found`.
- Respostas de erro devem retornar payloads estruturados seguindo o padrão RFC 9457 (`ProblemDetails`).

### Princípio VII — Documentação, OpenAPI e Rastreabilidade SDD
- A API deve expor documentação OpenAPI utilizando `Microsoft.AspNetCore.OpenApi` (.NET 10).
- Todos os artefatos do fluxo Spec-Driven Development (`constitution.md`, `spec.md`, `plan.md`, `tasks.md`, `analyze.md`) devem permanecer sincronizados com o código-fonte.
- O histórico Git deve evidenciar cada etapa do fluxo SDD com commits claros e atômicos.

## 3. Governança

Qualquer alteração em escopo, regras de negócio ou arquitetura deve ser refletida primeiro nos documentos da pasta `specs/` (e nesta constituição, se aplicável) antes de modificar o código-fonte.
