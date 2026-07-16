# 017 - Add Local Stop Script

## Commit

`feat: add local stop script`

## Objetivo

Oferecer o comando complementar para encerrar a API local e o PostgreSQL sem remover o volume de
dados usado no estudo.

## Solucao

`scripts/stop-local.ps1` identifica o processo que escuta a porta `5066`, encerra a API e executa
`docker compose down`. O volume nomeado permanece preservado para que a proxima inicializacao nao
precise recriar os dados do banco.

## ADR Traceability

- Estado: ADRs existentes aplicados; nenhuma nova decisao arquitetural duravel.
- ADRs relacionados:
  - `ADR-0001-project-vision-as-source-of-truth.md`
  - `ADR-0003-use-ef-core-for-aggregate-persistence-and-migrations.md`
- Motivo: a mudanca apenas melhora o ciclo de vida local e nao altera arquitetura, boundary ou
  persistencia.

## Validacao

- `./scripts/start-local.ps1` iniciou API e PostgreSQL;
- `./scripts/stop-local.ps1` encerrou a API, executou `docker compose down` e preservou o volume;
- `git diff --check` sem erros.
