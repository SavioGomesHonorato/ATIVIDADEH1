# Respostas das Questões Teóricas — Spec-Driven Development (SDD)

**Disciplina / Curso:** Sistemas de Informação  
**Tema:** Spec-Driven Development (SDD) com GitHub Spec Kit, C#, .NET 10 e ASP.NET Core Web API  

---

## Questão 1 — Conceitos de SDD

### O que é Spec-Driven Development (SDD)?

**Spec-Driven Development (SDD)** — ou desenvolvimento orientado por especificações — é uma abordagem de engenharia de software voltada ao trabalho assistido por inteligência artificial na qual **a especificação estruturada se torna o artefato central e a fonte de verdade do projeto**, precedendo qualquer geração de código. Em vez de pedir diretamente à IA que escreva classes ou endpoints a partir de instruções soltas, o desenvolvedor formaliza princípios arquiteturais, requisitos funcionais, regras de negócio, critérios de aceitação, plano técnico e lista de tarefas em documentos versionados no próprio repositório.

### Principais características

- **Especificação como artefato vivo e versionado:** documentos como `constitution.md`, `spec.md`, `plan.md` e `tasks.md` evoluem junto com o código no Git e orientam cada decisão técnica.
- **Separação clara entre "o quê" e "como":** primeiro define-se o problema de negócio, histórias de usuário e critérios de aceitação (sem amarrar a tecnologia); somente depois elabora-se o desenho técnico e a decomposição em tarefas.
- **Refinamento explícito de ambiguidades:** antes da codificação, dúvidas e casos de borda são esclarecidos e registrados na especificação, reduzindo suposições implícitas por parte do modelo de IA.
- **Execução rastreável e validável:** cada tarefa implementada pode ser auditada diretamente contra os critérios de aceitação e os princípios arquiteturais previamente acordados.

### Diferenças em relação ao desenvolvimento apenas com prompts (prompt-driven / *vibe coding*)

| Aspecto | Apenas prompts enviados à IA | Spec-Driven Development (SDD) |
| --- | --- | --- |
| **Contexto** | Efêmero, disperso no histórico de chat e sujeito a perda de memória entre sessões. | Persistente, estruturado e versionado no repositório Git. |
| **Controle de escopo** | Alta chance de *scope creep* (IA inventa recursos, bibliotecas ou abstrações não solicitadas). | Escopo e restrições ("fora de escopo") ficam explícitos na constituição e na especificação. |
| **Consistência arquitetural** | O código tende a misturar camadas e regras de negócio conforme o projeto cresce. | Arquitetura, dependências entre projetos e padrões são validados antes da escrita de código. |
| **Previsibilidade e revisão** | O desenvolvedor só descobre erros de entendimento depois que o código já foi gerado. | Inconsistências são corrigidas nos documentos antes de gerar código, reduzindo retrabalho. |

### Duas vantagens do SDD

1. **Redução drástica de retrabalho e alucinações arquiteturais:** ao esclarecer regras de negócio, casos de erro e fronteiras de camadas antes da codificação, evita-se que a IA tome decisões arbitrárias ou adicione dependências fora do escopo (como banco de dados ou autenticação quando não solicitados).
2. **Rastreabilidade e manutenibilidade em equipe:** qualquer integrante (ou nova sessão de IA) consegue entender rapidamente *por que* o sistema foi construído daquela forma consultando os documentos em `.specify/` e `specs/`, facilitando auditorias, revisões e evoluções futuras.

---

## Questão 2 — GitHub Spec Kit

### Finalidade de cada etapa

1. **`Constitution` (`/speckit.constitution`):** estabelece a "constituição" do projeto em `.specify/memory/constitution.md`, reunindo os princípios inegociáveis de engenharia, padrões arquiteturais (como DDD, Repository Pattern, DI e padronização HTTP), restrições de escopo e critérios de qualidade que governam todas as etapas seguintes.
2. **`Specify` (`/speckit.specify`):** produz o documento `spec.md`, focado em **o que** o sistema deve fazer e **por quê**. Descreve o domínio do problema, entidades conceituais, histórias de usuário, requisitos funcionais, regras de negócio, critérios de aceitação e o que está explicitamente fora de escopo. (Na sequência, a etapa complementar `Clarify` resolve ambiguidades diretamente nesse documento.)
3. **`Plan` (`/speckit.plan`):** gera o documento `plan.md`, traduzindo a especificação funcional em **como** o sistema será construído tecnicamente. Define a stack (`.NET 10`, Controllers, OpenAPI), a estrutura de projetos e suas dependências, o desenho das classes por camada, os contratos HTTP, o tratamento de erros e a estratégia de testes.
4. **`Tasks` (`/speckit.tasks`):** cria o checklist `tasks.md`, decompondo o plano técnico em tarefas granulares, objetivas e ordenadas por dependência (do setup da solução até a validação final). (Complementada por `Analyze`, que verifica consistência entre todos os documentos.)
5. **`Implement` (`/speckit.implement`):** executa a geração e integração do código-fonte seguindo estritamente a ordem definida em `tasks.md` e respeitando `constitution.md`, `spec.md` e `plan.md`, culminando na revisão e validação do software funcionando.

### Por que é importante definir princípios, requisitos e planejamento antes da geração do código?

Modelos de IA tendem a preencher lacunas com suposições genéricas quando recebem pedidos amplos diretamente na etapa de código. Definir princípios (`Constitution`), requisitos (`Specify`) e planejamento (`Plan`) previamente:

- **Estabiliza o espaço de decisão:** fixa restrições arquiteturais e regras de negócio antes que uma única linha de código exista.
- **Torna o custo de correção muito menor:** ajustar um parágrafo em `spec.md` ou `plan.md` leva segundos, enquanto refatorar classes acopladas entre múltiplos projetos após a implementação é caro e propenso a regressões.
- **Permite revisão humana objetiva:** o desenvolvedor atua como engenheiro e arquiteto, aprovando requisitos e dependências entre camadas antes de delegar a escrita mecânica do código à IA.

---

## Questão 3 — Arquitetura de Software

### Responsabilidades das camadas

1. **Domínio (`Biblioteca.Domain`):** é o coração do software. Contém a entidade de negócio (`Livro`), suas invariantes e regras de validação intrínsecas (como título e autor obrigatórios sem apenas espaços, faixa válida do ano de publicação e imutabilidade do `Id`), exceções semânticas de domínio e o contrato abstrato do repositório (`ILivroRepository`). **Não depende de nenhuma outra camada nem de frameworks externos.**
2. **Aplicação (`Biblioteca.Application`):** orquestra os casos de uso do sistema (`LivroService` / `ILivroService`) e define os contratos de entrada e saída por meio de **DTOs** (`CriarLivroRequest`, `AtualizarLivroRequest`, `LivroResponse`). Coordena a entidade de domínio com o repositório (por exemplo, validando duplicidade de título e autor antes de persistir) e depende exclusivamente de `Biblioteca.Domain`.
3. **Infraestrutura (`Biblioteca.Infrastructure`):** concentra os detalhes técnicos de persistência e integração externa. Neste projeto, implementa `ILivroRepository` na classe `LivroRepository`, gerenciando a lista em memória (`List<Livro>`), geração sequencial de `Id` e proteção contra acessos concorrentes. Depende exclusivamente de `Biblioteca.Domain` (inversão de dependência).
4. **Apresentação / API (`Biblioteca.API`):** é a porta de entrada HTTP da aplicação. Contém os `Controllers` (`LivrosController`), configuração de rotas, mapeamento de exceções de domínio para códigos HTTP padronizados (`ProblemDetails`), configuração de OpenAPI e o *Composition Root* de injeção de dependência (`Program.cs`). Consome `Biblioteca.Application` nos Controllers e referencia `Biblioteca.Infrastructure` apenas para registrar a implementação concreta no container de DI.

### Como o SDD ajuda a IA a respeitar essa arquitetura e o Repository Pattern?

Sem especificações formais, é comum que a IA coloque a `List<Livro>` diretamente dentro do Controller, injete a classe concreta `LivroRepository` no serviço, ou exponha a entidade de domínio diretamente nas respostas HTTP. O SDD impede esses desvios de três formas complementares:

- **Regras explícitas na `Constitution`:** proíbe violações de dependência (por exemplo, o domínio depender da infraestrutura ou o Controller acessar o repositório diretamente) e exige o uso de DTOs e injeção de dependência.
- **Mapa de projetos e contratos no `Plan`:** define previamente exatamente em qual projeto reside `ILivroRepository` (`Biblioteca.Domain`) e em qual reside `LivroRepository` (`Biblioteca.Infrastructure`), garantindo a aplicação correta da Inversão de Dependência (DIP) do Repository Pattern.
- **Execução orientada por camadas nas `Tasks` e checada no `Analyze`:** ao implementar uma camada por vez (Domínio → Infraestrutura → Aplicação → API), verifica-se que cada `.csproj` possui apenas as referências permitidas antes de avançar para a próxima etapa.

---

## Relato Final — Experiência Prática com SDD

### Dificuldades encontradas

1. **Condição de corrida (TOCTOU) na verificação de duplicidade em memória:** como o repositório é registrado como `Singleton` para manter os dados entre requisições HTTP, verificar duplicidade com `ExistePorTituloEAutor` em uma chamada e inserir/atualizar em outra poderia permitir que duas requisições simultâneas idênticas cadastrassem o mesmo livro.
2. **Risco de mutação parcial em memória durante atualizações com erro:** em repositórios em memória baseados em `List<Livro>`, retornar a referência direta do objeto armazenado faria com que alterações feitas na entidade antes de detectar duplicidade (`409 Conflict`) permanecessem refletidas na lista mesmo após a exceção.
3. **Precedência entre validação automática do `[ApiController]` e `404 Not Found` no `PUT`:** se atributos `[Required]` fossem usados nos DTOs, uma requisição `PUT /api/livros/999` (livro inexistente) com campos vazios retornaria `400` antes de chegar ao serviço para verificar a existência do registro.
4. **Middlewares padrão do template ASP.NET Core:** templates padrão de Web API incluem `app.UseAuthorization()` e `app.UseHttpsRedirection()`, que fogem ao escopo sem autenticação e geram redirecionamentos/avisos desnecessários durante testes locais via HTTP.

### Correções realizadas no código e no planejamento

- **Detecção antecipada na etapa `/speckit.analyze`:** os pontos acima foram identificados antes mesmo de finalizar o código e incorporados em `specs/001-biblioteca-livros/analyze.md` e `plan.md`.
- **Proteção atômica e snapshots no `LivroRepository`:** o repositório passou a utilizar `Lock` (`System.Threading.Lock`) em todas as operações, retornar clones (`Livro.Reconstituir(...)`) nas leituras para evitar mutação externa acidental, e reforçar a verificação de unicidade dentro do mesmo bloco `lock` em `Adicionar` e `Atualizar` (validado posteriormente com um teste de 10 requisições `POST` simultâneas idênticas, resultando em exatamente 1 `201 Created` e 9 `409 Conflict`).
- **Centralização das invariantes no domínio:** as validações de título, autor e ano de publicação foram concentradas na entidade `Livro` (com normalização via `Trim()`), mantendo os DTOs desacoplados e garantindo a precedência `404 → 400 → 409` nas atualizações.
- **Pipeline HTTP enxuto no `Program.cs`:** remoção de `app.UseAuthorization()`, adição de `GlobalExceptionHandler` com `ProblemDetails` (`400`, `404` e `409`) e configuração direta de `AddOpenApi()` / `MapOpenApi()`.

### Utilizaria SDD em projetos futuros?

**Sim, com certeza.** A experiência mostrou que investir tempo inicial na `Constitution`, na especificação (`spec.md`), no esclarecimento de ambiguidades (`Clarify`), no planejamento técnico (`plan.md`) e na análise de consistência (`Analyze`) reduz drasticamente erros sutis durante a implementação. Para projetos de médio e grande porte — ou qualquer sistema com regras de negócio bem definidas e múltiplas camadas arquiteturais — o SDD traz previsibilidade, facilita o trabalho em equipe e eleva a qualidade do código gerado com apoio de IA. Apenas em protótipos descartáveis muito pequenos o nível completo de cerimônia poderia ser simplificado, mantendo ainda assim uma especificação enxuta antes de gerar código.
