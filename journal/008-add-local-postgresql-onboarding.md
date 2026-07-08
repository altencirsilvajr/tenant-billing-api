# 008 - Add Local PostgreSQL Onboarding

## Commit

`docs: add local postgresql onboarding`

## Objetivo

Fechar o laboratorio como artefato de portfolio executavel tambem para quem chega pelo GitHub.

## Problema

O codigo ja estava pronto, mas ainda faltava um caminho curto para:

- subir PostgreSQL local;
- aplicar migrations;
- executar a API;
- entender rapidamente o valor das decisoes arquiteturais em entrevista.

## Solucao

Este commit adiciona:

- `docker-compose.yml` com PostgreSQL local;
- README expandido com stack, execucao, testes e fluxo de uso;
- secao de decisoes defensaveis em entrevista com justificativas mais concretas.

## ADR Traceability

- Estado: ADRs existentes aplicados.
- ADRs:
  - `ADR-0001-project-vision-as-source-of-truth.md`
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
- Motivo: o objetivo aqui nao foi criar nova politica arquitetural, e sim tornar a arquitetura ja
  escolhida mais facil de rodar, ler e defender.

## Explicacao Tecnica

Um projeto de portfolio forte nao termina quando a API compila. Ele precisa ser legivel e
reproduzivel por outra pessoa em poucos minutos.

O `docker-compose.yml` reduz o atrito do banco local, enquanto o README passa a explicar o valor do
laboratorio com linguagem de entrevista, nao so com nomes de arquivo.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar nao apenas o codigo, mas tambem um repositorio com onboarding curto e narrativa
tecnica intencional.
