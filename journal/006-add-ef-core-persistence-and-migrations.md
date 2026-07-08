# 006 - Add EF Core Persistence and Migrations

## Commit

`feat: add ef core persistence and migrations`

## Objetivo

Materializar o dominio e os casos de uso em PostgreSQL por meio de EF Core, repositorios concretos
e migration versionada.

## Problema

Sem uma camada de persistencia real, o laboratorio ainda nao conseguia demonstrar:

- como o tenant boundary fica refletido no schema;
- como owned types viram colunas relacionais;
- como a auditoria e armazenada;
- como o schema evolui com migration rastreavel.

## Solucao

Este commit adiciona:

- `TenantBillingDbContext`;
- configuracoes de EF Core para os agregados;
- repositorios concretos de `Infrastructure`;
- `TenantRequestContext` e `SystemClock`;
- manifest local de `dotnet-ef`;
- migration `InitialCreate`;
- `ADR-0003`;
- `ADR-0004`.

## ADR Traceability

- Estado: novos ADRs criados.
- ADRs:
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
  - `ADR-0004-persist-audit-log-as-append-only-records.md`
- Motivo: a decisao de ORM e a estrategia append-only da auditoria passaram a existir em codigo e
  schema, entao precisavam sair da implicita.

## Explicacao Tecnica

O commit usa `EF Core + Npgsql` porque o laboratorio precisa de schema versionado, owned types e
indices compostos sem inflar o projeto com SQL manual.

O schema deixa visivel o `ADR-0002`:

- `tenants.slug` e unico;
- `tenant_users` protege email por `tenant_id + email`;
- `tenant_subscriptions` protege uma assinatura ativa por tenant;
- `audit_log_entries` indexa `tenant_id + occurred_utc`.

O audit log tambem nasce append-only no proprio contrato da aplicacao: existe `AppendAsync`, nao
`UpdateAsync`.

## Validacao

- `dotnet build TenantBillingApi.sln`
- `dotnet tool run dotnet-ef migrations add InitialCreate --project src/TenantBilling.Infrastructure/TenantBilling.Infrastructure.csproj --startup-project src/TenantBilling.Api/TenantBilling.Api.csproj --output-dir Persistence/Migrations`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar a linha completa entre ADR, modelo, mapeamento e migration. Nao e uma decisao de
ORM abstrata; ela aparece no schema e no contrato da aplicacao.
