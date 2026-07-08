# 001 - Create Project Vision

## Commit

`docs: create project vision`

## Objetivo

Fundar o laboratorio antes de fundar o codigo.

## Problema

Sem uma visao central, o projeto correria o risco de crescer em direcao a um pseudo-SaaS grande,
perdendo exatamente o valor que ele quer demonstrar: um backend pequeno, denso e estudavel.

## Solucao

Este commit cria:

- `PROJECT_VISION.md`;
- `README.md`;
- `docs/adr/ADR-0001-project-vision-as-source-of-truth.md`;
- `journal/001-create-project-vision.md`.

## ADR Traceability

- Estado: novo ADR criado.
- ADR: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: a fonte de verdade do laboratorio precisava ser explicitada antes de qualquer codigo.

## Explicacao Tecnica

Este commit escolhe deliberadamente comecar pela narrativa arquitetural e nao pela solution .NET.

Para um projeto de portfolio, isso e valioso por dois motivos:

1. protege o escopo contra crescimento acidental;
2. melhora a capacidade de defender o projeto em entrevista.

O README ja nasce com a secao `Decisoes Que Eu Consigo Defender Em Entrevista` porque a proposta do
laboratorio nao e apenas "funcionar". Ele precisa produzir conversa tecnica forte.

## Argumento de Entrevista Fortalecido

Eu consigo explicar por que o projeto nao nasceu com UI, billing real ou arquitetura SaaS completa:
o foco e demonstrar boundary, persistencia e trade-offs, nao volume de features.
