# Tarefas: Catálogo de Filmes

## Fase 1 — Preparação
- [x] T001 Criar a solução `CatalogoFilmes.sln` e os quatro projetos
- [x] T002 Configurar as referências entre projetos (Application→Domain, Infrastructure→Domain, API→Application+Infrastructure)

## Fase 2 — Domínio
- [x] T003 Criar `ValidacaoDominioException` em Domain/Exceptions
- [x] T004 Criar a entidade `Filme` com validações e Id imutável
- [x] T005 Criar a interface `IFilmeRepository`

## Fase 3 — Infraestrutura
- [x] T006 Implementar `FilmeRepository` com `List<Filme>`, geração de Id e `lock`
- [x] T007 Implementar `ExisteDuplicado` ignorando maiúsculas/minúsculas e o Id informado

## Fase 4 — Aplicação
- [x] T008 Criar os DTOs `FilmeRequest` e `FilmeResponse`
- [x] T009 Criar as exceções `FilmeNaoEncontradoException` e `FilmeDuplicadoException`
- [x] T010 Criar `IFilmeService` e `FilmeService` (listar, obter, cadastrar, atualizar, excluir)

## Fase 5 — API
- [x] T011 Criar `FilmesController` com os cinco endpoints e códigos de sucesso
- [x] T012 Criar `TratamentoErrosMiddleware` (400, 404, 409, 500)
- [x] T013 Configurar `Program.cs`: Controllers, injeção de dependência (repositório Singleton) e OpenAPI

## Fase 6 — Finalização
- [x] T014 Criar `CatalogoFilmes.API.http` com requisições de exemplo
- [x] T015 Escrever o `README.md` com instruções de execução
- [ ] T016 Executar `dotnet build` e validar manualmente todos os cenários da especificação
