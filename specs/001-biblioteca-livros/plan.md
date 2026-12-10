# Implementation Plan: API de Gerenciamento de Livros da Biblioteca

**Branch**: `001-biblioteca-livros` | **Date**: 2026-12-09 | **Spec**: `./spec.md`

## 1. Resumo Técnico

Desenvolver uma ASP.NET Core Web API em **.NET 10** utilizando **Controllers**, **DDD simplificado**, **Repository Pattern**, **DTOs**, **Injeção de Dependência** e **OpenAPI** (`Microsoft.AspNetCore.OpenApi`). A persistência será feita exclusivamente em memória com `List<Livro>` protegida por sincronização de concorrência (`Lock`) e registrada com tempo de vida `Singleton`, sem banco de dados, Entity Framework, autenticação ou interface gráfica.

## 2. Verificação de Conformidade com a Constitution

- [x] **Princípio I (Simplicidade/YAGNI)**: Apenas a entidade `Livro`, sem dependências externas desnecessárias (apenas `Microsoft.AspNetCore.OpenApi` na camada API).
- [x] **Princípio II (DDD em 4 projetos)**: `Biblioteca.Domain`, `Biblioteca.Application`, `Biblioteca.Infrastructure` e `Biblioteca.API` com dependências unidirecionais válidas.
- [x] **Princípio III (Repository Pattern em memória)**: `ILivroRepository` no domínio; `LivroRepository` com `List<Livro>` e controle de concorrência registrado como `Singleton`.
- [x] **Princípio IV (DI e DTOs)**: Controllers consomem apenas `ILivroService` e trafegam DTOs (`CriarLivroRequest`, `AtualizarLivroRequest`, `LivroResponse`).
- [x] **Princípio V (Regras de negócio)**: Validações de invariantes na entidade `Livro` e verificação de duplicidade case-insensitive no serviço de aplicação.
- [x] **Princípio VI (Padronização HTTP)**: Códigos `200`, `201`, `204`, `400`, `404` e `409`, com `ProblemDetails` para erros.
- [x] **Princípio VII (OpenAPI e SDD)**: Endpoint OpenAPI mapeado em `/openapi/v1.json` e documentação sincronizada.

## 3. Estrutura da Solução e Dependências entre Projetos

```text
Biblioteca.sln
├── Biblioteca.Domain/          (Class Library - net10.0, sem dependências de outros projetos)
├── Biblioteca.Application/     (Class Library - net10.0, referencia: Biblioteca.Domain)
├── Biblioteca.Infrastructure/  (Class Library - net10.0, referencia: Biblioteca.Domain)
└── Biblioteca.API/             (Web API       - net10.0, referencia: Biblioteca.Application, Biblioteca.Infrastructure)
```

| Projeto | Responsabilidade | Referências de Projeto |
| --- | --- | --- |
| `Biblioteca.Domain` | Entidade `Livro`, invariantes/regras de negócio, exceções de domínio e contrato `ILivroRepository` | Nenhuma |
| `Biblioteca.Application` | Interface `ILivroService`, implementação `LivroService` (casos de uso) e DTOs | `Biblioteca.Domain` |
| `Biblioteca.Infrastructure` | Implementação `LivroRepository` com `List<Livro>` em memória e proteção concorrente | `Biblioteca.Domain` |
| `Biblioteca.API` | `LivrosController`, configuração de DI, tratamento global de exceções (`ProblemDetails`) e OpenAPI | `Biblioteca.Application`, `Biblioteca.Infrastructure` |

## 4. Design por Camada

### 4.1 `Biblioteca.Domain`
- `Entities/Livro.cs`:
  - Propriedades com `private set`: `Id` (`int`), `Titulo` (`string`), `Autor` (`string`), `AnoPublicacao` (`int`), `Disponivel` (`bool`).
  - Método fábrica `Livro.Criar(string? titulo, string? autor, int anoPublicacao, bool disponivel, int anoAtual)` que valida regras de negócio e normaliza espaços com `Trim()`.
  - Método interno/reconstituição `Livro.ComId(int id)` ou `Livro.Reconstituir(int id, string titulo, string autor, int anoPublicacao, bool disponivel)` para atribuição do identificador pelo repositório e criação de cópias seguras (snapshots), garantindo que o `Id` não seja alterado após definido.
  - Método de domínio `Atualizar(string? titulo, string? autor, int anoPublicacao, bool disponivel, int anoAtual)` que revalida todas as invariantes sem permitir alteração do `Id`.
- `Exceptions/`:
  - `DomainValidationException` → mapeada para `400 Bad Request`.
  - `LivroNaoEncontradoException` → mapeada para `404 Not Found`.
  - `LivroDuplicadoException` → mapeada para `409 Conflict`.
- `Repositories/ILivroRepository.cs`:
  - `IReadOnlyList<Livro> ListarTodos()`
  - `Livro? ObterPorId(int id)`
  - `bool ExistePorTituloEAutor(string titulo, string autor, int? ignorarId = null)`
  - `Livro Adicionar(Livro livro)`
  - `bool Atualizar(Livro livro)`
  - `bool Remover(int id)`

### 4.2 `Biblioteca.Infrastructure`
- `Repositories/LivroRepository.cs`:
  - Mantém `private readonly List<Livro> _livros = [];`, `private int _proximoId = 1;` e `private readonly Lock _lock = new();`.
  - Protege todas as operações com `lock (_lock)`.
  - Retorna cópias (snapshots) em `ListarTodos()` e `ObterPorId(int id)` para evitar mutação acidental de referências internas fora do lock.
  - Ordena `ListarTodos()` por `Id` crescente.
  - Compara `Titulo` e `Autor` usando `StringComparison.OrdinalIgnoreCase` após `Trim()`, ignorando o próprio `ignorarId` em cenários de atualização.
  - Em `Adicionar` e `Atualizar`, reforça a verificação de unicidade `(Titulo, Autor)` dentro do mesmo bloco `lock (_lock)` para eliminar condições de corrida (TOCTOU) sob requisições simultâneas, lançando `LivroDuplicadoException` em caso de conflito.
  - Ao atualizar, preserva o `Id` original do registro armazenado.

### 4.3 `Biblioteca.Application`
- `DTOs/CriarLivroRequest.cs`: `Titulo`, `Autor`, `AnoPublicacao`, `Disponivel = true` (sem `Id`).
- `DTOs/AtualizarLivroRequest.cs`: `Titulo`, `Autor`, `AnoPublicacao`, `Disponivel` (sem `Id`).
- `DTOs/LivroResponse.cs`: `Id`, `Titulo`, `Autor`, `AnoPublicacao`, `Disponivel`.
- `Services/ILivroService.cs` e `Services/LivroService.cs`:
  - `ListarTodos()` → retorna `IReadOnlyList<LivroResponse>` (lista vazia se não houver livros).
  - `ObterPorId(int id)` → retorna `LivroResponse` ou lança `LivroNaoEncontradoException`.
  - `Criar(CriarLivroRequest request)` → instancia `Livro.Criar(...)` (valida invariantes), verifica duplicidade via `ExistePorTituloEAutor(...)`, persiste via `Adicionar(...)` e retorna `LivroResponse`.
  - `Atualizar(int id, AtualizarLivroRequest request)` → busca livro existente (lança `LivroNaoEncontradoException` se inexistente), executa `livro.Atualizar(...)` (valida invariantes), verifica duplicidade via `ExistePorTituloEAutor(livro.Titulo, livro.Autor, ignorarId: id)` e persiste via `Atualizar(livro)`.
  - `Excluir(int id)` → remove via `Remover(id)`; se retornar `false`, lança `LivroNaoEncontradoException`.

### 4.4 `Biblioteca.API`
- `Controllers/LivrosController.cs` com rota `[Route("api/livros")]` e `[ApiController]`:
  - `GET /api/livros` → `Ok(livros)` (`200 OK`).
  - `GET /api/livros/{id:int}` → `Ok(livro)` (`200 OK`) ou `404 Not Found`.
  - `POST /api/livros` → `CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado)` (`201 Created`).
  - `PUT /api/livros/{id:int}` → `NoContent()` (`204 No Content`).
  - `DELETE /api/livros/{id:int}` → `NoContent()` (`204 No Content`).
  - Anotações `[ProducesResponseType]` para enriquecer o documento OpenAPI.
- `Middleware/GlobalExceptionHandler.cs` (`IExceptionHandler` do ASP.NET Core):
  - `DomainValidationException` → `400 Bad Request` (`ProblemDetails`).
  - `LivroNaoEncontradoException` → `404 Not Found` (`ProblemDetails`).
  - `LivroDuplicadoException` → `409 Conflict` (`ProblemDetails`).
- `Program.cs`:
  - `builder.Services.AddControllers();`
  - `builder.Services.AddOpenApi();`
  - `builder.Services.AddProblemDetails();`
  - `builder.Services.AddExceptionHandler<GlobalExceptionHandler>();`
  - `builder.Services.AddSingleton<ILivroRepository, LivroRepository>();`
  - `builder.Services.AddScoped<ILivroService, LivroService>();`
  - `app.UseExceptionHandler();`
  - Não incluir `app.UseAuthorization()` (fora de escopo) nem forçar redirecionamento HTTPS em ambiente de desenvolvimento para evitar falhas em clientes HTTP locais.
  - `app.MapOpenApi();` (habilitado para facilitar validação da especificação OpenAPI em `/openapi/v1.json`).
  - `app.MapControllers();`

## 5. Contratos HTTP e Tratamento de Erros

| Método | Rota | Entrada | Sucesso | Erros |
| --- | --- | --- | --- | --- |
| `GET` | `/api/livros` | — | `200 OK` (`LivroResponse[]`) | — |
| `GET` | `/api/livros/{id}` | `id` (rota) | `200 OK` (`LivroResponse`) | `404 Not Found` |
| `POST` | `/api/livros` | `CriarLivroRequest` | `201 Created` (`LivroResponse` + `Location`) | `400 Bad Request`, `409 Conflict` |
| `PUT` | `/api/livros/{id}` | `id` (rota) + `AtualizarLivroRequest` | `204 No Content` | `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| `DELETE` | `/api/livros/{id}` | `id` (rota) | `204 No Content` | `404 Not Found` |

## 6. Estratégia de Validação e Testes

1. `dotnet build` da solução completa sem avisos ou erros.
2. Execução da API (`dotnet run --project Biblioteca.API`) e execução de bateria automatizada de testes HTTP cobrindo:
   - Listagem inicial vazia (`200 OK` com `[]`).
   - Cadastro válido (`201 Created` + header `Location` + `Id` automático).
   - Validações de dados inválidos (`400 Bad Request`): título vazio/espaços, autor vazio/espaços, ano `<= 0`, ano futuro (`anoAtual + 1`).
   - Duplicidade no cadastro ignorando maiúsculas/minúsculas e espaços nas bordas (`409 Conflict`).
   - Consulta por ID existente (`200 OK`) e inexistente (`404 Not Found`).
   - Atualização válida mantendo próprio título/autor (`204 No Content`) e alterando campos, verificando que o `Id` permanece inalterado.
   - Atualização gerando duplicidade com outro livro (`409 Conflict`) sem corromper o estado anterior.
   - Atualização com dados inválidos (`400 Bad Request`) e de livro inexistente (`404 Not Found`).
   - Exclusão de livro existente (`204 No Content`), verificação de `404` após exclusão e exclusão de livro inexistente (`404 Not Found`).
   - Persistência em memória entre requisições e verificação do documento OpenAPI (`/openapi/v1.json`).
