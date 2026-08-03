# Tenant Billing API

Laboratorio vertical backend em .NET 9 para portfolio, GitHub, LinkedIn e entrevistas Senior.

O projeto demonstra multi-tenancy, tenant boundary, billing basico e auditoria append-only sem virar
um SaaS gigante.

## Stack

- .NET 9 / `net9.0` (SDK pinado em `global.json`: `9.0.315`)
- ASP.NET Core Minimal APIs
- Blazor Interactive Server local-only em `/lab` para estudo visual do fluxo
- EF Core + migrations
- PostgreSQL 17 via Docker Compose
- xUnit
- `WebApplicationFactory` + SQLite para testes de integracao
- OpenAPI nativo (`/openapi/v1.json`) + Swagger UI (`/swagger`) em Development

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

Endpoints auxiliares:

- `GET /` — info basica do servico
- `GET /api/health` — health check usado pelos scripts locais

Endpoints tenant-scoped exigem o header `X-Tenant-Id` com o mesmo `tenantId` da rota.

## Laboratorio Visual

Existe uma area Blazor local para estudo em runtime:

```text
/lab
```

Ela nao muda o objetivo original do projeto nem o transforma em front publico. Ela existe para
ajudar a visualizar as chamadas reais do fluxo e os payloads devolvidos pela API, incluindo a acao
de violacao cruzada entre tenants (`403 Tenant Boundary Violation`).

## Demo Guiada

Se a sua meta for entender o projeto rapidamente, use este roteiro:

1. suba o ambiente local com o script da sua plataforma;
2. abra `http://localhost:5066/lab`;
3. clique em `Rodar fluxo completo`;
4. clique em `Testar violacao entre tenants`.

O que observar:

- o caminho feliz cria tenant, plano, usuario e assinatura;
- os payloads mostram os IDs que amarram o fluxo;
- a consulta da assinatura devolve snapshot do plano;
- o teste de violacao devolve `403 Tenant Boundary Violation`.

Se voce vier do frontend, esse eh o melhor ponto de entrada. Ele deixa visivel o comportamento real
das rotas antes de voce mergulhar nas camadas internas.

## Como Rodar

Pre-requisitos:

- .NET SDK 9 (`9.0.315` ou compativel com o `rollForward` do `global.json`);
- Docker com daemon em execucao;
- PowerShell (Windows) ou Bash (macOS/Linux).

O comando recomendado sobe PostgreSQL, restaura a ferramenta EF, aplica migrations, inicia a API e
imprime os links de estudo.

### Windows (PowerShell)

A API fica em foreground no terminal atual:

```powershell
./scripts/start-local.ps1
./scripts/start-local.ps1 -OpenBrowser
```

### macOS / Linux (Bash)

A API sobe em background, com PID em `.tenant-billing-api.pid` e logs em
`.tenant-billing-api.log`:

```bash
./scripts/start-local.sh
./scripts/start-local.sh --open-browser
```

Links uteis apos o start:

```text
http://localhost:5066/lab
http://localhost:5066/swagger
http://localhost:5066/openapi/v1.json
```

A Swagger UI em Development aponta para o documento unico gerado por
`Microsoft.AspNetCore.OpenApi` em `/openapi/v1.json`.

Para parar a API e o PostgreSQL, preservando o volume local do banco:

```powershell
./scripts/stop-local.ps1
```

```bash
./scripts/stop-local.sh
```

## Como Testar

```bash
dotnet test TenantBillingApi.sln
```

## Como Estudar Este Projeto

Use esta ordem de leitura:

1. `README.md`
2. `PROJECT_VISION.md`
3. `docs/adr/ADR-0001-project-vision-as-source-of-truth.md`
4. `docs/adr/ADR-0002-shared-database-with-tenant-boundary.md`
5. `docs/adr/ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
6. `docs/adr/ADR-0004-persist-audit-log-as-append-only-records.md`
7. `docs/runtime-smoke-2026-07-09.md`
8. `docs/blazor-flow-smoke-2026-07-10.md`
9. `docs/study-guide.md`
10. `src/TenantBilling.Api/Program.cs`
11. `src/TenantBilling.Api/Tenancy/TenantRequestContextMiddleware.cs`
12. `src/TenantBilling.Api/Endpoints/`
13. `src/TenantBilling.Application/`
14. `src/TenantBilling.Domain/`
15. `src/TenantBilling.Infrastructure/Persistence/`

Leitura esperada por fase:

- primeiro, entender o que o laboratorio quer provar;
- depois, ver o fluxo rodando no `/lab`;
- depois, seguir a request da API ate os use cases;
- por fim, entender como o modelo foi mapeado para banco.

Se voce tentar estudar o repositorio inteiro em ordem alfabetica, o custo cognitivo sobe sem ganho.
Este projeto fica mais claro quando voce segue o fluxo de fora para dentro.

## O Que Vale Mostrar Em Entrevista

- o `/lab` mostra o sistema funcionando sem transformar o projeto em um produto com front publico;
- o `X-Tenant-Id` deixa explicito onde comeca o tenant scope na borda HTTP;
- `TenantBoundary.RequireAccess(...)` mostra que o isolamento nao ficou escondido apenas no banco;
- a assinatura persiste `SubscriptionPlanSnapshot`, o que preserva historico de billing;
- o audit log append-only registra eventos relevantes sem sobrescrever historia;
- o projeto tem ADR, journal e rastreabilidade suficiente para voce defender decisoes com contexto.

## Exemplo de Uso

Criar tenant:

```bash
curl -s -X POST http://localhost:5066/api/tenants \
  -H 'Content-Type: application/json' \
  -d '{"name":"Acme","slug":"acme"}'
```

```powershell
$tenant = Invoke-RestMethod -Method Post -Uri http://localhost:5066/api/tenants -ContentType 'application/json' -Body '{"name":"Acme","slug":"acme"}'
```

Criar plano:

```bash
curl -s -X POST http://localhost:5066/api/plans \
  -H 'Content-Type: application/json' \
  -d '{"code":"starter","name":"Starter","monthlyAmount":49.90,"currency":"BRL"}'
```

```powershell
$plan = Invoke-RestMethod -Method Post -Uri http://localhost:5066/api/plans -ContentType 'application/json' -Body '{"code":"starter","name":"Starter","monthlyAmount":49.90,"currency":"BRL"}'
```

Criar usuario dentro do tenant:

```bash
curl -s -X POST "http://localhost:5066/api/tenants/$TENANT_ID/users" \
  -H "X-Tenant-Id: $TENANT_ID" \
  -H 'Content-Type: application/json' \
  -d '{"email":"owner@acme.io","displayName":"Acme Owner","role":"owner"}'
```

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5066/api/tenants/$($tenant.tenantId)/users" -Headers @{ 'X-Tenant-Id' = $tenant.tenantId } -ContentType 'application/json' -Body '{"email":"owner@acme.io","displayName":"Acme Owner","role":"owner"}'
```

Assinar plano:

```bash
curl -s -X POST "http://localhost:5066/api/tenants/$TENANT_ID/subscriptions" \
  -H "X-Tenant-Id: $TENANT_ID" \
  -H 'Content-Type: application/json' \
  -d "{\"billingPlanId\":\"$PLAN_ID\"}"
```

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5066/api/tenants/$($tenant.tenantId)/subscriptions" -Headers @{ 'X-Tenant-Id' = $tenant.tenantId } -ContentType 'application/json' -Body "{`"billingPlanId`":`"$($plan.billingPlanId)`"}"
```

## Estrutura

```text
src/
  TenantBilling.Api/              # Minimal APIs, middleware de tenant, Blazor /lab
  TenantBilling.Application/      # use cases, TenantBoundary, auditoria
  TenantBilling.Domain/           # agregados e invariantes
  TenantBilling.Infrastructure/   # EF Core, PostgreSQL, migrations
tests/
  TenantBilling.ApiTests/
  TenantBilling.ApplicationTests/
  TenantBilling.DomainTests/
  TenantBilling.ArchitectureTests/
scripts/
  start-local.ps1 / start-local.sh
  stop-local.ps1 / stop-local.sh
docs/
  adr/
  study-guide.md
  runtime-smoke-2026-07-09.md
  blazor-flow-smoke-2026-07-10.md
journal/
PROJECT_VISION.md
README.md
docker-compose.yml
```

## Guia de Estudo

- `docs/study-guide.md`
- `docs/runtime-smoke-2026-07-09.md`
- `docs/blazor-flow-smoke-2026-07-10.md`

## Status

Fluxo vertical entregue, `/lab` com caminho feliz e violacao cross-tenant, scripts locais para
Windows e macOS/Linux, contrato OpenAPI unico + Swagger UI, testes verdes e historico guiado por
commit + journal.
