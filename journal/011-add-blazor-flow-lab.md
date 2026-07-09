# 011 - Add Blazor Flow Lab

## Commit

`feat: add blazor flow lab`

## Objetivo

Adicionar uma area visual local para exercitar o fluxo do projeto sem transformar o laboratorio em
um produto com UI publica.

## Problema

Para quem vem de frontend, estudar o projeto apenas por terminal, Docker e leitura de arquivo pode
deixar o comportamento muito abstrato.

## Solucao

Este commit adiciona:

- uma area Blazor em `/lab`;
- uma home local explicando o papel desse painel;
- componentes de layout;
- CSS proprio do laboratorio;
- teste garantindo que a rota `/lab` renderiza.

## ADR Traceability

- Estado: ADR existente aplicado.
- ADR: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: o commit preserva a visao original ao tratar a UI como ferramenta local de estudo, e nao
  como mudanca de escopo para um produto com front publico.

## Explicacao Tecnica

O painel nao bypassa os use cases. Ele chama as rotas reais do projeto e mostra os payloads
retornados.

Isso importa porque a meta pedagogica nao e ver uma simulacao. A meta e ver a API de verdade em
acao, com o mesmo boundary, a mesma auditoria e a mesma persistencia.

## Validacao

- `dotnet test TenantBillingApi.sln`
- carregamento da rota `/lab`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar o backend funcionando de forma visual sem trair a intencao arquitetural original
do projeto.
