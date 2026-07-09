# 012 - Add Didactic Study Guide

## Commit

`docs: add didactic study guide`

## Objetivo

Criar um caminho de estudo guiado para entender o projeto sem depender de leitura linear do
repositorio inteiro.

## Problema

Mesmo com a area visual, ainda faltava um documento que ensinasse:

- por onde comecar;
- em que ordem ler;
- o que observar em cada camada;
- que perguntas de entrevista esse projeto ajuda a treinar.

## Solucao

Este commit adiciona:

- `docs/study-guide.md`;
- referencias no `README.md` para o guia e para o runtime smoke.

## ADR Traceability

- Estado: ADR existente aplicado.
- ADR: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: o commit amplia a capacidade de aprendizado do laboratorio sem alterar sua arquitetura.

## Explicacao Tecnica

O guia organiza o estudo por passagens:

1. visao e ADRs;
2. observacao do runtime;
3. fluxo backend;
4. persistencia.

Isso aproxima o projeto do objetivo original: nao apenas existir como portfolio, mas servir como
instrumento real de aprendizado tecnico.

## Validacao

- leitura do guia no `README.md`
- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar que o repositorio foi pensado nao so para execucao, mas tambem para onboarding e
aprendizado estruturado.
