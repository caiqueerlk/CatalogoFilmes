# Atividade SDD — Respostas

**Curso:** Sistemas de Informação
**Aluno(s):** Caíque dos Santos Rosa — **RA:** 10876353650

---

## Questão 1 — Conceitos de SDD

**O que é.** Spec-Driven Development (Desenvolvimento Orientado por Especificações) é uma abordagem em que a *especificação* do sistema (requisitos, regras de negócio, critérios de aceitação e decisões técnicas) é o artefato central do projeto. O código deixa de ser o ponto de partida e passa a ser uma consequência da especificação: primeiro se define o que deve ser feito e como, e só depois a IA gera a implementação com base nesses documentos.

**Principais características:**

- A especificação é escrita antes do código e funciona como fonte da verdade.
- O desenvolvimento acontece em etapas encadeadas (princípios, requisitos, plano, tarefas, implementação), e cada etapa gera um documento versionado no repositório.
- O humano revisa e corrige cada documento antes de avançar; a IA executa, mas não decide sozinha.
- As decisões ficam registradas e podem ser rastreadas e reproduzidas.

**Diferença em relação a usar apenas prompts.** Quando se usa só prompts soltos, cada pedido é isolado: a IA preenche as lacunas com suposições, o contexto se perde entre uma conversa e outra, as decisões ficam implícitas e o resultado é difícil de reproduzir ou auditar. No SDD, o contexto está escrito em documentos que a IA consulta em todas as etapas, então o resultado é mais previsível e consistente com o que foi combinado.

**Duas vantagens do SDD:**

1. **Menos ambiguidade e retrabalho.** Corrigir um requisito errado na especificação é muito mais barato do que corrigir código já gerado e espalhado por várias classes.
2. **Rastreabilidade e documentação.** O histórico de especificação, plano e tarefas documenta por que o sistema é como é, facilitando manutenção, revisão e trabalho em equipe.

---

## Questão 2 — GitHub Spec Kit

| Etapa | Finalidade |
|---|---|
| **Constitution** | Define os princípios inegociáveis do projeto (arquitetura, padrões de código, qualidade, limites de escopo). Fica em `constitution.md` e guia todas as etapas seguintes. |
| **Specify** | Descreve **o quê** e **por quê**: requisitos funcionais, histórias de usuário, regras de negócio e critérios de aceitação, sem entrar em tecnologia. |
| **Plan** | Define **como** será feito: tecnologias, estrutura de projetos, dependências entre camadas, tratamento de erros e demais decisões técnicas. |
| **Tasks** | Quebra o plano em tarefas pequenas, ordenadas e verificáveis (criar solução, entidade, repositório, serviço, controller etc.). |
| **Implement** | A IA executa as tarefas e gera o código, seguindo a constituição, a especificação e o plano, enquanto o humano acompanha e revisa. |

O Spec Kit também oferece etapas de apoio: **Clarify** (resolve ambiguidades da especificação antes do plano) e **Analyze** (verifica inconsistências entre constituição, especificação, plano e tarefas).

**Por que definir tudo antes de gerar o código?** Porque a IA, sem orientação, "chuta" o que não foi dito: escolhe uma arquitetura qualquer, ignora regras de negócio ou inventa funcionalidades fora do escopo. Definir princípios, requisitos e planejamento antes:

- alinha a IA e o desenvolvedor sobre o que será construído;
- reduz retrabalho, já que erros são corrigidos nos documentos (barato) e não no código (caro);
- garante que o código siga os padrões do projeto;
- permite revisar e validar as decisões antes de gastar tempo com a implementação.

---

## Questão 3 — Arquitetura de software

**Responsabilidades de cada camada:**

- **Domain (domínio):** contém o núcleo do negócio: a entidade `Filme`, suas regras de negócio e a interface `IFilmeRepository`. Não depende de nenhuma outra camada nem de frameworks.
- **Application (aplicação):** contém os casos de uso, os serviços e os DTOs. Orquestra as operações (cadastrar, listar, atualizar, excluir), aplica a regra de duplicidade usando o repositório e converte entre DTOs e entidades. Depende apenas de Domain.
- **Infrastructure (infraestrutura):** contém os detalhes técnicos. Neste projeto, o `FilmeRepository`, que implementa `IFilmeRepository` usando uma `List<Filme>` em memória. Depende de Domain.
- **Presentation / API:** expõe o sistema via HTTP. Contém os Controllers, a configuração da aplicação, a injeção de dependência e o OpenAPI, e traduz os resultados em códigos HTTP (200, 201, 204, 400, 404, 409). Usa Application e configura a implementação de Infrastructure.

**Como o SDD ajuda a IA a respeitar a arquitetura e o Repository Pattern:**

- A **constitution** registra como princípio que o domínio não depende de outras camadas e que o acesso a dados é feito via Repository Pattern.
- O **plan** define explicitamente os quatro projetos, as referências entre eles e que a interface fica no Domain e a implementação na Infrastructure.
- As **tasks** são organizadas por camada, o que faz a IA criar cada classe no projeto correto.
- O **analyze** ajuda a detectar inconsistências (por exemplo, uma tarefa que faria o Domain referenciar a Infrastructure) antes da implementação.

Assim, a IA deixa de decidir a arquitetura por conta própria e passa a segui-la a partir de documentos que ela consulta durante toda a geração do código.

---

## Relato final

**Dificuldades encontradas:**

- Não consegui executar o fluxo completo do GitHub Spec Kit pela CLI (`specify init` e os comandos `/speckit.*` no Copilot) dentro do prazo. Por isso, os documentos `constitution.md`, `spec.md`, `plan.md` e `tasks.md` foram redigidos no formato do Spec Kit com o auxílio de um assistente de IA (Claude), a partir do enunciado, e **não foram gerados pelos comandos da ferramenta**. As etapas Clarify e Analyze foram representadas apenas pela seção de clarificações da especificação; o `/speckit.analyze` não foi executado.
- O código da API também foi escrito com auxílio de IA, fora do fluxo `/speckit.implement`.
- [Complete com outras dificuldades reais que você teve: instalação das ferramentas, erros de build, falta de tempo etc.]

**Correções realizadas no código gerado:**

[Preencha com o que você realmente conferiu e corrigiu ao rodar `dotnet build` e testar os endpoints. Por exemplo: se a regra de duplicidade funciona no PUT, se os status 400/404/409 saem corretos, se algum erro de compilação apareceu e como foi resolvido.]

**Usaria SDD em projetos futuros?**

Usaria em projetos maiores ou em equipe, porque a especificação e o plano registrados deixam as decisões rastreáveis e reduzem o retrabalho quando a IA gera o código. Em projetos muito pequenos, o esforço de escrever e revisar os documentos pode ser maior que o benefício. [Ajuste este parágrafo para refletir a sua opinião.]
