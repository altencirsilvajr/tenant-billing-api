# 010 - Record PostgreSQL Runtime Smoke

## Commit

`docs: record postgresql runtime smoke`

## Objetivo

Versionar evidencias concretas de funcionamento do laboratorio contra PostgreSQL real via Docker.

## Problema

O projeto ja tinha testes fortes e fluxo de integracao com SQLite, mas ainda faltava um artefato
curto e consultavel mostrando o comportamento do sistema em um smoke operacional real com Docker.

## Solucao

Este commit adiciona `docs/runtime-smoke-2026-07-09.md` com:

- readiness do Docker/PostgreSQL;
- `health` e `OpenAPI`;
- respostas reais do fluxo vertical;
- evidencia de `403` para acesso cruzado entre tenants;
- referencia direta ao teste que prova o audit log append-only.

## ADR Traceability

- Estado: ADRs existentes aplicados.
- ADRs:
  - `ADR-0002-shared-database-with-tenant-boundary.md`
  - `ADR-0004-persist-audit-log-as-append-only-records.md`
- Motivo: o commit nao muda a arquitetura; ele registra evidencia operacional das decisoes ja
  tomadas.

## Explicacao Tecnica

Smoke operacional bem documentado reduz a distancia entre "o projeto compila" e "eu consigo explicar
o comportamento real dele".

Esse arquivo agora funciona como prova curta de:

- como o fluxo sobe no Docker;
- como a API se comporta em runtime;
- como o tenant boundary falha na pratica;
- como a narrativa de entrevista pode ser apoiada por evidencia.

## Validacao

- `docker compose up -d`
- `dotnet tool restore`
- smoke HTTP real contra `http://127.0.0.1:5200`
- `dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj`

## Argumento de Entrevista Fortalecido

Eu consigo sair do discurso abstrato e mostrar uma evidencia versionada do fluxo rodando de verdade
com PostgreSQL em container.
