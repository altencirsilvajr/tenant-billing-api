# Runtime Smoke - 2026-07-09

## Objetivo

Executar o laboratorio contra PostgreSQL real via Docker e registrar evidencias praticas do fluxo
HTTP e do tenant boundary.

## Ambiente

- Data: `2026-07-09`
- Host: `Windows`
- Banco: `postgres:17` via `docker compose`
- API: `TenantBilling.Api`
- URL usada no smoke: `http://127.0.0.1:5200`

## Preparacao

### Docker

O Docker Desktop precisou ser iniciado antes do smoke.

Depois disso, `docker version` passou a responder com `Server: Docker Desktop 4.77.0`.

### PostgreSQL

Comando executado:

```powershell
docker compose up -d
```

Evidencia do container:

```text
tenant-billing-postgres   Up 43 seconds   0.0.0.0:5432->5432/tcp
```

Evidencia de readiness no log:

```text
database system is ready to accept connections
```

### Tooling de migration

Comando executado:

```powershell
dotnet tool restore
```

Resultado:

```text
dotnet-ef (9.0.8) restored successfully
```

## Evidencias de Host

### Health

Comando:

```powershell
Invoke-RestMethod -Uri http://127.0.0.1:5199/api/health
```

Resposta:

```json
{"status":"ok"}
```

### OpenAPI

Comando:

```powershell
Invoke-WebRequest -Uri http://127.0.0.1:5199/openapi/v1.json
```

Resposta:

```text
HTTP 200
```

## Evidencias de Fluxo Vertical

### 1. Criacao do tenant

Resposta:

```json
{
  "tenantId": "00f1a7c4-ed5b-4a76-9e27-39876aa2b7d5",
  "name": "Acme Runtime",
  "slug": "acme-runtime"
}
```

Leitura pratica:

- o slug foi persistido como identificador humano do tenant;
- o `tenantId` sera a ancora do restante do fluxo.

### 2. Criacao do plano

Resposta:

```json
{
  "billingPlanId": "f0de0972-6915-49cb-8cb9-24a375ab3cd9",
  "code": "STARTER-RUNTIME",
  "name": "Starter Runtime",
  "monthlyAmount": 49.9,
  "currency": "BRL"
}
```

Leitura pratica:

- o code foi normalizado para uppercase;
- o plano continua global, nao tenant-owned.

### 3. Criacao do usuario dentro do tenant

Header usado:

```text
X-Tenant-Id: 00f1a7c4-ed5b-4a76-9e27-39876aa2b7d5
```

Resposta:

```json
{
  "userId": "68db52c9-aa98-4941-92cd-8e4c4a33ec05",
  "tenantId": "00f1a7c4-ed5b-4a76-9e27-39876aa2b7d5",
  "email": "owner@acme-runtime.io",
  "displayName": "Acme Runtime Owner",
  "role": "owner"
}
```

Leitura pratica:

- o email foi normalizado;
- a API exigiu coerencia entre rota e `X-Tenant-Id`.

### 4. Assinatura do plano

Resposta:

```json
{
  "subscriptionId": "bf597b18-87b5-448b-8e3c-00a63b1b810e",
  "tenantId": "00f1a7c4-ed5b-4a76-9e27-39876aa2b7d5",
  "billingPlanId": "f0de0972-6915-49cb-8cb9-24a375ab3cd9",
  "planCode": "STARTER-RUNTIME",
  "startedUtc": "2026-07-09T15:43:12.0891201-03:00",
  "renewsUtc": "2026-08-09T15:43:12.0891201-03:00"
}
```

Leitura pratica:

- a assinatura guarda um snapshot do plano;
- a renovacao foi calculada automaticamente para `+1 mes`.

### 5. Consulta da assinatura atual

Resposta:

```json
{
  "subscriptionId": "bf597b18-87b5-448b-8e3c-00a63b1b810e",
  "tenantId": "00f1a7c4-ed5b-4a76-9e27-39876aa2b7d5",
  "billingPlanId": "f0de0972-6915-49cb-8cb9-24a375ab3cd9",
  "planCode": "STARTER-RUNTIME",
  "planName": "Starter Runtime",
  "monthlyAmount": 49.9,
  "currency": "BRL",
  "status": "Active",
  "startedUtc": "2026-07-09T15:43:12.08912-03:00",
  "renewsUtc": "2026-08-09T15:43:12.08912-03:00"
}
```

Leitura pratica:

- o endpoint devolve o snapshot completo necessario para leitura de billing;
- a consulta respeita tenant scope.

## Evidencia de Tenant Boundary

Tentativa executada:

- rota do tenant A;
- header `X-Tenant-Id` do tenant B.

Resposta:

```json
{
  "statusCode": 403,
  "body": {
    "title": "Tenant Boundary Violation",
    "status": 403,
    "detail": "The current tenant context cannot access the requested tenant resource.",
    "requestedTenantId": "0fdce6c1-0e0a-4cf9-8110-1103b61d7472",
    "currentTenantId": "4065e5bc-a8b3-4e84-9a37-288952103344"
  }
}
```

Leitura pratica:

- o bloqueio acontece na borda HTTP com `403`;
- a resposta expõe contexto suficiente para diagnostico;
- o boundary nao depende apenas do banco.

## Evidencia de Auditoria Append-Only

O fluxo HTTP real foi coberto pelos testes de integracao do projeto, que validam crescimento da
contagem do audit log e a ordem dos eventos:

1. `tenant.created`
2. `billing-plan.created`
3. `tenant-user.created`
4. `tenant.subscription-started`

Comando validado:

```powershell
dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj
```

## O que este smoke prova

- Docker + PostgreSQL local funcionam com o laboratorio;
- a API sobe e responde `health` e `OpenAPI`;
- o fluxo vertical completo funciona contra banco real;
- tenant boundary falha corretamente com `403`;
- a trilha de auditoria append-only tem evidencia executavel.
