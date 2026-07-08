# 004 - Model Tenant Billing Domain

## Commit

`feat: model tenant billing domain`

## Objetivo

Transformar a pressao arquitetural do laboratorio em entidades e value objects de dominio.

## Problema

Sem um modelo de dominio minimo, a API correria o risco de virar apenas CRUD com `Guid` e `string`,
sem deixar visivel o que pertence a um tenant, o que e global e o que precisa ser auditado.

## Solucao

Este commit cria:

- `Tenant`;
- `TenantUser`;
- `BillingPlan`;
- `TenantSubscription`;
- `Money`;
- `SubscriptionPlanSnapshot`;
- `AuditLogEntry`;
- `ITenantOwned`;
- testes de dominio;
- `ADR-0002`.

## ADR Traceability

- Estado: novo ADR criado.
- ADR: `ADR-0002-shared-database-with-tenant-boundary.md`.
- Motivo: a estrategia de separacao por tenant precisava existir antes da persistencia para orientar
  o proprio desenho das entidades.

## Explicacao Tecnica

O commit diferencia dois tipos de dado:

- global: `BillingPlan`;
- tenant-owned: `TenantUser` e `TenantSubscription`.

Essa separacao importa porque o tenant boundary nao e so um detalhe de query. Ele nasce no proprio
modelo.

Outro ponto importante e o `SubscriptionPlanSnapshot`. Mesmo em um laboratorio pequeno, a assinatura
guarda o retrato do plano no momento da contratacao. Isso evita que uma futura mudanca em plano
reescreva a historia da assinatura.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo explicar por que um projeto pequeno ainda merece modelagem explicita: porque e nela que
o boundary, a auditoria e os trade-offs de billing ficam mais claros.
