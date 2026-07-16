# 018 - Keep API In Current Terminal

## Commit

`fix: keep api in current terminal`

## Objetivo

Evitar que o bootstrap local abra uma segunda janela de terminal para os logs da API.

## Solucao

O `Start-Process` do `start-local.ps1` agora usa `-NoNewWindow`, mantendo o processo da API e seus
logs no mesmo console em que o script foi executado. O `-OpenBrowser` continua abrindo somente as
paginas solicitadas no navegador.

## ADR Traceability

- Estado: ADRs existentes aplicados; nenhuma nova decisao arquitetural duravel.
- ADR relacionado: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: a mudanca melhora a ergonomia do laboratorio sem alterar seu escopo ou sua arquitetura.

## Validacao

- `git diff --check` sem erros;
- execucao do script com `-NoNewWindow` verificada no mesmo terminal;
- health check da API mantido como criterio de prontidao.
