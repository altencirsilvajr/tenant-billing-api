# 013 - Add Cross-Tenant Boundary Lab Action

## Commit

`feat: add cross-tenant boundary lab action`

## Objetivo

Tornar o tenant boundary visivel no laboratorio local, sem depender apenas de smoke docs ou
terminal.

## Problema

O laboratorio visual mostrava apenas o caminho feliz. A regra mais importante do projeto,
isolamento entre tenants, continuava menos palpavel para quem estuda pela interface.

## Solucao

Este commit adiciona:

- um botao extra em `/lab` para executar um acesso cruzado real;
- criacao programatica de um tenant alternativo so para o teste de boundary;
- exibicao do payload `403` retornado pela API;
- ajuste no teste da pagina para garantir que a acao aparece na interface.

## ADR Traceability

- Estado: ADR existente aplicada.
- ADR: `ADR-0002-shared-database-with-tenant-boundary.md`.
- Motivo: o commit nao muda a estrategia de isolamento; ele expoe visualmente a decisao mais
  importante do laboratorio.

## Explicacao Tecnica

O botao nao fabrica a falha localmente. Ele cria um segundo tenant real e reutiliza a rota de
consulta da assinatura com um `X-Tenant-Id` divergente.

Isso importa porque o usuario passa a ver exatamente a mesma protecao que existe no runtime HTTP
normal, com o mesmo `403` e o mesmo payload de `ProblemDetails`.

## Validacao

- `dotnet test TenantBillingApi.sln`
- execucao real do `/lab`
- execucao real da acao de violacao entre tenants com resposta `403`

## Argumento de Entrevista Fortalecido

Eu consigo demonstrar visualmente que multi-tenancy aqui nao e discurso. O boundary falha de forma
controlada e observavel em runtime.
