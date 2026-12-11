# Catálogo de Filmes — API REST

API REST em **.NET 10** para gerenciar filmes de um catálogo, com DDD simplificado, Repository Pattern (lista em memória), DTOs e injeção de dependência. Desenvolvida com **GitHub Spec Kit** (documentos em `.specify/` e `specs/`).

## Arquitetura

| Projeto | Responsabilidade | Depende de |
|---|---|---|
| `CatalogoFilmes.Domain` | Entidade `Filme`, regras de negócio, `IFilmeRepository` | — |
| `CatalogoFilmes.Application` | Serviços, DTOs, casos de uso | Domain |
| `CatalogoFilmes.Infrastructure` | `FilmeRepository` (lista em memória) | Domain |
| `CatalogoFilmes.API` | Controllers, DI, OpenAPI | Application, Infrastructure |

## Como executar

Pré-requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet build
dotnet run --project CatalogoFilmes.API
```

A API sobe em `http://localhost:5080`. O documento OpenAPI fica em `http://localhost:5080/openapi/v1.json` (ambiente Development). Exemplos de requisições em `CatalogoFilmes.API/CatalogoFilmes.API.http`.

## Endpoints

| Método | Endpoint | Sucesso | Erros |
|---|---|---|---|
| GET | `/api/filmes` | 200 (lista, possivelmente vazia) | — |
| GET | `/api/filmes/{id}` | 200 | 404 |
| POST | `/api/filmes` | 201 | 400, 409 |
| PUT | `/api/filmes/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/filmes/{id}` | 204 | 404 |

## Regras de negócio

- Título e diretor obrigatórios (sem apenas espaços).
- Ano de lançamento > 0 e ≤ ano atual.
- Id gerado automaticamente e imutável.
- Não permite título + diretor repetidos (sem diferenciar maiúsculas/minúsculas), inclusive no PUT.
- Os dados ficam em memória: persistem entre requisições, mas são perdidos ao reiniciar.
