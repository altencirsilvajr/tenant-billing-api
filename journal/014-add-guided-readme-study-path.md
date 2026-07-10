# 014 - Add Guided README Study Path

## Commit

`docs: add guided README study path`

## Objetivo

Transformar o README em uma entrada mais didatica para estudo rapido do laboratorio.

## Problema

Mesmo com `docs/study-guide.md` e com o `/lab`, ainda faltava um roteiro curto e visivel logo na
pagina principal do repositorio para orientar:

- por onde comecar;
- o que executar primeiro;
- o que observar no fluxo;
- o que vale destacar em entrevista.

## Solucao

Este commit adiciona ao `README.md`:

- uma demo guiada centrada no `/lab`;
- uma ordem sugerida de leitura do projeto;
- uma secao objetiva com pontos que valem ser mostrados em entrevista.

## ADR Traceability

- Estado: ADR existente aplicada.
- ADR: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: o commit reforca a funcao pedagogica do laboratorio sem alterar escopo ou arquitetura.

## Explicacao Tecnica

O README agora nao serve apenas para explicar como rodar. Ele tambem ajuda a reduzir o custo de
onboarding tecnico.

Isso importa porque o projeto foi criado para portfolio e estudo. Se a pessoa precisa descobrir
sozinha a melhor ordem de leitura, a narrativa tecnica perde clareza.

## Validacao

- leitura do `README.md`
- consistencia com `docs/study-guide.md`

## Argumento de Entrevista Fortalecido

Eu consigo mostrar que o repositorio foi pensado para demonstracao, onboarding e estudo tecnico,
nao apenas para armazenar codigo.
