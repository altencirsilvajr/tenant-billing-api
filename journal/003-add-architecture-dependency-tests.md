# 003 - Add Architecture Dependency Tests

## Commit

`test: add architecture dependency tests`

## Objetivo

Transformar a topologia da solution em uma regra executavel por `dotnet test`.

## Problema

Sem um teste automatizado, a direcao de dependencias entre `Api`, `Application`, `Domain` e
`Infrastructure` ficaria protegida apenas por memoria e review.

## Solucao

Este commit cria `TenantBilling.ArchitectureTests` com um teste que le os arquivos `.csproj` e
valida o grafo interno de `ProjectReference`.

## ADR Traceability

- Estado: decisao local sem ADR novo.
- ADR aplicado: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: o commit fortalece a disciplina do laboratorio sem consumir os ADRs `0002` a `0004`,
  reservados para decisoes de persistencia e auditoria.

## Explicacao Tecnica

O teste usa `XDocument` em vez de biblioteca especializada porque a regra ainda vive no nivel do
grafo de projetos. Neste momento, isso e mais honesto do que tentar validar namespaces ou tipos que
ainda nem existem.

O beneficio pedagogico tambem e bom: qualquer pessoa consegue abrir um `.csproj`, entender o grafo
esperado e ver o gate falhando se uma referencia indevida for adicionada.

## Validacao

- `dotnet test TenantBillingApi.sln`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar que minha arquitetura nao depende so de diagrama. Ela tem um feedback automatico
barato e versionado.
