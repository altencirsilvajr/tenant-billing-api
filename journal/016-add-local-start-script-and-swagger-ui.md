# 016 - Add Local Start Script and Swagger UI

## Commit

`feat: streamline local startup and expose swagger ui`

## Objetivo

Permitir que o laboratorio seja executado com um unico comando e que o contrato HTTP possa ser
explorado por uma interface visual Swagger.

## Solucao

- `scripts/start-local.ps1` sobe PostgreSQL, restaura o `dotnet-ef`, aplica migrations e inicia a API;
- o script espera o health check antes de imprimir os links e o status do Docker;
- Swagger UI fica em `/swagger` e o documento OpenAPI JSON permanece disponivel em `/openapi/v1.json`.

## ADR Traceability

- Estado: ADRs existentes aplicados; nenhuma nova decisao arquitetural duravel.
- ADRs relacionados:
  - `ADR-0001-project-vision-as-source-of-truth.md`
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
- Motivo: esta fatia melhora a operacao local e a observabilidade didatica sem alterar o boundary,
  o modelo de persistencia ou o escopo do laboratorio.

## Validacao

- `dotnet build TenantBillingApi.sln --no-restore`
- `dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj --no-restore`
- `./scripts/start-local.ps1` com PostgreSQL, migration, health check e links observados;
- `GET /swagger/index.html` respondeu `200`;
- `GET /openapi/v1.json` respondeu `200`;
- `docker compose ps` mostrou `tenant-billing-postgres` em estado `Up`.

Durante a primeira execução foi encontrado e corrigido um detalhe de ambiente: o Windows tinha um
SDK 8 no PATH e o SDK 9 em `%USERPROFILE%\AppData\Local\Microsoft\dotnet`; o script agora prioriza o
runtime que atende ao `global.json` e falha cedo em restore ou migration.

## Argumento de Entrevista Fortalecido

Eu consigo explicar a diferenca entre um contrato OpenAPI (JSON consumivel por ferramentas) e uma UI
Swagger (superficie humana para explorar e testar esse contrato), alem de automatizar o bootstrap local
com health check e evidencia operacional.
