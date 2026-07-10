# Blazor Flow Smoke - 2026-07-10

## Objetivo

Registrar evidencia de que o laboratorio Blazor em `/lab` executa o fluxo real do backend e expoe
o tenant boundary na propria interface.

## Ambiente

- Data: `2026-07-10`
- Front local: `http://localhost:5066/lab`
- Banco: PostgreSQL via Docker
- API: `TenantBilling.Api`

## Preparacao

Comandos executados:

```powershell
docker compose up -d
dotnet tool restore
dotnet tool run dotnet-ef database update --project src/TenantBilling.Infrastructure/TenantBilling.Infrastructure.csproj --startup-project src/TenantBilling.Api/TenantBilling.Api.csproj
dotnet run --project src/TenantBilling.Api/TenantBilling.Api.csproj
```

## Fluxo Executado No Front

A validacao foi feita a partir do `/lab`, acionando os botoes da interface:

1. `Rodar fluxo completo`
2. `Testar violacao entre tenants`

## Evidencia Visual

![Blazor flow smoke](./blazor-flow-smoke-2026-07-10.png)

Arquivo local:

```text
docs/blazor-flow-smoke-2026-07-10.png
```

## Evidencia do Caminho Feliz

Os cards renderizados no proprio `/lab` mostraram:

1. `Criar tenant` -> `201`
2. `Criar plano` -> `201`
3. `Criar usuario` -> `201`
4. `Assinar plano` -> `201`
5. `Consultar assinatura` -> `200`

Estado final mostrado na interface:

- `Tenant Id`: `e6c632c0-3b3a-4fbd-9863-3ebd61e4020d`
- `Plan Id`: `fd1b6d33-0e5e-44be-b182-18418c2fef9e`
- `Subscription Id`: `dd142dcd-1115-42a6-acff-a6c791962117`

Trecho relevante do payload final exibido:

```json
{
  "subscriptionId": "dd142dcd-1115-42a6-acff-a6c791962117",
  "tenantId": "e6c632c0-3b3a-4fbd-9863-3ebd61e4020d",
  "billingPlanId": "fd1b6d33-0e5e-44be-b182-18418c2fef9e",
  "planCode": "STARTER-VISUAL",
  "planName": "Starter Visual",
  "monthlyAmount": 49.90,
  "currency": "BRL",
  "status": "Active"
}
```

## Evidencia de Tenant Boundary No Front

O botao `Testar violacao entre tenants` exibiu um card com `403` no proprio laboratorio.

Trecho relevante do payload mostrado na interface:

```json
{
  "title": "Tenant Boundary Violation",
  "status": 403,
  "detail": "The current tenant context cannot access the requested tenant resource.",
  "requestedTenantId": "e6c632c0-3b3a-4fbd-9863-3ebd61e4020d",
  "currentTenantId": "e7d7fd32-bafe-4e30-947f-125d173d780a"
}
```

Mensagem de erro exibida pela propria tela:

```text
A etapa 'Testar violacao entre tenants' retornou HTTP 403. Veja o payload ao lado.
```

## Validacao Complementar

Teste executado:

```powershell
dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj
```

Resultado:

```text
Aprovado - 3 testes, 0 falhas
```

## Observacoes

- O comportamento validado veio do front Blazor chamando as rotas reais da API.
- O unico erro de console observado foi `404` para `favicon.ico`, sem impacto no fluxo.
