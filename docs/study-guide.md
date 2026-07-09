# Study Guide - Tenant Billing API

## Objetivo deste guia

Este guia existe para te ajudar a estudar o projeto em camadas, sem a necessidade de ler o
repositorio inteiro de forma linear.

O foco nao e decorar cada arquivo. O foco e entender:

- que problema o projeto resolve;
- onde cada decisao importante mora;
- como o fluxo passa pela API, aplicacao, dominio e persistencia;
- quais argumentos de entrevista esse laboratorio fortalece.

## Como estudar este projeto

Eu recomendo quatro passagens.

### Passagem 1 - Entender o que o projeto quer provar

Leia nesta ordem:

1. `PROJECT_VISION.md`
2. `README.md`
3. `docs/adr/ADR-0001-project-vision-as-source-of-truth.md`
4. `docs/adr/ADR-0002-shared-database-with-tenant-boundary.md`
5. `docs/adr/ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
6. `docs/adr/ADR-0004-persist-audit-log-as-append-only-records.md`

Saida esperada desta passagem:

- entender que o laboratorio e pequeno de proposito;
- entender por que ele escolhe shared database;
- entender por que EF Core e append-only importam para a narrativa.

### Passagem 2 - Ver o sistema funcionando

Use duas superfícies:

- `docs/runtime-smoke-2026-07-09.md`
- rota `/lab`

Saida esperada desta passagem:

- ver o fluxo `tenant -> plan -> user -> subscription -> current subscription`;
- ver o payload real de cada etapa;
- perceber onde o `X-Tenant-Id` entra no jogo.

### Passagem 3 - Entender o fluxo backend sem mergulhar em tudo

Leia nesta ordem:

1. `src/TenantBilling.Api/Program.cs`
2. `src/TenantBilling.Api/Tenancy/TenantRequestContextMiddleware.cs`
3. `src/TenantBilling.Api/Endpoints/TenantEndpoints.cs`
4. `src/TenantBilling.Api/Endpoints/PlanEndpoints.cs`
5. `src/TenantBilling.Api/Endpoints/SubscriptionEndpoints.cs`
6. `src/TenantBilling.Application/Tenants/TenantBoundary.cs`
7. `src/TenantBilling.Application/Tenants/CreateTenant/CreateTenantUseCase.cs`
8. `src/TenantBilling.Application/TenantUsers/CreateTenantUser/CreateTenantUserUseCase.cs`
9. `src/TenantBilling.Application/Plans/CreateBillingPlan/CreateBillingPlanUseCase.cs`
10. `src/TenantBilling.Application/Subscriptions/SubscribeTenantToPlan/SubscribeTenantToPlanUseCase.cs`
11. `src/TenantBilling.Application/Subscriptions/GetTenantSubscription/GetTenantSubscriptionUseCase.cs`

Saida esperada desta passagem:

- entender como uma request entra;
- ver que a API quase nao tem regra;
- perceber que o tenant boundary e verificado na aplicacao;
- perceber que auditoria nasce junto com o caso de uso.

### Passagem 4 - Entender como isso vira banco

Leia nesta ordem:

1. `src/TenantBilling.Infrastructure/Persistence/TenantBillingDbContext.cs`
2. `src/TenantBilling.Infrastructure/Persistence/Configurations/TenantConfiguration.cs`
3. `src/TenantBilling.Infrastructure/Persistence/Configurations/TenantUserConfiguration.cs`
4. `src/TenantBilling.Infrastructure/Persistence/Configurations/BillingPlanConfiguration.cs`
5. `src/TenantBilling.Infrastructure/Persistence/Configurations/TenantSubscriptionConfiguration.cs`
6. `src/TenantBilling.Infrastructure/Persistence/Configurations/AuditLogEntryConfiguration.cs`
7. `src/TenantBilling.Infrastructure/Persistence/Migrations/20260708200920_InitialCreate.cs`

Saida esperada desta passagem:

- ver como as entidades viram tabelas;
- ver onde os indices de boundary aparecem;
- ver como snapshot de plano e money viram colunas.

## O fluxo completo em portugues claro

### 1. Criar tenant

Rota:

```text
POST /api/tenants
```

O que acontece:

- a API recebe `name` e `slug`;
- chama `CreateTenantUseCase`;
- o use case cria a entidade `Tenant`;
- verifica se o `slug` ja existe;
- persiste o tenant;
- escreve `tenant.created` no audit log.

O que estudar aqui:

- por que `slug` e unico;
- por que auditoria existe ate para a criacao do tenant.

### 2. Criar plano

Rota:

```text
POST /api/plans
```

O que acontece:

- a API recebe `code`, `name`, `monthlyAmount`, `currency`;
- chama `CreateBillingPlanUseCase`;
- o dominio normaliza `code` e `currency`;
- o use case verifica unicidade do `code`;
- persiste o plano;
- escreve `billing-plan.created`.

O que estudar aqui:

- por que plano e global e nao tenant-owned;
- por que `Money` existe como value object.

### 3. Criar usuario do tenant

Rota:

```text
POST /api/tenants/{tenantId}/users
```

Header:

```text
X-Tenant-Id: {tenantId}
```

O que acontece:

- o middleware le o header e grava o tenant atual no `TenantRequestContext`;
- o use case chama `TenantBoundary.RequireAccess(...)`;
- se rota e header nao baterem, a request cai com `403`;
- se baterem, o usuario e criado;
- o evento `tenant-user.created` e auditado.

O que estudar aqui:

- onde o boundary e checado;
- por que a regra nao ficou so no banco ou so no middleware.

### 4. Assinar plano

Rota:

```text
POST /api/tenants/{tenantId}/subscriptions
```

O que acontece:

- o boundary e checado de novo;
- o tenant precisa existir;
- o plano precisa existir;
- o tenant nao pode ter assinatura ativa previa;
- o dominio cria `TenantSubscription`;
- a assinatura carrega um `SubscriptionPlanSnapshot`;
- o evento `tenant.subscription-started` e auditado.

O que estudar aqui:

- por que existe snapshot do plano;
- por que isso ajuda a preservar historia de billing.

### 5. Consultar assinatura atual

Rota:

```text
GET /api/tenants/{tenantId}/subscriptions/current
```

O que acontece:

- o boundary e checado;
- a assinatura ativa e buscada;
- a resposta devolve o snapshot com `planCode`, `planName`, preco e renovacao.

O que estudar aqui:

- diferenca entre modelo de persistencia e payload de leitura;
- como a consulta depende do escopo de tenant.

## Onde o frontend de laboratorio ajuda

A tela `/lab` e uma lente de estudo, nao uma mudanca de estrategia do projeto.

Ela ajuda voce a:

- ver cada request em ordem;
- ver os payloads sem depender so de terminal;
- repetir o fluxo quantas vezes quiser;
- associar o que a tela mostra com o que os use cases fazem.

Pense nela como um painel de observacao do backend.

## Perguntas de entrevista que este projeto treina

### "Por que shared database e nao database-per-tenant?"

Resposta curta:

- porque o laboratorio quer maximizar conversa sobre boundary logico, filtros, indices e
  rastreabilidade, sem deslocar o foco para provisionamento pesado.

### "Onde voce garante que um tenant nao acessa outro?"

Resposta curta:

- na borda HTTP com `X-Tenant-Id`;
- na aplicacao com `TenantBoundary.RequireAccess(...)`;
- no banco com shape tenant-owned e indices compostos relevantes.

### "Por que auditar em append-only?"

Resposta curta:

- porque estado atual nao substitui historia;
- porque append-only deixa a trilha confiavel e mais defensavel em entrevista.

### "Por que EF Core aqui?"

Resposta curta:

- porque este projeto precisa mostrar schema versionado, owned types e mapeamento relacional com boa
  legibilidade, sem inflar o laboratorio com SQL manual demais.

## O que eu estudaria em seguida

Se voce quiser aprofundar a partir daqui, os proximos temas naturais sao:

1. query filters por tenant no EF Core;
2. autenticacao real e como derivar `TenantId` da identidade do usuario;
3. testes de integracao contra PostgreSQL real automatizados;
4. endpoint ou tela de leitura do audit log;
5. health checks mais ricos e readiness de banco.

## Resumo mental final

Guarde esta imagem:

```text
Blazor Lab / HTTP Client
        |
        v
Minimal API Endpoints
        |
        v
Application Use Cases
        |
        +--> TenantBoundary
        +--> Audit Log
        |
        v
Domain Model
        |
        v
EF Core + PostgreSQL
```

Se essa imagem fizer sentido para voce, o projeto ja deixou de ser abstrato.
