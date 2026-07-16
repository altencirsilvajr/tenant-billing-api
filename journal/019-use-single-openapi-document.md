# 019 - Use Single OpenAPI Document

## Commit

`refactor: use single openapi document`

## Objetivo

Evitar que a API mantenha dois documentos gerados para representar as mesmas rotas.

## Solucao

O projeto continua usando `Microsoft.AspNetCore.OpenApi` como gerador do contrato em
`/openapi/v1.json`. A Swagger UI em `/swagger` agora aponta diretamente para esse documento, e a
configuracao de geracao duplicada do Swashbuckle foi removida.

## ADR Traceability

- Estado: ADRs existentes aplicados; nenhuma nova decisao arquitetural duravel.
- ADR relacionado: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: a mudanca reduz duplicidade operacional e torna o fluxo contrato -> interface mais claro,
  sem alterar o dominio ou as fronteiras de tenant.

## Validacao

- `dotnet build TenantBillingApi.sln --no-restore`;
- `dotnet test TenantBillingApi.sln --no-restore`;
- `/openapi/v1.json` respondeu `200 application/json`;
- `/swagger/index.html` respondeu `200 text/html`;
- Swagger UI referenciou `/openapi/v1.json`.

Durante a validacao foi identificado que o processo pai do `dotnet run` podia permanecer apos o
encerramento do listener. O `stop-local.ps1` tambem passou a encerrar processos auxiliares associados
ao projeto para evitar bloqueio do build seguinte.
