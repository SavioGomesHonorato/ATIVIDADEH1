# Tasks: API de Gerenciamento de Livros da Biblioteca

**Input**: Design documents from `/specs/001-biblioteca-livros/`  
**Prerequisites**: `plan.md`, `spec.md`, `.specify/memory/constitution.md`

## Phase 1: Setup da Solução e Referências entre Projetos

- [ ] **T001**: Criar solução `Biblioteca.sln` e os quatro projetos em `.NET 10`:
  - `Biblioteca.Domain` (Class Library)
  - `Biblioteca.Application` (Class Library)
  - `Biblioteca.Infrastructure` (Class Library)
  - `Biblioteca.API` (ASP.NET Core Web API com Controllers)
- [ ] **T002**: Configurar referências entre projetos respeitando a arquitetura DDD:
  - `Biblioteca.Domain` sem referências de projeto.
  - `Biblioteca.Application` → `Biblioteca.Domain`.
  - `Biblioteca.Infrastructure` → `Biblioteca.Domain`.
  - `Biblioteca.API` → `Biblioteca.Application` e `Biblioteca.Infrastructure`.
- [ ] **T003**: Remover arquivos boilerplate de template (`Class1.cs`, `WeatherForecast.cs`, `WeatherForecastController.cs`) e garantir o pacote `Microsoft.AspNetCore.OpenApi` em `Biblioteca.API`.

## Phase 2: Camada de Domínio (`Biblioteca.Domain`)

- [ ] **T004**: Criar exceções de domínio em `Biblioteca.Domain/Exceptions/`:
  - `DomainValidationException`
  - `LivroNaoEncontradoException`
  - `LivroDuplicadoException`
- [ ] **T005**: Implementar a entidade `Livro` em `Biblioteca.Domain/Entities/Livro.cs` com atributos (`Id`, `Titulo`, `Autor`, `AnoPublicacao`, `Disponivel`), imutabilidade do `Id`, normalização de espaços e validações de negócio (título/autor obrigatórios e não só espaços; ano `> 0` e `<= ano atual`).
- [ ] **T006**: Definir a interface `ILivroRepository` em `Biblioteca.Domain/Repositories/ILivroRepository.cs` com operações de listagem, consulta por ID, verificação de duplicidade (case-insensitive com exclusão opcional de ID), adição, atualização e remoção.

## Phase 3: Camada de Infraestrutura (`Biblioteca.Infrastructure`)

- [ ] **T007**: Implementar `LivroRepository` em `Biblioteca.Infrastructure/Repositories/LivroRepository.cs` utilizando `List<Livro>` em memória, geração automática sequencial de `Id`, ordenação determinística, retorno de snapshots (cópias) e proteção concorrente com `Lock`.

## Phase 4: Camada de Aplicação (`Biblioteca.Application`)

- [ ] **T008**: Criar DTOs em `Biblioteca.Application/DTOs/`:
  - `CriarLivroRequest` (`Titulo`, `Autor`, `AnoPublicacao`, `Disponivel = true`)
  - `AtualizarLivroRequest` (`Titulo`, `Autor`, `AnoPublicacao`, `Disponivel`)
  - `LivroResponse` (`Id`, `Titulo`, `Autor`, `AnoPublicacao`, `Disponivel`)
- [ ] **T009**: Criar a interface `ILivroService` em `Biblioteca.Application/Services/ILivroService.cs`.
- [ ] **T010**: Implementar `LivroService` em `Biblioteca.Application/Services/LivroService.cs` cobrindo os 5 casos de uso (listar, consultar por ID, cadastrar, atualizar e excluir), garantindo todas as regras de negócio (incluindo duplicidade na criação e atualização de outro livro, e `404` para inexistentes).

## Phase 5: Camada de Apresentação (`Biblioteca.API`)

- [ ] **T011**: Implementar `GlobalExceptionHandler` em `Biblioteca.API/Middleware/GlobalExceptionHandler.cs` mapeando `DomainValidationException` → `400`, `LivroNaoEncontradoException` → `404` e `LivroDuplicadoException` → `409` em formato `ProblemDetails`.
- [ ] **T012**: Implementar `LivrosController` em `Biblioteca.API/Controllers/LivrosController.cs` com rota `api/livros` e os cinco endpoints (`GET /api/livros`, `GET /api/livros/{id}`, `POST /api/livros`, `PUT /api/livros/{id}`, `DELETE /api/livros/{id}`) e anotações OpenAPI (`ProducesResponseType`).
- [ ] **T013**: Configurar `Biblioteca.API/Program.cs` com Controllers, OpenAPI (`AddOpenApi` / `MapOpenApi`), `AddProblemDetails`, `AddExceptionHandler<GlobalExceptionHandler>()`, DI (`ILivroRepository` como `Singleton` e `ILivroService` como `Scoped`), sem autenticação nem banco de dados.
- [ ] **T014**: Criar arquivo `Biblioteca.API/Biblioteca.API.http` com requisições de exemplo para facilitar testes manuais.

## Phase 6: Validação, Testes e Documentação de Entrega

- [ ] **T015**: Compilar a solução completa com `dotnet build` e confirmar zero erros e zero warnings.
- [ ] **T016**: Executar a API (`dotnet run --project Biblioteca.API`) e validar todos os endpoints, códigos HTTP (`200`, `201`, `204`, `400`, `404`, `409`), regras de negócio, persistência em memória entre requisições e documento OpenAPI (`/openapi/v1.json`).
- [ ] **T017**: Criar `README.md` com arquitetura, instruções de execução, endpoints e exemplos de uso.
- [ ] **T018**: Redigir `respostas.md` com as três questões teóricas e o relato final das dificuldades, correções e avaliação do uso do SDD.
