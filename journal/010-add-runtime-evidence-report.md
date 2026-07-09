# 010 - Add Runtime Evidence Report

## Commit

`docs: add runtime evidence report`

## Objetivo

Registrar evidencias praticas de funcionamento do laboratorio apos a entrega.

## Problema

Depois da construcao do projeto, ainda faltava um artefato curto que respondesse:

- que partes foram provadas em runtime real;
- que partes foram provadas por teste de integracao;
- que limitacao operacional apareceu nesta maquina durante o smoke por Docker.

## Solucao

Este commit adiciona `docs/runtime-evidence-2026-07-09.md` com:

- evidencia do host ASP.NET Core real;
- evidencia do OpenAPI e health;
- evidencia do fluxo vertical por integracao;
- evidencia do audit log append-only;
- registro transparente do estado do Docker nesta sessao.

## ADR Traceability

- Estado: ADRs existentes aplicados.
- ADRs:
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
  - `ADR-0004-persist-audit-log-as-append-only-records.md`
- Motivo: o commit nao muda arquitetura; ele documenta a prova operacional da persistencia e da
  auditoria.

## Explicacao Tecnica

Projetos de portfolio fortes nao devem depender apenas de "rodei aqui e funcionou".

Esse relatorio transforma uma sessao operacional em artefato versionado, deixando claro:

- o que foi validado de forma direta;
- o que foi validado por teste automatizado;
- o que ficou impedido por uma condicao externa da maquina.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar nao so o codigo e os testes, mas tambem uma trilha honesta de validacao
operacional.
