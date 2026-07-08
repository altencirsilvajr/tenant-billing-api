# ADR-0003 - Use EF Core for Aggregate Persistence and Migrations

## Contexto

O laboratorio precisa persistir tenants, usuarios, planos, assinaturas e auditoria em PostgreSQL,
com migrations versionadas e uma implementacao pequena o suficiente para ser estudada de ponta a
ponta.

## Problema

Precisamos escolher como mapear agregados de dominio para o banco e como versionar o schema.

As principais opcoes para este laboratorio eram:

- SQL manual com ADO.NET ou Dapper;
- EF Core com `DbContext`, configuracoes e migrations;
- abstrair a persistencia atras de um repositório caseiro mais complexo.

## Alternativas

### SQL manual

Vantagem: controle total do SQL.

Desvantagem: desloca o foco do laboratorio para plumbing relacional e criacao manual de migrations.

### Dapper

Vantagem: baixo overhead e SQL explicito.

Desvantagem: o projeto continuaria precisando de disciplina extra para tracking, mapeamentos mais
ricos e evolucao do schema.

### EF Core

Vantagem: encaixa bem com agregados pequenos, owned types, indices compostos e migrations
versionadas.

Desvantagem: exige cuidado para nao deixar detalhes de ORM vazarem para o dominio.

## Decisao

Usar EF Core para persistencia de agregados e migrations versionadas.

As regras dessa decisao no laboratorio sao:

- o dominio continua sem dependencia de EF Core;
- `Infrastructure` conhece `DbContext`, configuracoes e repositorios concretos;
- migrations ficam versionadas no repositorio;
- `Money` e `SubscriptionPlanSnapshot` sao mapeados como owned types;
- indices e unicidades refletem o tenant boundary definido no ADR-0002.

## Consequencias

- o banco pode evoluir por migrations pequenas e revisaveis;
- o repositorio mostra modelagem relacional sem afogar o leitor em SQL manual;
- o time de entrevista consegue discutir trade-offs de ORM com exemplos concretos;
- sera necessario vigiar queries e mapeamentos para que EF Core continue servindo ao dominio, e nao
  o contrario.
