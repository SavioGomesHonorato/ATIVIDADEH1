# Biblioteca API — Spec-Driven Development (SDD)

API REST para gerenciamento de livros de uma biblioteca, desenvolvida em **C# / .NET 10** com **ASP.NET Core Web API (Controllers)** seguindo o fluxo completo de **Spec-Driven Development (SDD)** inspirado no **GitHub Spec Kit**.

## Tecnologias e Padrões Utilizados

- **.NET 10** (`net10.0`) e **ASP.NET Core Web API** com Controllers
- **DDD simplificado** em 4 projetos com dependências unidirecionais
- **Repository Pattern** com armazenamento em memória (`List<Livro>`) thread-safe (`Singleton`)
- **DTOs** de entrada e saída desacoplados da entidade de domínio
- **Injeção de Dependência** nativa do ASP.NET Core
- **Tratamento global de erros** com `IExceptionHandler` e `ProblemDetails` (RFC 9457)
- **OpenAPI** nativo (`Microsoft.AspNetCore.OpenApi`)
- **GitHub Spec Kit** (`.specify/` e `specs/001-biblioteca-livros/`)

> **Escopo:** sem banco de dados, sem Entity Framework Core, sem autenticação/autorização e sem interface gráfica. Os dados permanecem em memória entre requisições e são reiniciados ao reiniciar a aplicação.

---

## Arquitetura da Solução

```text
Biblioteca.sln
├── Biblioteca.Domain/          # Entidade Livro, regras de negócio, exceções e ILivroRepository
├── Biblioteca.Application/     # DTOs, ILivroService e LivroService (casos de uso)
├── Biblioteca.Infrastructure/  # LivroRepository em memória (List<Livro> + Lock)
└── Biblioteca.API/             # LivrosController, GlobalExceptionHandler, DI e OpenAPI
```

### Regras de Dependência entre Projetos

| Projeto | Responsabilidade | Referencia |
| --- | --- | --- |
| `Biblioteca.Domain` | Entidade `Livro`, invariantes de negócio, exceções e interface `ILivroRepository` | Nenhuma |
| `Biblioteca.Application` | Serviços (`ILivroService`, `LivroService`) e DTOs | `Biblioteca.Domain` |
| `Biblioteca.Infrastructure` | Implementação `LivroRepository` com `List<Livro>` em memória | `Biblioteca.Domain` |
| `Biblioteca.API` | `LivrosController`, OpenAPI, `GlobalExceptionHandler` e composição de DI | `Biblioteca.Application`, `Biblioteca.Infrastructure` |

---

## Documentação do Processo SDD

Todos os artefatos produzidos antes e durante o desenvolvimento estão versionados no repositório:

- **Constituição do projeto:** [`.specify/memory/constitution.md`](.specify/memory/constitution.md)
- **Especificação e decisões do Clarify:** [`specs/001-biblioteca-livros/spec.md`](specs/001-biblioteca-livros/spec.md)
- **Plano técnico e arquitetural:** [`specs/001-biblioteca-livros/plan.md`](specs/001-biblioteca-livros/plan.md)
- **Lista de tarefas:** [`specs/001-biblioteca-livros/tasks.md`](specs/001-biblioteca-livros/tasks.md)
- **Análise de consistência:** [`specs/001-biblioteca-livros/analyze.md`](specs/001-biblioteca-livros/analyze.md)
- **Respostas teóricas e relato final:** [`respostas.md`](respostas.md)

---

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (ou superior compatível com runtime `net10.0`)
- Git

---

## Como Compilar e Executar

Na raiz do repositório:

```bash
# Compilar toda a solução
dotnet build

# Executar a API
dotnet run --project Biblioteca.API
```

Por padrão, em ambiente de desenvolvimento (`launchSettings.json`), a API escuta em:

- **HTTP:** `http://localhost:5215`
- **Documento OpenAPI:** `http://localhost:5215/openapi/v1.json`

Também está disponível o arquivo [`Biblioteca.API/Biblioteca.API.http`](Biblioteca.API/Biblioteca.API.http) com requisições prontas para testes no Visual Studio ou VS Code.

---

## Endpoints e Regras de Negócio

### Endpoints

| Método | Endpoint | Sucesso | Erros possíveis |
| --- | --- | --- | --- |
| `GET` | `/api/livros` | `200 OK` (retorna `[]` se vazio) | — |
| `GET` | `/api/livros/{id}` | `200 OK` | `404 Not Found` |
| `POST` | `/api/livros` | `201 Created` (com header `Location`) | `400 Bad Request`, `409 Conflict` |
| `PUT` | `/api/livros/{id}` | `204 No Content` | `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| `DELETE` | `/api/livros/{id}` | `204 No Content` | `404 Not Found` |

### Regras de Negócio Aplicadas

- `Titulo` e `Autor` são obrigatórios e não podem conter apenas espaços em branco (espaços nas extremidades são normalizados com `Trim()`).
- `AnoPublicacao` deve ser maior que zero (`> 0`) e não superior ao ano atual.
- `Id` é gerado automaticamente de forma sequencial e não pode ser alterado.
- Não é permitido cadastrar ou atualizar outro livro com o mesmo par (`Titulo`, `Autor`), ignorando maiúsculas e minúsculas.
- Atualizar o próprio livro mantendo seu título e autor (alterando disponibilidade ou ano, por exemplo) é permitido.
- Consulta, atualização ou exclusão de livro inexistente retorna `404 Not Found`.
- Dados inválidos retornam `400 Bad Request` e duplicidade retorna `409 Conflict`, ambos em formato `ProblemDetails`.

### Exemplos rápidos (`curl`)

```bash
# 1. Listar livros (vazio inicialmente -> 200 OK com [])
curl -i http://localhost:5215/api/livros

# 2. Cadastrar livro (201 Created)
curl -i -X POST http://localhost:5215/api/livros \
  -H "Content-Type: application/json" \
  -d "{\"titulo\":\"Dom Casmurro\",\"autor\":\"Machado de Assis\",\"anoPublicacao\":1899,\"disponivel\":true}"

# 3. Consultar livro por ID (200 OK)
curl -i http://localhost:5215/api/livros/1

# 4. Atualizar livro (204 No Content)
curl -i -X PUT http://localhost:5215/api/livros/1 \
  -H "Content-Type: application/json" \
  -d "{\"titulo\":\"Dom Casmurro\",\"autor\":\"Machado de Assis\",\"anoPublicacao\":1899,\"disponivel\":false}"

# 5. Excluir livro (204 No Content)
curl -i -X DELETE http://localhost:5215/api/livros/1

# 6. Consultar especificação OpenAPI
curl -i http://localhost:5215/openapi/v1.json
```
