# Plano de Implementação: Catálogo de Filmes

**Especificação**: `specs/001-catalogo-filmes/spec.md`

## Contexto técnico
- **Linguagem/Plataforma**: C#, .NET 10, ASP.NET Core Web API com Controllers
- **Armazenamento**: `List<Filme>` em memória, sem banco de dados e sem Entity Framework
- **Documentação**: OpenAPI (`Microsoft.AspNetCore.OpenApi`)
- **Testes manuais**: arquivo `.http` com as requisições
- **Restrições**: sem autenticação e sem interface gráfica

## Verificação da constituição
| Princípio | Atendido por |
|---|---|
| Código simples | Uma entidade, um serviço, um repositório, um controller |
| Separação de responsabilidades | Quatro projetos com papéis distintos |
| DDD simplificado | Regras de validação dentro da entidade `Filme` |
| Repository Pattern | `IFilmeRepository` no Domain, `FilmeRepository` na Infrastructure |
| Injeção de dependência | Registro no `Program.cs` da API |
| Padronização HTTP | Middleware converte exceções em 400/404/409 |
| Escopo restrito | Nenhum item fora do enunciado |

## Estrutura da solução
```text
CatalogoFilmes.sln
├── CatalogoFilmes.Domain           (Entities/Filme, Interfaces/IFilmeRepository, Exceptions/ValidacaoDominioException)
├── CatalogoFilmes.Application      (DTOs, Services/FilmeService, Exceptions)
├── CatalogoFilmes.Infrastructure   (Repositories/FilmeRepository)
└── CatalogoFilmes.API              (Controllers/FilmesController, Middleware, Program.cs)
```

## Dependências entre projetos
| Projeto | Referencia |
|---|---|
| Domain | nenhum |
| Application | Domain |
| Infrastructure | Domain |
| API | Application, Infrastructure |

## Decisões de projeto
1. **Entidade rica**: `Filme` valida título, diretor e ano no construtor e em `Atualizar`; o Id só pode ser atribuído uma vez (`AtribuirId`).
2. **Repositório**: gera o Id sequencial ao adicionar; expõe `ExisteDuplicado(titulo, diretor, idIgnorado)` com `StringComparison.OrdinalIgnoreCase`.
3. **Serviço**: orquestra os casos de uso; lança `FilmeNaoEncontradoException` (404) e `FilmeDuplicadoException` (409); erros de validação vêm do domínio (400).
4. **Concorrência**: repositório registrado como Singleton; todas as operações usam `lock`.
5. **DTOs**: `FilmeRequest` (sem Id) e `FilmeResponse`; a entidade nunca é exposta.
6. **Tratamento de erros**: `TratamentoErrosMiddleware` converte exceções em `ProblemDetails` com o status correto.
7. **OpenAPI**: `AddOpenApi()` e `MapOpenApi()` em ambiente Development; `ProducesResponseType` nos endpoints.

## Mapeamento de retornos HTTP
| Situação | Exceção | Status |
|---|---|---|
| Dados inválidos | `ValidacaoDominioException` | 400 |
| Filme inexistente | `FilmeNaoEncontradoException` | 404 |
| Título + diretor duplicados | `FilmeDuplicadoException` | 409 |
| Sucesso GET / POST / PUT, DELETE | — | 200 / 201 / 204 |
