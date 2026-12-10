# Feature Specification: API de Gerenciamento de Livros da Biblioteca

**Feature Branch**: `001-biblioteca-livros`  
**Created**: 2026-12-09  
**Status**: Implemented & Validated  

## 1. Contexto e Objetivo

Uma biblioteca deseja gerenciar os livros disponíveis em seu acervo por meio de uma API REST simples e confiável. O sistema deve contemplar uma única entidade de negócio (`Livro`), oferecendo operações completas de cadastro, listagem, consulta individual, atualização e exclusão, mantendo os dados em memória durante a execução da aplicação.

## 2. Entidade e Modelo Conceitual

### Entidade `Livro`

| Atributo | Tipo | Descrição |
| --- | --- | --- |
| `Id` | `int` | Identificador único gerado automaticamente e imutável |
| `Titulo` | `string` | Título do livro (obrigatório, não pode conter apenas espaços) |
| `Autor` | `string` | Nome do autor (obrigatório, não pode conter apenas espaços) |
| `AnoPublicacao` | `int` | Ano de publicação (maior que zero e não superior ao ano atual) |
| `Disponivel` | `bool` | Indicador de disponibilidade do livro no acervo |

## 3. Histórias de Usuário e Critérios de Aceitação

### US-01 — Cadastrar Livro
**Como** bibliotecário  
**Quero** cadastrar um novo livro informando título, autor, ano de publicação e disponibilidade  
**Para** mantê-lo registrado no acervo da biblioteca.

**Critérios de Aceitação:**
- Ao enviar dados válidos para `POST /api/livros`, o sistema gera um `Id` automaticamente e retorna `201 Created` com os dados do livro cadastrado e cabeçalho `Location`.
- Ao enviar `Titulo` ou `Autor` ausente, vazio ou composto apenas por espaços, retorna `400 Bad Request`.
- Ao enviar `AnoPublicacao <= 0` ou maior que o ano atual, retorna `400 Bad Request`.
- Ao tentar cadastrar livro com o mesmo `Titulo` e `Autor` de um livro já existente (ignorando maiúsculas e minúsculas), retorna `409 Conflict`.

### US-02 — Listar Livros
**Como** bibliotecário  
**Quero** listar todos os livros cadastrados no acervo  
**Para** visualizar o catálogo completo da biblioteca.

**Critérios de Aceitação:**
- Ao chamar `GET /api/livros` com registros existentes, retorna `200 OK` com a coleção de livros.
- Ao chamar `GET /api/livros` sem nenhum livro cadastrado, retorna `200 OK` com uma lista vazia (`[]`).

### US-03 — Consultar Livro por Identificador
**Como** bibliotecário  
**Quero** consultar um livro específico pelo seu `Id`  
**Para** verificar seus detalhes e disponibilidade.

**Critérios de Aceitação:**
- Ao chamar `GET /api/livros/{id}` com um `Id` existente, retorna `200 OK` com os dados do livro.
- Ao chamar `GET /api/livros/{id}` com um `Id` inexistente, retorna `404 Not Found`.

### US-04 — Atualizar Livro
**Como** bibliotecário  
**Quero** atualizar os dados de um livro existente  
**Para** corrigir informações ou alterar sua disponibilidade no acervo.

**Critérios de Aceitação:**
- Ao enviar dados válidos para `PUT /api/livros/{id}` de um livro existente, atualiza o registro preservando seu `Id` original e retorna `204 No Content`.
- Ao tentar atualizar um livro inexistente, retorna `404 Not Found`.
- Ao enviar dados inválidos (`Titulo`, `Autor` ou `AnoPublicacao`), retorna `400 Bad Request`.
- Ao atualizar um livro definindo `Titulo` e `Autor` iguais aos de **outro** livro existente (ignorando maiúsculas e minúsculas), retorna `409 Conflict`.
- Atualizar um livro mantendo seu próprio `Titulo` e `Autor` (por exemplo, alterando apenas `Disponivel` ou `AnoPublicacao`) deve ser permitido e retornar `204 No Content`.

### US-05 — Excluir Livro
**Como** bibliotecário  
**Quero** excluir um livro do acervo pelo seu `Id`  
**Para** remover exemplares que não pertencem mais à biblioteca.

**Critérios de Aceitação:**
- Ao chamar `DELETE /api/livros/{id}` para um livro existente, remove o registro da memória e retorna `204 No Content`.
- Ao chamar `DELETE /api/livros/{id}` para um `Id` inexistente, retorna `404 Not Found`.

## 4. Requisitos Funcionais

- **RF-01**: Cadastrar livro (`POST /api/livros` → `201 Created`).
- **RF-02**: Listar todos os livros (`GET /api/livros` → `200 OK`).
- **RF-03**: Consultar livro por identificador (`GET /api/livros/{id}` → `200 OK`).
- **RF-04**: Atualizar livro existente (`PUT /api/livros/{id}` → `204 No Content`).
- **RF-05**: Excluir livro existente (`DELETE /api/livros/{id}` → `204 No Content`).

## 5. Regras de Negócio

- **RN-01**: `Titulo` e `Autor` são obrigatórios e não podem ser nulos, vazios ou conter apenas espaços em branco.
- **RN-02**: `AnoPublicacao` deve ser estritamente maior que zero (`> 0`) e menor ou igual ao ano atual (`<= ano atual`).
- **RN-03**: `Id` deve ser gerado automaticamente pelo sistema e não pode ser alterado após a criação.
- **RN-04**: Não são permitidos dois livros com o mesmo par (`Titulo`, `Autor`), ignorando diferenças entre maiúsculas e minúsculas, tanto no cadastro quanto na atualização de outro livro.
- **RN-05**: Consulta, atualização ou exclusão de livro inexistente deve retornar `HTTP 404 Not Found`.
- **RN-06**: Dados inválidos devem retornar `HTTP 400 Bad Request`.
- **RN-07**: Violação de unicidade (duplicidade de título e autor) deve retornar `HTTP 409 Conflict`.
- **RN-08**: A listagem sem registros cadastrados deve retornar `HTTP 200 OK` com lista vazia (`[]`).
- **RN-09**: Os dados devem permanecer entre requisições enquanto a aplicação estiver em execução, podendo ser perdidos ao reiniciar a aplicação.

## 6. Fora de Escopo

- Empréstimos, devoluções ou reservas de livros.
- Cadastro de usuários, leitores ou bibliotecários.
- Autenticação, autorização ou controle de acesso.
- Banco de dados relacional/NoSQL ou Entity Framework Core.
- Interface gráfica (frontend).

## 7. Clarifications (`/speckit.clarify`)

As ambiguidades identificadas na especificação inicial foram resolvidas abaixo e incorporadas ao contrato da API:

1. **Normalização de espaços em `Titulo` e `Autor`**:
   - Strings compostas apenas por espaços (ex.: `"   "`) são rejeitadas com `400 Bad Request`.
   - Para strings válidas, espaços extras nas extremidades são removidos com `Trim()` antes de armazenar e comparar duplicidade, evitando que `"Dom Casmurro"` e `"  dom casmurro  "` sejam aceitos como livros distintos.
2. **Geração e imutabilidade do `Id`**:
   - O `Id` é gerado sequencialmente pelo repositório em memória a partir de `1` (`1, 2, 3, ...`), sem reutilização de IDs excluídos durante a execução da aplicação.
   - Os DTOs de entrada (`CriarLivroRequest` e `AtualizarLivroRequest`) não possuem campo `Id`, garantindo que o identificador nunca possa ser informado ou alterado pelo cliente.
3. **Valor padrão de `Disponivel` no cadastro (`POST /api/livros`)**:
   - O campo `Disponivel` aceita `true` ou `false`. Caso não seja enviado no payload JSON de criação, assume o valor padrão `true` (livro disponível ao ingressar no acervo).
4. **Precedência entre `404 Not Found` e validação na atualização (`PUT /api/livros/{id}`)**:
   - Para payloads estruturalmente válidos (JSON válido), o serviço verifica primeiro se o livro existe pelo `id` informado (retornando `404 Not Found` caso não exista), depois valida as regras de negócio de domínio (`400 Bad Request`) e, por fim, verifica duplicidade contra outros registros (`409 Conflict`).
   - Payloads malformados ou com corpo ausente retornam `400 Bad Request` automaticamente pelo pipeline do ASP.NET Core.
5. **Comparação de `AnoPublicacao` com o ano atual**:
   - Utiliza o ano corrente do relógio local da aplicação (`DateTime.Now.Year`), rejeitando qualquer valor `<= 0` ou `> anoAtual` com `400 Bad Request`.
6. **Formato de respostas de erro e ordenação na listagem**:
   - Erros (`400`, `404`, `409`) retornam `ProblemDetails` (`application/problem+json`) contendo `title`, `status` e `detail`.
   - A listagem `GET /api/livros` retorna os livros ordenados de forma determinística por `Id` crescente.

