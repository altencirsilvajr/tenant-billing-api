# 005 - Add Tenant Billing Application Use Cases

## Commit

`feat: add tenant billing application use cases`

## Objetivo

Transformar o modelo de dominio em fluxo vertical orquestrado pela camada de aplicacao.

## Problema

O dominio sozinho ainda nao oferecia casos de uso executaveis nem fazia tenant boundary, conflito,
not found e auditoria conversarem entre si.

## Solucao

Este commit adiciona:

- contratos de repositorio;
- `IClock`, `ITenantRequestContext` e `IUnitOfWork`;
- excecoes de conflito, not found e tenant boundary;
- use cases para criar tenant, criar usuario, criar plano, assinar plano e consultar assinatura;
- testes de aplicacao com harness `in-memory`.

## ADR Traceability

- Estado: ADR existente aplicado.
- ADR: `ADR-0002-shared-database-with-tenant-boundary.md`.
- Motivo: a estrategia de tenant boundary passou a ser executada explicitamente nos use cases.

## Explicacao Tecnica

O ponto principal deste commit e que tenant boundary nao ficou delegado ao banco ou a middleware
futuro. Ele ja aparece no coracao da aplicacao por meio de `ITenantRequestContext` e
`TenantBoundary.RequireAccess(...)`.

Outro ponto forte e a auditoria nascer junto com o caso de uso, nao como concern posterior.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo defender que multi-tenancy serio precisa aparecer na orquestracao de aplicacao, e nao
apenas em um filtro de SQL perdido na infraestrutura.
