# 020 - Add macOS Local Scripts And Refresh README

## Commit

`feat: add macOS local scripts and refresh README`

## Objetivo

Permitir subir e parar o laboratorio no macOS/Linux com a mesma intencao dos scripts PowerShell, e
alinhar o `README.md` ao estado atual do projeto.

## Solucao

- `scripts/start-local.sh` sobe PostgreSQL, restaura EF, aplica migrations, inicia a API em
  background e espera o health check;
- `scripts/stop-local.sh` encerra a API pelo PID/porta e executa `docker compose down` preservando o
  volume;
- `.gitignore` passa a ignorar `.tenant-billing-api.pid`;
- o `README.md` documenta pre-requisitos, scripts por plataforma, links `/lab` `/swagger`
  `/openapi/v1.json`, exemplos `curl` + PowerShell e a estrutura entregue.

## ADR Traceability

- Estado: ADRs existentes aplicados; nenhuma nova decisao arquitetural duravel.
- ADR relacionado: `ADR-0001-project-vision-as-source-of-truth.md`.
- Motivo: a mudanca melhora onboarding local e documentacao de portfolio, sem alterar dominio,
  tenant boundary ou persistencia.

## Validacao

- `bash -n scripts/start-local.sh`
- `bash -n scripts/stop-local.sh`
- `git diff --check`
