# 009 - Prove Append-Only Audit Trail

## Commit

`test: prove append-only audit trail`

## Objetivo

Fortalecer a evidencia de que a auditoria nao apenas existe no codigo, mas cresce como trilha
append-only durante o fluxo HTTP real.

## Problema

O laboratorio ja tinha:

- `IAuditLogRepository.AppendAsync`;
- `ADR-0004`;
- casos de uso escrevendo auditoria.

Isso era um bom sinal, mas ainda deixava uma pergunta importante de entrevista: "como voce prova que
o fluxo realmente grava a trilha append-only no banco?".

## Solucao

Este commit expande os testes de integracao para verificar:

- contagem do audit log apos criar tenant;
- contagem apos criar plano;
- contagem apos criar usuario;
- contagem apos assinar plano;
- ordem e tipo dos eventos gravados.

## ADR Traceability

- Estado: ADR existente aplicado.
- ADR: `ADR-0004-persist-audit-log-as-append-only-records.md`.
- Motivo: o commit nao muda a politica de auditoria; ele aumenta a prova executavel de que a
  politica esta sendo honrada.

## Explicacao Tecnica

O ponto principal aqui e trocar evidencia indireta por evidencia forte.

Em vez de confiar apenas no fato de que os use cases chamam `AppendAsync`, o teste usa o
`TenantBillingDbContext` do host de integracao e verifica que a contagem de linhas do audit log sobe
de `1` para `2`, `3` e `4` ao longo do fluxo.

Isso torna o argumento de entrevista mais forte porque a discussao deixa de ser "eu pretendia que
fosse append-only" e passa a ser "eu tenho um teste que mostra a trilha crescendo passo a passo".

## Validacao

- `dotnet test tests/TenantBilling.ApiTests/TenantBilling.ApiTests.csproj`

## Argumento de Entrevista Fortalecido

Eu consigo provar que o audit trail e append-only com evidência de integracao, nao apenas com
intencao arquitetural.
