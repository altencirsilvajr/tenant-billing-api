# Runtime Evidence - 2026-07-09

## Objetivo

Registrar evidencias praticas do funcionamento do Tenant Billing API apos a entrega do laboratorio.

## Ambiente desta validacao

- Data: `2026-07-09`
- Host local: `C:\Users\alten\projects\tenant-billing-api`
- SDK: `.NET 9.0.315`

## Resultado do smoke via Docker

O smoke real de PostgreSQL via Docker foi tentado nesta maquina, mas o Docker Desktop permaneceu com
o engine inacessivel pelo pipe `dockerDesktopLinuxEngine`.

Evidencia observada:

```text
failed to connect to the docker API at npipe:////./pipe/dockerDesktopLinuxEngine
```

Tambem foi confirmado que:

- o binario `Docker Desktop.exe` existe;
- o backend `docker-desktop` em WSL aparece como `Running`;
- o CLI `docker` esta instalado;
- o daemon nao respondeu de forma utilizavel durante esta sessao.

Conclusao: o projeto esta preparado para o smoke por Docker, mas esta maquina nao ofereceu um daemon
saudavel durante esta rodada.

## Evidencia do host ASP.NET Core real

Foi executado:

```powershell
dotnet run --project src/TenantBilling.Api/TenantBilling.Api.csproj --no-build --urls http://127.0.0.1:5199
```

Evidencias coletadas:

```text
Now listening on: http://127.0.0.1:5199
Application started. Press Ctrl+C to shut down.
Hosting environment: Development
```

Health:

```json
{"status":"ok"}
```

OpenAPI:

```text
GET /openapi/v1.json -> 200
```

## Evidencia do fluxo vertical em pratica

O fluxo vertical completo foi validado pelos testes de integracao reais do host:

- criar tenant;
- criar plano;
- criar usuario do tenant com header `X-Tenant-Id`;
- assinar plano;
- consultar assinatura atual;
- bloquear acesso cruzado entre tenants.

Comando:

```powershell
dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj
```

Resultado:

```text
Aprovado! – Com falha: 0, Aprovado: 2, Ignorado: 0, Total: 2
```

Os dois cenarios cobertos em [TenantBillingFlowTests.cs](C:/Users/alten/projects/tenant-billing-api/tests/TenantBilling.ApiTests/TenantBillingFlowTests.cs) sao:

1. `Tenant_can_create_user_subscribe_and_query_current_subscription`
2. `Cross_tenant_user_creation_should_return_forbidden`

## Evidencia do audit log append-only

O teste de integracao do fluxo feliz tambem prova que o audit log cresce linha a linha durante a
execucao:

- apos criar tenant: `1` registro;
- apos criar plano: `2` registros;
- apos criar usuario: `3` registros;
- apos assinar plano: `4` registros.

Eventos esperados:

```text
tenant.created
billing-plan.created
tenant-user.created
tenant.subscription-started
```

Isso reforca o ADR-0004 com evidencia executavel, nao apenas documental.

## Evidencia da suite completa

Comando:

```powershell
dotnet test TenantBillingApi.sln
```

Resultado observado nesta sessao:

```text
ArchitectureTests: 4 aprovados
DomainTests: 6 aprovados
ApplicationTests: 8 aprovados
ApiTests: 2 aprovados
```

## Leitura recomendada para entender o fluxo na pratica

- [src/TenantBilling.Api/Program.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Api/Program.cs)
- [src/TenantBilling.Api/Endpoints/TenantEndpoints.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Api/Endpoints/TenantEndpoints.cs)
- [src/TenantBilling.Api/Endpoints/PlanEndpoints.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Api/Endpoints/PlanEndpoints.cs)
- [src/TenantBilling.Api/Endpoints/SubscriptionEndpoints.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Api/Endpoints/SubscriptionEndpoints.cs)
- [src/TenantBilling.Api/Tenancy/TenantRequestContextMiddleware.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Api/Tenancy/TenantRequestContextMiddleware.cs)
- [src/TenantBilling.Application/Tenants/TenantBoundary.cs](C:/Users/alten/projects/tenant-billing-api/src/TenantBilling.Application/Tenants/TenantBoundary.cs)
- [tests/TenantBilling.ApiTests/TenantBillingFlowTests.cs](C:/Users/alten/projects/tenant-billing-api/tests/TenantBilling.ApiTests/TenantBillingFlowTests.cs)
