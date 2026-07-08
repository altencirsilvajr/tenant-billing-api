# Tenant Billing API

Laboratorio vertical backend em .NET 9 para portfolio, GitHub, LinkedIn e entrevistas Senior.

O projeto demonstra multi-tenancy, tenant boundary, billing basico e auditoria append-only sem virar
um SaaS gigante.

## Escopo

- criar tenant;
- criar usuario do tenant;
- criar plano;
- assinar plano;
- consultar assinatura;
- registrar audit log append-only;
- bloquear acesso cruzado entre tenants.

## Processo

- commits atomicos;
- um Journal por commit em `journal/`;
- ADR para decisao tecnica relevante em `docs/adr/`;
- todo Journal declara rastreabilidade ADR;
- `PROJECT_VISION.md` atua como fonte de verdade do laboratorio.

## Decisoes Que Eu Consigo Defender Em Entrevista

- `ADR-0001`: o projeto nasce pela visao, nao pelo framework.
- `ADR-0002`: banco compartilhado com tenant boundary e preferivel a database-per-tenant neste lab.
- `ADR-0003`: EF Core e o mecanismo de persistencia e migrations do laboratorio.
- `ADR-0004`: auditoria e append-only para preservar trilha historica.

## Estrutura Planejada

```text
src/
  TenantBilling.Api/
  TenantBilling.Application/
  TenantBilling.Domain/
  TenantBilling.Infrastructure/
tests/
  TenantBilling.ApiTests/
  TenantBilling.ApplicationTests/
  TenantBilling.DomainTests/
  TenantBilling.ArchitectureTests/
docs/
  adr/
journal/
PROJECT_VISION.md
README.md
```

## Status

Em construcao guiada por commit history.
