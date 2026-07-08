# 007 - Expose Tenant Billing API

## Commit

`feat: expose tenant billing api`

## Objetivo

Fechar o laboratorio com uma superficie HTTP real, protegida por tenant header e coberta por testes
de integracao.

## Problema

Mesmo com dominio, aplicacao e persistencia prontos, o fluxo vertical ainda nao podia ser exercitado
como API consumivel por portfolio e entrevista.

## Solucao

Este commit adiciona:

- middleware para ler `X-Tenant-Id`;
- handler global de excecao para `ProblemDetails`;
- endpoints Minimal API para tenant, user, plan, assinatura e consulta;
- `OpenAPI` no host;
- testes de integracao com `WebApplicationFactory` e SQLite em memoria.

## ADR Traceability

- Estado: ADRs existentes aplicados.
- ADRs:
  - `ADR-0002-shared-database-with-tenant-boundary.md`
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
  - `ADR-0004-persist-audit-log-as-append-only-records.md`
- Motivo: a API passou a demonstrar o boundary, a persistencia e a auditoria em um fluxo
  executavel de ponta a ponta.

## Explicacao Tecnica

O ponto mais importante deste commit e que o tenant boundary ficou visivel tambem na borda HTTP.

O middleware popula o `TenantRequestContext` a partir do header `X-Tenant-Id`, e os use cases
continuam donos da decisao final de acesso. Isso evita jogar a seguranca inteira para um detalhe de
endpoint ou para o banco.

Os testes de integracao executam o fluxo feliz completo e um caso de acesso cruzado bloqueado. Isso
torna o repositorio demonstravel sem precisar de UI publica.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar o fluxo inteiro funcionando e, ao mesmo tempo, mostrar uma tentativa real de
cross-tenant access falhando com `403`.
