# Especificação: Gerenciamento de Catálogo de Filmes

**Funcionalidade**: API REST para gerenciar os filmes de um catálogo
**Status**: Aprovada

## Histórias de usuário

### História 1 — Cadastrar filme (P1)
Como gestor do catálogo, quero cadastrar um filme para que ele passe a fazer parte do catálogo.

**Critérios de aceitação**
1. **Dado** dados válidos, **quando** cadastro um filme, **então** recebo 201 Created com o filme criado e um Id gerado automaticamente.
2. **Dado** título ou diretor vazio, nulo ou só com espaços, **quando** cadastro, **então** recebo 400.
3. **Dado** ano de lançamento ≤ 0 ou maior que o ano atual, **quando** cadastro, **então** recebo 400.
4. **Dado** que já existe filme com o mesmo título e diretor (ignorando maiúsculas/minúsculas), **quando** cadastro, **então** recebo 409.

### História 2 — Listar e consultar filmes (P1)
Como gestor do catálogo, quero listar todos os filmes e consultar um filme pelo identificador.

**Critérios de aceitação**
1. **Dado** filmes cadastrados, **quando** listo, **então** recebo 200 com todos os filmes.
2. **Dado** nenhum filme cadastrado, **quando** listo, **então** recebo 200 com lista vazia.
3. **Dado** um Id existente, **quando** consulto, **então** recebo 200 com o filme.
4. **Dado** um Id inexistente, **quando** consulto, **então** recebo 404.

### História 3 — Atualizar filme (P2)
Como gestor do catálogo, quero atualizar os dados de um filme.

**Critérios de aceitação**
1. **Dado** um Id existente e dados válidos, **quando** atualizo, **então** recebo 204 e os dados são alterados; o Id permanece o mesmo.
2. **Dado** um Id inexistente, **quando** atualizo, **então** recebo 404.
3. **Dado** dados inválidos, **quando** atualizo, **então** recebo 400 e o filme não é alterado.
4. **Dado** que outro filme já possui o mesmo título e diretor (ignorando maiúsculas/minúsculas), **quando** atualizo, **então** recebo 409.
5. **Dado** que mantenho o título e o diretor do próprio filme, **quando** atualizo, **então** não há conflito de duplicidade consigo mesmo (204).

### História 4 — Excluir filme (P2)
Como gestor do catálogo, quero excluir um filme.

**Critérios de aceitação**
1. **Dado** um Id existente, **quando** excluo, **então** recebo 204 e o filme deixa de existir.
2. **Dado** um Id inexistente, **quando** excluo, **então** recebo 404.

## Requisitos funcionais
- **RF-01**: cadastrar, listar, consultar por identificador, atualizar e excluir filmes.
- **RF-02**: título e diretor são obrigatórios e não podem conter apenas espaços.
- **RF-03**: o ano de lançamento deve ser maior que zero e não superior ao ano atual.
- **RF-04**: o Id é gerado automaticamente e não pode ser alterado.
- **RF-05**: não permitir filmes com o mesmo título e diretor, ignorando maiúsculas/minúsculas, inclusive na atualização de outro filme.
- **RF-06**: consulta, atualização ou exclusão de filme inexistente retornam 404.
- **RF-07**: dados inválidos retornam 400; duplicidade retorna 409.
- **RF-08**: listagem sem registros retorna 200 com lista vazia.
- **RF-09**: os dados permanecem entre requisições e podem ser perdidos ao reiniciar a aplicação.

## Entidade Filme
| Atributo | Tipo | Descrição |
|---|---|---|
| Id | int | Identificador único, gerado automaticamente, imutável |
| Titulo | string | Título do filme (obrigatório) |
| Diretor | string | Nome do diretor (obrigatório) |
| AnoLancamento | int | Ano de lançamento |
| Disponivel | bool | Indicador de disponibilidade |

## Endpoints
| Método | Endpoint | Sucesso |
|---|---|---|
| GET | /api/filmes | 200 OK |
| GET | /api/filmes/{id} | 200 OK |
| POST | /api/filmes | 201 Created |
| PUT | /api/filmes/{id} | 204 No Content |
| DELETE | /api/filmes/{id} | 204 No Content |

## Casos de borda
- Título ou diretor com espaços nas pontas: são aparados (trim) antes de validar e comparar.
- Corpo do POST/PUT com campo `id`: é ignorado; o Id nunca é recebido do cliente.
- Campos ausentes no corpo: tratados como inválidos (400); `Disponivel` ausente assume `false`.
- Exclusão de um filme: o Id excluído não é reutilizado.

## Fora do escopo
Avaliações, usuários, autenticação, banco de dados, Entity Framework e interface gráfica.

## Critérios de sucesso
- Todos os cenários de aceitação acima se comportam conforme descrito.
- A arquitetura respeita a constituição (Domain sem dependências).

## Clarificações (etapa Clarify)
- **P:** Como é determinado o "ano atual"? **R:** Pelo relógio do servidor (`DateTime.Now.Year`).
- **P:** Espaços nas pontas contam na comparação de duplicidade? **R:** Não; os valores são aparados antes de validar e comparar.
- **P:** A lista é ordenada? **R:** Retorna na ordem de cadastro (por Id crescente).
- **P:** Ids excluídos são reaproveitados? **R:** Não.
- **P:** Qual validação tem precedência no PUT? **R:** 404 (filme inexistente), depois 400 (dados inválidos), depois 409 (duplicidade).
