# 015 - Record Blazor Flow Smoke

## Commit

`docs: record blazor flow smoke`

## Objetivo

Versionar evidencias de que o `/lab` funciona como superficie real de estudo do backend.

## Problema

Ja existiam smoke docs do backend e evidencias HTTP, mas ainda faltava um artefato curto mostrando
que o front Blazor local realmente executa o fluxo e exibe o tenant boundary.

## Solucao

Este commit adiciona:

- `docs/blazor-flow-smoke-2026-07-10.md`;
- screenshot do fluxo final em `docs/blazor-flow-smoke-2026-07-10.png`.

## ADR Traceability

- Estado: ADRs existentes aplicados.
- ADRs:
  - `ADR-0001-project-vision-as-source-of-truth.md`
  - `ADR-0002-shared-database-with-tenant-boundary.md`
- Motivo: o commit nao altera arquitetura; ele registra evidencia de runtime da interface local de
  estudo e do boundary entre tenants.

## Explicacao Tecnica

O valor desse smoke nao esta em provar que a API responde sozinha. O valor esta em provar que a
camada visual local aciona as rotas reais e torna o comportamento observavel durante o estudo.

## Validacao

- `docker compose up -d`
- `dotnet tool run dotnet-ef database update ...`
- execucao real do `/lab`
- `dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar nao apenas a API funcionando, mas uma superficie local de demonstracao que expoe
o fluxo e a regra de isolamento entre tenants de forma concreta.
