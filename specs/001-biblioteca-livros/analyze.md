# Consistency Analysis (`/speckit.analyze`)

**Feature**: `001-biblioteca-livros`  
**Date**: 2026-12-09  
**Artifacts Analyzed**:
- `.specify/memory/constitution.md`
- `specs/001-biblioteca-livros/spec.md`
- `specs/001-biblioteca-livros/plan.md`
- `specs/001-biblioteca-livros/tasks.md`

## 1. Matriz de Rastreabilidade

| Requisito / Regra | Spec | Plan | Tasks | Status |
| --- | --- | --- | --- | --- |
| Entidade `Livro` (5 atributos exatos) | Seção 2 | Seção 4.1 | T005 | Alinhado |
| CRUD completo (5 endpoints REST + status HTTP) | Seções 3 e 4 | Seções 4.4 e 5 | T010, T012 | Alinhado |
| `Titulo` e `Autor` obrigatórios e sem apenas espaços | RN-01, Clarify #1 | Seção 4.1 | T005 | Alinhado |
| `AnoPublicacao > 0` e `<= ano atual` | RN-02, Clarify #5 | Seção 4.1 | T005 | Alinhado |
| `Id` automático e imutável | RN-03, Clarify #2 | Seções 4.1, 4.2, 4.3 | T005, T007, T008 | Alinhado |
| Sem duplicidade `(Titulo, Autor)` case-insensitive (create e update) | RN-04 | Seções 4.2, 4.3 | T006, T007, T010 | Ajustado (ver Achado #1) |
| Erros `400`, `404`, `409` em `ProblemDetails` | RN-05, RN-06, RN-07, Clarify #6 | Seções 4.4, 5 | T011 | Alinhado |
| Listagem vazia retorna `200 OK` com `[]` | RN-08 | Seções 4.3, 4.4 | T010, T012 | Alinhado |
| 4 projetos DDD e regras de dependência | Constitution II | Seção 3 | T001, T002 | Alinhado |
| Persistência em memória (`List<Livro>`) Singleton + thread-safe | Constitution III, RN-09 | Seções 4.2, 4.4 | T007, T013 | Ajustado (ver Achado #1) |
| OpenAPI sem banco, EF, autenticação ou UI | Constitution I, VII | Seções 1, 4.4 | T003, T013 | Ajustado (ver Achado #2) |

## 2. Achados e Correções Aplicadas Antes da Implementação

### Achado #1 (Média — Concorrência TOCTOU na verificação de duplicidade)
- **Descrição**: No plano inicial, `LivroService` chamava `ExistePorTituloEAutor(...)` e em seguida `Adicionar(...)` ou `Atualizar(...)` em duas chamadas separadas ao repositório. Sob requisições simultâneas idênticas, poderia ocorrer condição de corrida (TOCTOU) entre a verificação e a escrita.
- **Correção**: Manter a verificação explícita na camada de aplicação (para clareza do caso de uso e aderência ao `ILivroRepository`) **e** reforçar a proteção atômica dentro do bloco `lock (_lock)` em `LivroRepository.Adicionar` e `LivroRepository.Atualizar`, lançando `LivroDuplicadoException` caso outro thread tenha inserido/atualizado o mesmo `(Titulo, Autor)` no intervalo.

### Achado #2 (Baixa — Middleware padrão de template ASP.NET Core)
- **Descrição**: O template padrão de Web API do .NET inclui `app.UseAuthorization()` e `app.UseHttpsRedirection()`, o que contraria a diretriz de não usar autenticação/autorização e gera redirecionamento indesejado em chamadas HTTP locais de teste (`http://localhost:5215`).
- **Correção**: Remover `app.UseAuthorization()` explicitamente no `Program.cs` e habilitar `app.MapOpenApi()` de forma direta sem exigir redirecionamento HTTPS em ambiente de desenvolvimento.

### Achado #3 (Baixa — Validação de modelo do `[ApiController]` vs Precedência de `404` no `PUT`)
- **Descrição**: Caso atributos `[Required]` fossem colocados em `AtualizarLivroRequest`, uma requisição `PUT /api/livros/999` com `Titulo` vazio retornaria `400` antes de verificar se o livro `999` existe.
- **Correção**: Manter as propriedades `Titulo` e `Autor` como `string?` nos DTOs de entrada, concentrando as regras de negócio de domínio na entidade `Livro` (DDD). Assim, JSON malformado ainda retorna `400`, enquanto payloads válidos respeitam a precedência `404 → 400 → 409` definida na etapa Clarify.

## 3. Conclusão da Análise

Todos os artefatos (`constitution.md`, `spec.md`, `plan.md` e `tasks.md`) estão consistentes, completos e livres de contradições. O projeto está aprovado para avançar para a etapa `/speckit.implement`.
