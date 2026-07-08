# Tenant Billing API

Laboratorio vertical backend em .NET 9 para portfolio, GitHub, LinkedIn e entrevistas Senior.

O projeto demonstra multi-tenancy, tenant boundary, billing basico e auditoria append-only sem virar
um SaaS gigante.

## Stack

- .NET 9 / `net9.0`
- ASP.NET Core Minimal APIs
- EF Core
- PostgreSQL
- xUnit
- `WebApplicationFactory` + SQLite para testes de integracao

## Escopo

- criar tenant;
- criar usuario do tenant;
- criar plano;
- assinar plano;
- consultar assinatura;
- registrar audit log append-only;
- bloquear acesso cruzado entre tenants.

## Processo

- commits atomicos;
- um Journal por commit em `journal/`;
- ADR para decisao tecnica relevante em `docs/adr/`;
- todo Journal declara rastreabilidade ADR;
- `PROJECT_VISION.md` atua como fonte de verdade do laboratorio.

## Decisoes Que Eu Consigo Defender Em Entrevista

- `ADR-0001`: o projeto nasce pela visao, nao pelo framework.
  Porque este laboratorio existe para demonstrar poucas decisoes fortes, nao para acumular feature.
- `ADR-0002`: banco compartilhado com tenant boundary e preferivel a database-per-tenant neste lab.
  Porque o objetivo e discutir boundary, filtro, indice composto e vazamento logico entre tenants.
- `ADR-0003`: EF Core e o mecanismo de persistencia e migrations do laboratorio.
  Porque o projeto precisa mostrar owned types, schema versionado e repositorios concretos sem
  afogar a leitura em SQL manual.
- `ADR-0004`: auditoria e append-only para preservar trilha historica.
  Porque a trilha de mudancas precisa ser confiavel para tenant, usuario, plano e assinatura.

## Fluxo Vertical Implementado

1. `POST /api/tenants`
2. `POST /api/tenants/{tenantId}/users`
3. `POST /api/plans`
4. `POST /api/tenants/{tenantId}/subscriptions`
5. `GET /api/tenants/{tenantId}/subscriptions/current`

Endpoints tenant-scoped exigem o header `X-Tenant-Id` com o mesmo `tenantId` da rota.

## Como Rodar

Suba o PostgreSQL local:

```powershell
docker compose up -d
```

Restaure a ferramenta de migration e aplique o schema:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project src/TenantBilling.Infrastructure/TenantBilling.Infrastructure.csproj --startup-project src/TenantBilling.Api/TenantBilling.Api.csproj
```

Suba a API:

```powershell
dotnet run --project src/TenantBilling.Api/TenantBilling.Api.csproj
```

OpenAPI em desenvolvimento:

```text
http://localhost:5000/openapi/v1.json
```

## Como Testar

```powershell
dotnet test TenantBillingApi.sln
```

## Exemplo de Uso

Criar tenant:

```powershell
$tenant = Invoke-RestMethod -Method Post -Uri http://localhost:5000/api/tenants -ContentType 'application/json' -Body '{"name":"Acme","slug":"acme"}'
```

Criar plano:

```powershell
$plan = Invoke-RestMethod -Method Post -Uri http://localhost:5000/api/plans -ContentType 'application/json' -Body '{"code":"starter","name":"Starter","monthlyAmount":49.90,"currency":"BRL"}'
```

Criar usuario dentro do tenant:

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5000/api/tenants/$($tenant.tenantId)/users" -Headers @{ 'X-Tenant-Id' = $tenant.tenantId } -ContentType 'application/json' -Body '{"email":"owner@acme.io","displayName":"Acme Owner","role":"owner"}'
```

Assinar plano:

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5000/api/tenants/$($tenant.tenantId)/subscriptions" -Headers @{ 'X-Tenant-Id' = $tenant.tenantId } -ContentType 'application/json' -Body "{`"billingPlanId`":`"$($plan.billingPlanId)`"}"
```

## Estrutura Planejada

```text
src/
  TenantBilling.Api/
  TenantBilling.Application/
  TenantBilling.Domain/
  TenantBilling.Infrastructure/
tests/
  TenantBilling.ApiTests/
  TenantBilling.ApplicationTests/
  TenantBilling.DomainTests/
  TenantBilling.ArchitectureTests/
docs/
  adr/
journal/
PROJECT_VISION.md
README.md
```

## Status

Fluxo vertical entregue, testes verdes e historico guiado por commit history.
