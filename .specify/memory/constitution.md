# Constituição do Projeto Catálogo de Filmes

## Princípios fundamentais

### I. Código simples
Preferir a solução mais simples que atenda ao requisito. Não adicionar abstrações, padrões ou bibliotecas sem necessidade comprovada. Evitar complexidade desnecessária.

### II. Separação de responsabilidades
A solução é dividida em quatro projetos: `CatalogoFilmes.Domain`, `CatalogoFilmes.Application`, `CatalogoFilmes.Infrastructure` e `CatalogoFilmes.API`. Cada classe pertence a uma única camada e tem uma única responsabilidade. Controllers não contêm regra de negócio.

### III. DDD simplificado
As regras de negócio vivem no domínio (entidade `Filme`). O domínio **não depende** de nenhuma outra camada. Application e Infrastructure dependem de Domain; a API usa Application e configura a implementação de Infrastructure.

### IV. Repository Pattern
O acesso a dados é feito exclusivamente por meio de `IFilmeRepository`, definida no Domain e implementada em Infrastructure. Application e API nunca acessam a coleção de dados diretamente.

### V. Injeção de dependência
Dependências são recebidas por construtor e registradas no container da API. O repositório em memória é registrado como Singleton e protege seus acessos com `lock`, para manter os dados entre requisições.

### VI. Validação de regras de negócio
Dados inválidos são rejeitados pelo domínio antes de qualquer alteração de estado. Regras de unicidade (título + diretor, sem diferenciar maiúsculas/minúsculas) são verificadas pela camada de aplicação usando o repositório.

### VII. Padronização HTTP
Respostas seguem o contrato: 200, 201, 204 para sucesso; 400 para dados inválidos; 404 para recurso inexistente; 409 para duplicidade. Erros retornam `ProblemDetails`. Requisições e respostas usam DTOs; a entidade de domínio nunca é exposta.

### VIII. Documentação
A API é documentada com OpenAPI. O `README.md` descreve como executar o projeto. Decisões ficam registradas nos documentos do Spec Kit.

### IX. Escopo restrito
Não implementar nada fora do escopo: sem banco de dados, Entity Framework, autenticação, interface gráfica, avaliações ou usuários.

## Governança
Esta constituição prevalece sobre as demais práticas do projeto. Alterações devem ser justificadas e documentadas. Toda implementação deve ser verificada contra estes princípios.

**Versão**: 1.0.0
